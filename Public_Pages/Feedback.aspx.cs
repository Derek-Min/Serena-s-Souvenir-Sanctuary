using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Public_Pages_Feedback : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // first-load logic if needed
    }

    protected void btnSendFeedback_Click(object sender, EventArgs e)
    {
        // Require login first
        if (!User.Identity.IsAuthenticated)
        {
            lblFeedbackStatus.CssClass = "text-danger";
            lblFeedbackStatus.Text = "Please login to send feedback.";
            return;
        }

        // Then require valid inputs
        if (!Page.IsValid)
        {
            lblFeedbackStatus.CssClass = "text-danger";
            lblFeedbackStatus.Text = "Please fix the errors above.";
            return;
        }

        try
        {
            const string sql =
                "INSERT INTO feedbacks (customer_id, title, remark) " +
                "VALUES (@customer_id, @title, @remark)";

            using (var con = new SqlConnection(DataAccess.ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                // Customer id: 0 => NULL (avoids FK issues)
                int cid = DataAccess.CurrentCustomerIdOrZero();
                var pCustomer = cmd.Parameters.Add("@customer_id", System.Data.SqlDbType.Int);
                pCustomer.Value = (cid == 0) ? (object)DBNull.Value : cid;

                // Match your table's VARCHAR types & lengths
                var pTitle = cmd.Parameters.Add("@title", System.Data.SqlDbType.VarChar, 200);
                var pRemark = cmd.Parameters.Add("@remark", System.Data.SqlDbType.VarChar, -1); // -1 => VARCHAR(MAX)

                string title = (txtTitle.Text ?? string.Empty).Trim();
                string remark = (txtRemark.Text ?? string.Empty).Trim();

                // Optional hard cap to avoid “string or binary data would be truncated”
                if (title.Length > 200) title = title.Substring(0, 200);

                pTitle.Value = title;
                pRemark.Value = remark;

                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblFeedbackStatus.CssClass = "text-success";
            lblFeedbackStatus.Text = "Thank you for your feedback!";
            txtTitle.Text = string.Empty;
            txtRemark.Text = string.Empty;
        }
        catch (Exception ex)
        {
            // Show friendly text; log ex for diagnostics
            lblFeedbackStatus.CssClass = "text-danger";
            lblFeedbackStatus.Text = "Could not send feedback right now. Please try again.";
            // TODO: log ex
        }

    }
}
