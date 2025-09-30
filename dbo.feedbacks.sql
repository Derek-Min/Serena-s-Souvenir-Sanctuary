CREATE TABLE [dbo].[feedbacks] (
    [id]          INT           IDENTITY(1,1) NOT NULL,
    [customer_id] INT           NULL,
    [title]       VARCHAR(200)  NOT NULL,
    [remark]      VARCHAR(MAX)  NOT NULL,
    [created_at]  DATETIME      CONSTRAINT [DF_feedbacks_created_at] DEFAULT (GETDATE()) NOT NULL,
    CONSTRAINT [PK_feedbacks] PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [FK_feedbacks_customers] FOREIGN KEY ([customer_id]) REFERENCES [dbo].[customers]([id]) ON DELETE SET NULL
);
