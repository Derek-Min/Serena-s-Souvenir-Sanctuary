-- Add quantity & unit_price (if they don't exist yet)
IF COL_LENGTH('dbo.order_product','quantity') IS NULL
    ALTER TABLE dbo.order_product ADD quantity INT NOT NULL CONSTRAINT DF_order_product_qty DEFAULT(1);

IF COL_LENGTH('dbo.order_product','unit_price') IS NULL
    ALTER TABLE dbo.order_product ADD unit_price DECIMAL(10,2) NOT NULL CONSTRAINT DF_order_product_unit DEFAULT(0);

-- (Optional but nice) computed line total
IF COL_LENGTH('dbo.order_product','line_total') IS NULL
    ALTER TABLE dbo.order_product ADD line_total AS (quantity * unit_price) PERSISTED;
