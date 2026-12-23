-- ============================================================
-- AP_Project Database Creation Script (fresh install)
-- SQL Server 2019+  |  Safe to run multiple times (idempotent)
--
-- This script builds the FINAL Phase 1 schema. Existing databases are
-- upgraded with migrations\001_phase1.sql instead.
-- No default user is seeded: the first user registers in the app
-- (Register button on the login screen).
-- ============================================================

-- ----------------------------------------------------------------
-- 1. Create database if it does not already exist
-- ----------------------------------------------------------------
IF NOT EXISTS (
    SELECT name
    FROM   sys.databases
    WHERE  name = N'AP_Project'
)
BEGIN
    CREATE DATABASE AP_Project;
END
GO

USE AP_Project;
GO

-- ================================================================
-- TABLE 1: accounts
-- Stores application user credentials.
-- ================================================================
IF NOT EXISTS (
    SELECT 1
    FROM   INFORMATION_SCHEMA.TABLES
    WHERE  TABLE_SCHEMA = 'dbo'
      AND  TABLE_NAME   = 'accounts'
)
BEGIN
    CREATE TABLE dbo.accounts
    (
        Username  NVARCHAR(100) NOT NULL,
        Password  NVARCHAR(200) NOT NULL,

        CONSTRAINT PK_accounts PRIMARY KEY (Username)
    );
END
GO

-- ================================================================
-- TABLE 2: product
-- Stores inventory items with cost and retail prices.
-- ================================================================
IF NOT EXISTS (
    SELECT 1
    FROM   INFORMATION_SCHEMA.TABLES
    WHERE  TABLE_SCHEMA = 'dbo'
      AND  TABLE_NAME   = 'product'
)
BEGIN
    CREATE TABLE dbo.product
    (
        id      INT          IDENTITY(1,1) NOT NULL,
        name    NVARCHAR(200) NOT NULL,
        qty     INT           NOT NULL CONSTRAINT DF_product_qty    DEFAULT 0,
        price   DECIMAL(18,2) NOT NULL CONSTRAINT DF_product_price  DEFAULT 0,  -- purchase / cost price
        retail  DECIMAL(18,2) NOT NULL CONSTRAINT DF_product_retail DEFAULT 0,  -- selling price

        CONSTRAINT PK_product      PRIMARY KEY (id),
        CONSTRAINT UQ_product_name UNIQUE      (name),
        CONSTRAINT CK_product_qty  CHECK       (qty >= 0)
    );
END
GO

-- ================================================================
-- TABLE 3: customer
-- Stores customer accounts and running financial balances.
-- NOTE: 'recieved' is the original spelling used in source code.
-- ================================================================
IF NOT EXISTS (
    SELECT 1
    FROM   INFORMATION_SCHEMA.TABLES
    WHERE  TABLE_SCHEMA = 'dbo'
      AND  TABLE_NAME   = 'customer'
)
BEGIN
    CREATE TABLE dbo.customer
    (
        cname    NVARCHAR(200) NOT NULL,
        credit   DECIMAL(18,2) NOT NULL CONSTRAINT DF_customer_credit   DEFAULT 0,
        recieved DECIMAL(18,2) NOT NULL CONSTRAINT DF_customer_recieved DEFAULT 0,  -- intentional spelling
        sale     DECIMAL(18,2) NOT NULL CONSTRAINT DF_customer_sale     DEFAULT 0,

        CONSTRAINT PK_customer PRIMARY KEY (cname)
    );
END
GO

