-- ================================================================
-- 002_reconcile.sql - Reconcile invoice headers, customer totals and payments
--
-- DRY RUN BY DEFAULT: @Apply = 0 does all work inside one transaction,
-- prints BEFORE and AFTER values, then rolls back.
-- Set @Apply = 1 to commit the changes.
--
-- Run migrations\001_phase1.sql first. Refuses to run twice (checks for
-- payment rows with is_migrated = 1). MANUAL REVIEW customers are left
-- completely untouched.
-- ================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Apply BIT = 0;

IF OBJECT_ID(N'dbo.schema_version', N'U') IS NULL
   OR NOT EXISTS (SELECT 1 FROM dbo.schema_version WHERE version = 1)
BEGIN
    THROW 51002, N'Run migrations\001_phase1.sql first.', 1;
END

IF EXISTS (SELECT 1 FROM dbo.payment WHERE is_migrated = 1)
BEGIN
    THROW 51003, N'Reconciliation was already applied (payment rows with is_migrated = 1 exist). Nothing changed.', 1;
END

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @migrated TABLE
    (
        cname      NVARCHAR(200) NOT NULL PRIMARY KEY,
        payment_id INT           NOT NULL,
        amount     DECIMAL(18,2) NOT NULL
    );

    -- ------------------------------------------------------------
    -- Snapshot per customer, BEFORE changing anything.
    -- paid_later = customer.recieved - SUM(invoice.receive)
    -- ------------------------------------------------------------
    CREATE TABLE #cust
    (
        cname             NVARCHAR(200) NOT NULL PRIMARY KEY,
        cust_sale         DECIMAL(18,2) NOT NULL,
        cust_credit       DECIMAL(18,2) NOT NULL,
        cust_recieved     DECIMAL(18,2) NOT NULL,
        inv_sale_sum      DECIMAL(18,2) NOT NULL,
        inv_receive_sum   DECIMAL(18,2) NOT NULL,
        inv_credit_sum    DECIMAL(18,2) NOT NULL,
        detail_sale_sum   DECIMAL(18,2) NOT NULL,
        paid_later        DECIMAL(18,2) NOT NULL,
        outstanding_old   DECIMAL(18,2) NOT NULL,
        outstanding_new   DECIMAL(18,2) NOT NULL,
        resulting_credit  DECIMAL(18,2) NOT NULL,
        manual_reason     NVARCHAR(400) NULL
    );

    INSERT INTO #cust
    (
        cname, cust_sale, cust_credit, cust_recieved,
        inv_sale_sum, inv_receive_sum, inv_credit_sum, detail_sale_sum,
        paid_later, outstanding_old, outstanding_new, resulting_credit
    )
    SELECT
        c.cname,
        c.sale,
        c.credit,
        c.recieved,
        ISNULL(inv.sale_sum, 0),
        ISNULL(inv.receive_sum, 0),
        ISNULL(inv.credit_sum, 0),
        ISNULL(det.detail_sum, 0),
        c.recieved - ISNULL(inv.receive_sum, 0),
        ISNULL(inv.sale_sum, 0) - ISNULL(inv.receive_sum, 0),
        ISNULL(det.detail_sum, 0) - ISNULL(inv.receive_sum, 0),
        ISNULL(det.detail_sum, 0) - c.recieved
    FROM dbo.customer c
    OUTER APPLY (
        SELECT SUM(i.sale) AS sale_sum, SUM(i.receive) AS receive_sum, SUM(i.credit) AS credit_sum
        FROM dbo.invoice i
        WHERE i.customer_name = c.cname
    ) inv
    OUTER APPLY (
        SELECT SUM(d.tp) AS detail_sum
        FROM dbo.invoice i
        JOIN dbo.invoicedetail d ON d.invoiceid = i.id
        WHERE i.customer_name = c.cname
    ) det;

    UPDATE #cust
    SET manual_reason = NULLIF(
            CASE WHEN paid_later < 0 THEN N'negative paid_later; ' ELSE N'' END
          + CASE WHEN resulting_credit < 0 THEN N'negative resulting credit; ' ELSE N'' END
          + CASE WHEN paid_later > outstanding_old THEN N'paid_later larger than outstanding (header); ' ELSE N'' END
          + CASE WHEN paid_later > outstanding_new THEN N'paid_later larger than outstanding (lines); ' ELSE N'' END,
        N'');

    PRINT N'=== MANUAL REVIEW (not changed) ===';
    SELECT cname, cust_sale, cust_credit, cust_recieved,
           inv_sale_sum, detail_sale_sum, inv_receive_sum,
           paid_later, resulting_credit, manual_reason
    FROM #cust
    WHERE manual_reason IS NOT NULL
    ORDER BY cname;

    -- Invoices before the change (customers that will be reconciled).
    CREATE TABLE #inv_before
    (
        id             INT           NOT NULL PRIMARY KEY,
        customer_name  NVARCHAR(200) NOT NULL,
        sale           DECIMAL(18,2) NOT NULL,
        purchase       DECIMAL(18,2) NOT NULL,
        profit         DECIMAL(18,2) NOT NULL,
        receive        DECIMAL(18,2) NOT NULL,
        credit         DECIMAL(18,2) NOT NULL,
        detail_tp_sum  DECIMAL(18,2) NOT NULL
    );

    INSERT INTO #inv_before
    (id, customer_name, sale, purchase, profit, receive, credit, detail_tp_sum)
    SELECT i.id, i.customer_name, i.sale, i.purchase, i.profit, i.receive, i.credit,
           ISNULL(d.tp_sum, 0)
    FROM dbo.invoice i
    JOIN #cust c ON c.cname = i.customer_name AND c.manual_reason IS NULL
    OUTER APPLY (
        SELECT SUM(dd.tp) AS tp_sum
        FROM dbo.invoicedetail dd
        WHERE dd.invoiceid = i.id
    ) d;

    PRINT N'=== BEFORE: customers to reconcile ===';
    SELECT cname, cust_sale, cust_credit, cust_recieved,
           inv_sale_sum, detail_sale_sum, inv_receive_sum, paid_later
    FROM #cust
    WHERE manual_reason IS NULL
    ORDER BY cname;

    PRINT N'=== BEFORE: invoices ===';
    SELECT id, customer_name, sale, purchase, profit, receive, credit, detail_tp_sum
    FROM #inv_before
    ORDER BY id;

    -- ------------------------------------------------------------
    -- 1. Fix invoice headers where sale <> SUM(invoicedetail.tp)
    --    purchase = SUM(cost * Qty), profit = sale - purchase,
    --    credit = sale - receive
    -- ------------------------------------------------------------
    UPDATE i
    SET i.sale     = x.tp_sum,
        i.purchase = x.purchase_sum,
        i.profit   = x.tp_sum - x.purchase_sum,
        i.credit   = x.tp_sum - i.receive
    FROM dbo.invoice i
    JOIN #cust c ON c.cname = i.customer_name AND c.manual_reason IS NULL
    CROSS APPLY (
        SELECT ISNULL(SUM(d.tp), 0) AS tp_sum,
               ISNULL(SUM(d.cost * d.Qty), 0) AS purchase_sum
        FROM dbo.invoicedetail d
        WHERE d.invoiceid = i.id
    ) x
    WHERE i.sale <> x.tp_sum;

    -- Keep the invariant credit = sale - receive on reconciled invoices.
    UPDATE i
    SET i.credit = i.sale - i.receive
    FROM dbo.invoice i
    JOIN #cust c ON c.cname = i.customer_name AND c.manual_reason IS NULL
    WHERE i.credit <> i.sale - i.receive;

    -- ------------------------------------------------------------
    -- 2. Allocate paid_later to that customer's invoices, oldest first
    --    (date, then id). One payment row per customer with is_migrated = 1.
    -- ------------------------------------------------------------
    INSERT INTO dbo.payment (cname, amount, created_at, is_migrated)
    OUTPUT inserted.cname, inserted.id, inserted.amount
    INTO @migrated (cname, payment_id, amount)
    SELECT cname, paid_later, GETDATE(), 1
    FROM #cust
    WHERE manual_reason IS NULL AND paid_later > 0;

    DECLARE @allocCname NVARCHAR(200);
    DECLARE @allocPaymentId INT;
    DECLARE @remaining DECIMAL(18,2);
    DECLARE @invId INT;
    DECLARE @invCredit DECIMAL(18,2);
    DECLARE @take DECIMAL(18,2);

    DECLARE alloc_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT cname, payment_id, amount
        FROM @migrated
        ORDER BY cname;

    OPEN alloc_cursor;
    FETCH NEXT FROM alloc_cursor INTO @allocCname, @allocPaymentId, @remaining;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE inv_cursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT id, credit
            FROM dbo.invoice
            WHERE customer_name = @allocCname AND credit > 0
            ORDER BY [date], id;

        OPEN inv_cursor;
        FETCH NEXT FROM inv_cursor INTO @invId, @invCredit;

        WHILE @@FETCH_STATUS = 0 AND @remaining > 0
        BEGIN
            SET @take = CASE WHEN @invCredit < @remaining THEN @invCredit ELSE @remaining END;

            UPDATE dbo.invoice
            SET receive = receive + @take,
                credit  = credit - @take
            WHERE id = @invId;

            INSERT INTO dbo.payment_allocation (payment_id, invoiceid, amount)
            VALUES (@allocPaymentId, @invId, @take);

            SET @remaining = @remaining - @take;
            FETCH NEXT FROM inv_cursor INTO @invId, @invCredit;
        END
        CLOSE inv_cursor;
        DEALLOCATE inv_cursor;

        IF @remaining > 0
            THROW 51010, N'Allocation failed: invoice credit is less than paid_later.', 1;

        FETCH NEXT FROM alloc_cursor INTO @allocCname, @allocPaymentId, @remaining;
    END
    CLOSE alloc_cursor;
    DEALLOCATE alloc_cursor;

    -- ------------------------------------------------------------
    -- 3. Customer sale, credit and recieved from the invoice sums
    -- ------------------------------------------------------------
    UPDATE c
    SET c.sale     = x.sale_sum,
        c.credit   = x.credit_sum,
        c.recieved = x.receive_sum
    FROM dbo.customer c
    JOIN #cust b ON b.cname = c.cname AND b.manual_reason IS NULL
    CROSS APPLY (
        SELECT ISNULL(SUM(i.sale), 0)    AS sale_sum,
               ISNULL(SUM(i.credit), 0)  AS credit_sum,
               ISNULL(SUM(i.receive), 0) AS receive_sum
        FROM dbo.invoice i
        WHERE i.customer_name = c.cname
    ) x;

    -- ------------------------------------------------------------
    -- AFTER values
    -- ------------------------------------------------------------
    PRINT N'=== AFTER: customers ===';
    SELECT c.cname, c.sale, c.credit, c.recieved,
           b.cust_sale AS old_sale, b.cust_credit AS old_credit, b.cust_recieved AS old_recieved
    FROM dbo.customer c
    JOIN #cust b ON b.cname = c.cname AND b.manual_reason IS NULL
    ORDER BY c.cname;

    PRINT N'=== AFTER: invoices ===';
    SELECT i.id, i.customer_name, i.sale, i.purchase, i.profit, i.receive, i.credit,
           b.sale AS old_sale, b.receive AS old_receive, b.credit AS old_credit
    FROM dbo.invoice i
    JOIN #inv_before b ON b.id = i.id
    ORDER BY i.id;

    PRINT N'=== AFTER: migrated payments ===';
    SELECT p.id, p.cname, p.amount, p.is_migrated, pa.invoiceid, pa.amount AS allocated
    FROM dbo.payment p
    JOIN dbo.payment_allocation pa ON pa.payment_id = p.id
    WHERE p.is_migrated = 1
    ORDER BY p.id, pa.invoiceid;

    IF @Apply = 1
    BEGIN
        COMMIT TRANSACTION;
        PRINT N'APPLIED: reconciliation committed.';
    END
    ELSE
    BEGIN
        ROLLBACK TRANSACTION;
        PRINT N'DRY RUN: @Apply = 0, all changes rolled back.';
    END
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
