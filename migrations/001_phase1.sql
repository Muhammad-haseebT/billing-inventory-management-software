-- ================================================================
-- 001_phase1.sql - Phase 1 schema changes
--
-- Target: the database in the current connection (AP_Project_Test first,
-- then AP_Project after a full backup). Run once per database.
-- Idempotent: safe to run again. One transaction, SET XACT_ABORT ON.
-- ================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- ------------------------------------------------------------
    -- 1. invoicedetail.cost
    -- IMPORTANT: The app did not store the purchase cost per line before
    -- this migration. Backfilled values use the CURRENT product.price and
    -- are ESTIMATES, not the real historical cost at sale time. Old invoice
    -- profit figures are therefore approximate.
    -- ------------------------------------------------------------
    IF COL_LENGTH(N'dbo.invoicedetail', N'cost') IS NULL
    BEGIN
        ALTER TABLE dbo.invoicedetail ADD cost DECIMAL(18,2) NULL;
    END

    EXEC sp_executesql N'
        UPDATE d
           SET d.cost = p.price
          FROM dbo.invoicedetail d
          JOIN dbo.product p ON p.name = d.Pname
         WHERE d.cost IS NULL;';

    -- Lines whose product no longer exists get 0 (unknown cost).
    EXEC sp_executesql N'UPDATE dbo.invoicedetail SET cost = 0 WHERE cost IS NULL;';

    IF EXISTS (
        SELECT 1
        FROM   sys.columns
        WHERE  object_id = OBJECT_ID(N'dbo.invoicedetail')
          AND  name = N'cost'
          AND  is_nullable = 1
    )
    BEGIN
        ALTER TABLE dbo.invoicedetail ALTER COLUMN cost DECIMAL(18,2) NOT NULL;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM   sys.default_constraints
        WHERE  parent_object_id = OBJECT_ID(N'dbo.invoicedetail')
          AND  name = N'DF_invoicedetail_cost'
    )
    BEGIN
        ALTER TABLE dbo.invoicedetail ADD CONSTRAINT DF_invoicedetail_cost DEFAULT 0 FOR cost;
    END

    -- ------------------------------------------------------------
    -- 2. invoicedetail.discount: FLOAT -> DECIMAL(5,2)
    -- ------------------------------------------------------------
    IF EXISTS (
        SELECT 1
        FROM   sys.columns c
        JOIN   sys.types   t ON t.user_type_id = c.user_type_id
        WHERE  c.object_id = OBJECT_ID(N'dbo.invoicedetail')
          AND  c.name = N'discount'
          AND  t.name <> N'decimal'
    )
    BEGIN
        -- Any value outside 0..100: print the rows and stop (rollback).
        IF EXISTS (
            SELECT 1 FROM dbo.invoicedetail
            WHERE discount < 0 OR discount > 100 OR discount IS NULL
        )
        BEGIN
            SELECT invoiceid, Pname, discount
            FROM   dbo.invoicedetail
            WHERE  discount < 0 OR discount > 100 OR discount IS NULL
            ORDER BY invoiceid, Pname;

            THROW 51001, N'discount has values outside 0..100. Fix these rows, then run 001_phase1.sql again.', 1;
        END

        -- Drop any default constraint on discount (expected name: DF_invoicedetail_discount).
        DECLARE @dfName SYSNAME;
        DECLARE @dropSql NVARCHAR(400);

        DECLARE df_cursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT dc.name
            FROM   sys.default_constraints dc
            JOIN   sys.columns c
                   ON c.object_id = dc.parent_object_id
                  AND c.column_id = dc.parent_column_id
            WHERE  dc.parent_object_id = OBJECT_ID(N'dbo.invoicedetail')
              AND  c.name = N'discount';

        OPEN df_cursor;
        FETCH NEXT FROM df_cursor INTO @dfName;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @dropSql = N'ALTER TABLE dbo.invoicedetail DROP CONSTRAINT ' + QUOTENAME(@dfName);
            EXEC sp_executesql @dropSql;
            FETCH NEXT FROM df_cursor INTO @dfName;
        END
        CLOSE df_cursor;
        DEALLOCATE df_cursor;

        ALTER TABLE dbo.invoicedetail ALTER COLUMN discount DECIMAL(5,2) NOT NULL;
        ALTER TABLE dbo.invoicedetail ADD CONSTRAINT DF_invoicedetail_discount DEFAULT 0 FOR discount;
    END

    -- ------------------------------------------------------------
    -- 3. payment and payment_allocation
    -- ------------------------------------------------------------
    IF OBJECT_ID(N'dbo.payment', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.payment
        (
            id          INT IDENTITY(1,1) NOT NULL,
            cname       NVARCHAR(200)     NOT NULL,
            amount      DECIMAL(18,2)     NOT NULL,
            created_at  DATETIME          NOT NULL CONSTRAINT DF_payment_created_at DEFAULT GETDATE(),
            is_migrated BIT               NOT NULL CONSTRAINT DF_payment_is_migrated  DEFAULT 0,

            CONSTRAINT PK_payment          PRIMARY KEY (id),
            CONSTRAINT FK_payment_customer FOREIGN KEY (cname) REFERENCES dbo.customer (cname)
        );
    END

    IF OBJECT_ID(N'dbo.payment_allocation', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.payment_allocation
        (
            payment_id INT           NOT NULL,
            invoiceid  INT           NOT NULL,
            amount     DECIMAL(18,2) NOT NULL,

            CONSTRAINT PK_payment_allocation         PRIMARY KEY (payment_id, invoiceid),
            CONSTRAINT FK_payment_allocation_payment FOREIGN KEY (payment_id) REFERENCES dbo.payment (id),
            CONSTRAINT FK_payment_allocation_invoice FOREIGN KEY (invoiceid)  REFERENCES dbo.invoice (id)
        );
    END

    -- ------------------------------------------------------------
    -- 4. Indexes
    -- ------------------------------------------------------------
    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.invoice') AND name = N'IX_invoice_customer_name'
    )
        CREATE INDEX IX_invoice_customer_name ON dbo.invoice (customer_name);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.invoice') AND name = N'IX_invoice_date'
    )
        CREATE INDEX IX_invoice_date ON dbo.invoice ([date]);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.invoicedetail') AND name = N'IX_invoicedetail_cname'
    )
        CREATE INDEX IX_invoicedetail_cname ON dbo.invoicedetail (cname);

    -- ------------------------------------------------------------
    -- 5. CHECK constraints (WITH NOCHECK)
    -- Existing violating rows are printed, not deleted. The constraint
    -- applies to all new and updated rows.
    -- ------------------------------------------------------------
    IF NOT EXISTS (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.product') AND name = N'CK_product_qty'
    )
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.product WHERE qty < 0)
            SELECT id, name, qty FROM dbo.product WHERE qty < 0 ORDER BY id;

        ALTER TABLE dbo.product WITH NOCHECK ADD CONSTRAINT CK_product_qty CHECK (qty >= 0);
    END

    IF NOT EXISTS (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.invoicedetail') AND name = N'CK_invoicedetail_qty'
    )
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.invoicedetail WHERE Qty <= 0)
            SELECT invoiceid, Pname, Qty FROM dbo.invoicedetail WHERE Qty <= 0 ORDER BY invoiceid, Pname;

        ALTER TABLE dbo.invoicedetail WITH NOCHECK ADD CONSTRAINT CK_invoicedetail_qty CHECK (Qty > 0);
    END

    IF NOT EXISTS (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.invoicedetail') AND name = N'CK_invoicedetail_discount'
    )
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.invoicedetail WHERE discount < 0 OR discount > 100)
            SELECT invoiceid, Pname, discount FROM dbo.invoicedetail
            WHERE discount < 0 OR discount > 100 ORDER BY invoiceid, Pname;

        ALTER TABLE dbo.invoicedetail WITH NOCHECK ADD CONSTRAINT CK_invoicedetail_discount CHECK (discount BETWEEN 0 AND 100);
    END

    -- ------------------------------------------------------------
    -- 6. schema_version
    -- ------------------------------------------------------------
    IF OBJECT_ID(N'dbo.schema_version', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.schema_version
        (
            version    INT      NOT NULL,
            applied_at DATETIME NOT NULL CONSTRAINT DF_schema_version_applied_at DEFAULT GETDATE(),

            CONSTRAINT PK_schema_version PRIMARY KEY (version)
        );
    END

    EXEC sp_executesql N'
        IF NOT EXISTS (SELECT 1 FROM dbo.schema_version WHERE version = 1)
            INSERT INTO dbo.schema_version (version) VALUES (1);';

    COMMIT TRANSACTION;
    PRINT N'001_phase1.sql applied successfully.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