-- ================================================================
-- TABLE 4: invoice
-- Stores invoice headers.  id is NOT IDENTITY (manually managed).
-- ================================================================
IF NOT EXISTS (
    SELECT 1
    FROM   INFORMATION_SCHEMA.TABLES
    WHERE  TABLE_SCHEMA = 'dbo'
      AND  TABLE_NAME   = 'invoice'
)
BEGIN
    CREATE TABLE dbo.invoice
    (
        id             INT           NOT NULL,
        customer_name  NVARCHAR(200) NOT NULL,
        invoice_path   NVARCHAR(500) NULL,
        date           DATETIME      NOT NULL CONSTRAINT DF_invoice_date     DEFAULT GETDATE(),
        sale           DECIMAL(18,2) NOT NULL CONSTRAINT DF_invoice_sale     DEFAULT 0,
        profit         DECIMAL(18,2) NOT NULL CONSTRAINT DF_invoice_profit   DEFAULT 0,
        loss           DECIMAL(18,2) NOT NULL CONSTRAINT DF_invoice_loss     DEFAULT 0,
        purchase       DECIMAL(18,2) NOT NULL CONSTRAINT DF_invoice_purchase DEFAULT 0,
        receive        DECIMAL(18,2) NOT NULL CONSTRAINT DF_invoice_receive  DEFAULT 0,
        credit         DECIMAL(18,2) NOT NULL CONSTRAINT DF_invoice_credit   DEFAULT 0,

        CONSTRAINT PK_invoice          PRIMARY KEY (id),
        CONSTRAINT FK_invoice_customer FOREIGN KEY (customer_name)
            REFERENCES dbo.customer (cname)
    );
END
GO

-- ================================================================
-- TABLE 5: invoicedetail
-- Stores individual line items for each invoice.
-- Composite PK: (invoiceid, Pname).
-- Cascades delete from invoice so orphan lines are auto-removed.
-- cost = purchase cost per unit at sale time (snapshot).
-- ================================================================
IF NOT EXISTS (
    SELECT 1
    FROM   INFORMATION_SCHEMA.TABLES
    WHERE  TABLE_SCHEMA = 'dbo'
      AND  TABLE_NAME   = 'invoicedetail'
)
BEGIN
    CREATE TABLE dbo.invoicedetail
    (
        invoiceid  INT           NOT NULL,
        Pname      NVARCHAR(200) NOT NULL,
        Qty        INT           NOT NULL,
        price      DECIMAL(18,2) NOT NULL,
        discount   DECIMAL(5,2)  NOT NULL CONSTRAINT DF_invoicedetail_discount DEFAULT 0,
        tp         DECIMAL(18,2) NOT NULL,
        cname      NVARCHAR(200) NOT NULL,
        cost       DECIMAL(18,2) NOT NULL CONSTRAINT DF_invoicedetail_cost     DEFAULT 0,

        CONSTRAINT PK_invoicedetail             PRIMARY KEY (invoiceid, Pname),
        CONSTRAINT FK_invoicedetail_invoice     FOREIGN KEY (invoiceid)
            REFERENCES dbo.invoice (id) ON DELETE CASCADE,
        CONSTRAINT FK_invoicedetail_customer    FOREIGN KEY (cname)
            REFERENCES dbo.customer (cname),
        CONSTRAINT CK_invoicedetail_qty         CHECK (Qty > 0),
        CONSTRAINT CK_invoicedetail_discount    CHECK (discount BETWEEN 0 AND 100)
    );
END
GO

-- ================================================================
-- TABLE 6: payment
-- One row per customer payment. is_migrated = 1 marks payments created
-- by migrations\002_reconcile.sql from old customer-only receipts.
-- ================================================================
IF NOT EXISTS (
    SELECT 1
    FROM   INFORMATION_SCHEMA.TABLES
    WHERE  TABLE_SCHEMA = 'dbo'
      AND  TABLE_NAME   = 'payment'
)
BEGIN
    CREATE TABLE dbo.payment
    (
        id          INT IDENTITY(1,1) NOT NULL,
        cname       NVARCHAR(200)     NOT NULL,
        amount      DECIMAL(18,2)     NOT NULL,
        created_at  DATETIME          NOT NULL CONSTRAINT DF_payment_created_at DEFAULT GETDATE(),
        is_migrated BIT               NOT NULL CONSTRAINT DF_payment_is_migrated  DEFAULT 0,

        CONSTRAINT PK_payment          PRIMARY KEY (id),
        CONSTRAINT FK_payment_customer FOREIGN KEY (cname)
            REFERENCES dbo.customer (cname)
    );
