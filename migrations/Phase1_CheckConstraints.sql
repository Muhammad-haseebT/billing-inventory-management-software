-- ============================================================
-- Phase 1 migration: product stock cannot be negative.
-- Run this script against the target database (for example AP_Project_Test
-- or AP_Project) as a user that can ALTER the table.
-- Safe to run more than once.
-- ============================================================

IF OBJECT_ID(N'dbo.product', N'U') IS NULL
BEGIN
    RAISERROR(N'Table dbo.product does not exist in this database.', 16, 1);
    RETURN;
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM   sys.check_constraints
    WHERE  name = N'CK_product_qty'
      AND  parent_object_id = OBJECT_ID(N'dbo.product')
)
BEGIN
    ALTER TABLE dbo.product WITH CHECK
        ADD CONSTRAINT CK_product_qty CHECK (qty >= 0);
END
GO

-- Optional verification (shows the constraint):
-- SELECT name, definition FROM sys.check_constraints WHERE name = N'CK_product_qty';
