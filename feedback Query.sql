CREATE NONCLUSTERED INDEX [IX_feedbacks_created_at]
  ON [dbo].[feedbacks]([created_at]);

CREATE NONCLUSTERED INDEX [IX_feedbacks_customer_id]
  ON [dbo].[feedbacks]([customer_id]);