END
GO

-- ================================================================
-- TABLE 7: payment_allocation
-- Links a payment to the invoices it paid.
-- ================================================================
IF NOT EXISTS (
    SELECT 1
    FROM   INFORMATION_SCHEMA.TABLES
    WHERE  TABLE_SCHEMA = 'dbo'
      AND  TABLE_NAME   = 'payment_allocation'
)
BEGIN
    CREATE TABLE dbo.payment_allocation
    (
        payment_id INT           NOT NULL,
        invoiceid  INT           NOT NULL,
        amount     DECIMAL(18,2) NOT NULL,

        CONSTRAINT PK_payment_allocation           PRIMARY KEY (payment_id, invoiceid),
        CONSTRAINT FK_payment_allocation_payment   FOREIGN KEY (payment_id)
            REFERENCES dbo.payment (id),
        CONSTRAINT FK_payment_allocation_invoice   FOREIGN KEY (invoiceid)
            REFERENCES dbo.invoice (id)
    );
END
GO

-- ================================================================
-- TABLE 8: schema_version
-- ================================================================
IF NOT EXISTS (
    SELECT 1
    FROM   INFORMATION_SCHEMA.TABLES
    WHERE  TABLE_SCHEMA = 'dbo'
      AND  TABLE_NAME   = 'schema_version'
)
BEGIN
    CREATE TABLE dbo.schema_version
    (
        version    INT      NOT NULL,
        applied_at DATETIME NOT NULL CONSTRAINT DF_schema_version_applied_at DEFAULT GETDATE(),

        CONSTRAINT PK_schema_version PRIMARY KEY (version)
    );
END
GO

-- ================================================================
-- Indexes
-- ================================================================
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.invoice') AND name = N'IX_invoice_customer_name')
    CREATE INDEX IX_invoice_customer_name ON dbo.invoice (customer_name);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.invoice') AND name = N'IX_invoice_date')
    CREATE INDEX IX_invoice_date ON dbo.invoice ([date]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.invoicedetail') AND name = N'IX_invoicedetail_cname')
    CREATE INDEX IX_invoicedetail_cname ON dbo.invoicedetail (cname);
GO

-- ================================================================
-- SCHEMA VERSION (v1 = Phase 1 final schema)
-- ================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.schema_version WHERE version = 1)
    INSERT INTO dbo.schema_version (version) VALUES (1);
GO

-- ================================================================
-- SEED DATA
-- All inserts are conditional so the script stays idempotent.
-- No account is seeded: the first user registers in the app.
-- ================================================================

-- ----------------------------------------------------------------
-- products: 3 sample items
-- ----------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.product WHERE name = N'Wireless Mouse')
    INSERT INTO dbo.product (name, qty, price, retail)
    VALUES (N'Wireless Mouse', 50, 450.00, 750.00);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.product WHERE name = N'USB Keyboard')
    INSERT INTO dbo.product (name, qty, price, retail)
    VALUES (N'USB Keyboard', 30, 800.00, 1300.00);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.product WHERE name = N'HDMI Cable 2m')
    INSERT INTO dbo.product (name, qty, price, retail)
    VALUES (N'HDMI Cable 2m', 100, 150.00, 280.00);
GO

-- ================================================================
-- Verification: list tables and row counts
-- ================================================================
SELECT
    t.TABLE_NAME                              AS [Table],
    p.rows                                    AS [Rows]
FROM   INFORMATION_SCHEMA.TABLES        AS t
JOIN   sys.tables                       AS st ON st.name        = t.TABLE_NAME
JOIN   sys.partitions                   AS p  ON p.object_id    = st.object_id
                                             AND p.index_id     IN (0, 1)
WHERE  t.TABLE_SCHEMA = 'dbo'
ORDER  BY t.TABLE_NAME;
GO
