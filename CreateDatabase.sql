-- ============================================================
-- AP_Project Database Creation Script
-- SQL Server 2019+  |  Safe to run multiple times (idempotent)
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
        discount   FLOAT         NOT NULL CONSTRAINT DF_invoicedetail_discount DEFAULT 0,
        tp         DECIMAL(18,2) NOT NULL,
        cname      NVARCHAR(200) NOT NULL,

        CONSTRAINT PK_invoicedetail         PRIMARY KEY (invoiceid, Pname),
        CONSTRAINT FK_invoicedetail_invoice FOREIGN KEY (invoiceid)
            REFERENCES dbo.invoice (id) ON DELETE CASCADE,
        CONSTRAINT FK_invoicedetail_customer FOREIGN KEY (cname)
            REFERENCES dbo.customer (cname)
    );
END
GO

-- ================================================================
-- SEED DATA
-- All inserts are conditional so the script stays idempotent.
-- ================================================================

-- ----------------------------------------------------------------
-- accounts: one admin user
-- ----------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM dbo.accounts WHERE Username = N'admin'
)
BEGIN
    INSERT INTO dbo.accounts (Username, Password)
    VALUES (N'admin', N'Admin@123');
END
GO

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
