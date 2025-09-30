CREATE TABLE [dbo].[products] (
    [id]          INT             IDENTITY (1, 1) NOT NULL,
    [category_id] INT             NULL,
    [name]        VARCHAR (150)   NOT NULL,
    [quantity]    INT             DEFAULT ((0)) NOT NULL,
    [Price]       DECIMAL (10, 2) NOT NULL,
    [is_show]     BIT             DEFAULT ((1)) NOT NULL,
    [deleted_at]  DATETIME        NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([category_id]) REFERENCES [dbo].[categories] ([id])
);


GO
CREATE NONCLUSTERED INDEX [IX_products_is_show]
    ON [dbo].[products]([is_show] ASC)
    INCLUDE([Price], [quantity]);

