-- verify we're on the right database
SELECT DB_NAME() AS dbname;
GO

-- create or update the single admin
IF EXISTS (SELECT 1 FROM dbo.admins WHERE email = 'admin@Min.com')
BEGIN
  UPDATE dbo.admins
     SET fullname   = 'Site Admin',
         [password] = '47ab99c3976e5df0661c011d536025fcb63aef88ab55b82ee3a7d0d9a1fc77de', -- SHA-256 of min123!
         [role]     = 'Admin',
         is_active  = 1
   WHERE email = 'admin@Min.com';
END
ELSE
BEGIN
  INSERT INTO dbo.admins (fullname, email, [password], [role], is_active)
  VALUES ('Site Admin', 'admin@Min.com',
          '47ab99c3976e5df0661c011d536025fcb63aef88ab55b82ee3a7d0d9a1fc77de',
          'Admin', 1);
END

-- sanity check
SELECT id, email, LEN([password]) AS pw_len, is_active
FROM dbo.admins
WHERE email = 'admin@Min.com';
