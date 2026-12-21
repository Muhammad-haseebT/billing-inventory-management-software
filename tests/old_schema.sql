-- ================================================================
-- Pre-Phase-1 schema (baseline commit 89bb70a, CreateDatabase.sql).
-- Used ONLY by WinFormsApp2.Tests to build the old schema inside
-- AP_Project_Test before running migrations\001_phase1.sql.
-- CREATE DATABASE, USE and seed rows from the original script are removed.
-- ================================================================

CREATE TABLE dbo.accounts
(
    Username  NVARCHAR(100) NOT NULL,
    Password  NVARCHAR(200) NOT NULL,

    CONSTRAINT PK_accounts PRIMARY KEY (Username)
);
GO

CREATE TABLE dbo.product
(
    id      INT           IDENTITY(1,1) NOT NULL,
    name    NVARCHAR(200) NOT NULL,
    qty     INT           NOT NULL CONSTRAINT DF_product_qty    DEFAULT 0,
    price   DECIMAL(18,2) NOT NULL CONSTRAINT DF_product_price  DEFAULT 0,
    retail  DECIMAL(18,2) NOT NULL CONSTRAINT DF_product_retail DEFAULT 0,

    CONSTRAINT PK_product      PRIMARY KEY (id),
    CONSTRAINT UQ_product_name UNIQUE      (name)
);
GO

CREATE TABLE dbo.customer
(
    cname    NVARCHAR(200) NOT NULL,
    credit   DECIMAL(18,2) NOT NULL CONSTRAINT DF_customer_credit   DEFAULT 0,
    recieved DECIMAL(18,2) NOT NULL CONSTRAINT DF_customer_recieved DEFAULT 0,
    sale     DECIMAL(18,2) NOT NULL CONSTRAINT DF_customer_sale     DEFAULT 0,

    CONSTRAINT PK_customer PRIMARY KEY (cname)
);
GO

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
GO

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
GO
