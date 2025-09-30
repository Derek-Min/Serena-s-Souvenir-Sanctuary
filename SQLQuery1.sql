USE [SerenasSanctuary];
GO

-- SHA-256 of: min123!
-- 47ab99c3976e5df0661c011d536025fcb63aef88ab55b82ee3a7d0d9a1fc77de

IF EXISTS (SELECT 1 FROM dbo.admins WHERE email = 'admin@Min.com')
BEGIN
  UPDATE dbo.admins
     SET fullname   = 'Site Admin',
         [password] = '47ab99c3976e5df0661c011d536025fcb63aef88ab55b82ee3a7d0d9a1fc77de',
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

-- (Optional) Deactivate all other admins so there’s only one active
UPDATE dbo.admins SET is_active = 0 WHERE email <> 'admin@Min.com';
