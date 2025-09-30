CREATE TABLE [dbo].[admins] (
    [id]       INT           IDENTITY (1, 1) NOT NULL,
    [fullname] VARCHAR (150) NOT NULL,
    [email]    VARCHAR (150) NOT NULL,
    [password] VARCHAR (256) NOT NULL,
    [role]     VARCHAR (50)  NOT NULL 
                 CONSTRAINT DF_admins_role DEFAULT ('Admin'),
    [is_active] BIT NOT NULL 
                 CONSTRAINT DF_admins_is_active DEFAULT (1),
    CONSTRAINT PK_admins PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT UQ_admins_email UNIQUE NONCLUSTERED ([email] ASC)

);

GO
