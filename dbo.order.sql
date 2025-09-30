CREATE TABLE [dbo].[order] (
    [id]           INT             IDENTITY (1, 1) NOT NULL,
    [customer_id]  INT             NOT NULL,
    [payment_id]   INT             NOT NULL,
    [address_id]   INT             NOT NULL,
    [payment_type] VARCHAR (50)    NOT NULL,
    [status]       VARCHAR (30)    NOT NULL,
    [total_amount] DECIMAL (12, 2) NOT NULL,
    [quantity]     INT             NOT NULL,
    [order_date]   DATETIME        DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([customer_id]) REFERENCES [dbo].[customers] ([id]),
    FOREIGN KEY ([payment_id]) REFERENCES [dbo].[payment_account] ([id]),
    FOREIGN KEY ([address_id]) REFERENCES [dbo].[customer_address] ([id])
);

