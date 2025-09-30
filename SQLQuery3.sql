-- Default Pending (only if not already set)
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints
  WHERE parent_object_id = OBJECT_ID('dbo.[order]')
    AND name = 'DF_order_status')
BEGIN
  ALTER TABLE dbo.[order] ADD CONSTRAINT DF_order_status DEFAULT ('Pending') FOR [status];
END

-- Optional cancel timestamp
IF COL_LENGTH('dbo.[order]', 'cancelled_at') IS NULL
  ALTER TABLE dbo.[order] ADD cancelled_at DATETIME NULL;
