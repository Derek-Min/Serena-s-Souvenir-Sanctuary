using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FeedbackList : Page
{
    private string SortExpr
    {
        get { return (ViewState["SortExpr"] == null) ? "created_at" : (string)ViewState["SortExpr"]; }
        set { ViewState["SortExpr"] = value; }
    }

    private string SortDir
    {
        get { return (ViewState["SortDir"] == null) ? "DESC" : (string)ViewState["SortDir"]; }
        set { ViewState["SortDir"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        // Adjust to your auth/roles as needed
        if (!User.Identity.IsAuthenticated)
        {
            Response.Redirect("~/Account/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        gvFeedback.PageIndex = 0;
        BindGrid();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtSearch.Text = string.Empty;
        gvFeedback.PageIndex = 0;
        SortExpr = "created_at";
        SortDir = "DESC";
        BindGrid();
    }

    protected void gvFeedback_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvFeedback.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    protected void gvFeedback_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (string.Equals(SortExpr, e.SortExpression, StringComparison.OrdinalIgnoreCase))
        {
            SortDir = (string.Equals(SortDir, "ASC", StringComparison.OrdinalIgnoreCase)) ? "DESC" : "ASC";
        }
        else
        {
            SortExpr = e.SortExpression;
            SortDir = "ASC";
        }
        BindGrid();
    }

    private void BindGrid()
    {
        try
        {
            EnsureFeedbacksTable();
            using (SqlConnection con = new SqlConnection(DataAccess.ConnectionString))
            {
                con.Open();

                // 1) Show which DB you're actually connected to (helps spot wrong Initial Catalog / MDF)
                string dbName = con.Database; // e.g., "ShopDev"
                string ds = con.DataSource;   // e.g., ".\\SQLEXPRESS"

                // 2) Check if dbo.feedbacks exists in THIS database
                using (SqlCommand check = new SqlCommand(
                    "SELECT CASE WHEN OBJECT_ID('dbo.feedbacks','U') IS NULL THEN 0 ELSE 1 END", con))
                {
                    int exists = Convert.ToInt32(check.ExecuteScalar());
                    if (exists == 0)
                    {
                        lblStatus.CssClass = "text-danger";
                        lblStatus.Text = "Table dbo.feedbacks not found in database '" + dbName + "' on '" + ds + "'. " +
                                         "Create the table in this DB or fix the connection string.";
                        return;
                    }
                }

                // 3) Your existing query
                string sql = @"
SELECT
  f.id,
  f.created_at,
  f.title,
  f.remark,
  ISNULL(c.fullname, 'Guest / Unknown') AS customer_name,
  ISNULL(c.email, '-') AS email
FROM dbo.feedbacks AS f
LEFT JOIN dbo.customers AS c ON c.id = f.customer_id
WHERE
  (@q = '' OR
   f.title    LIKE @like OR
   f.remark   LIKE @like OR
   c.fullname LIKE @like OR
   c.email    LIKE @like)
ORDER BY " + SafeSort(SortExpr, SortDir);

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    string q = (txtSearch.Text ?? string.Empty).Trim();

                    SqlParameter pQ = cmd.Parameters.Add("@q", SqlDbType.VarChar, 200); pQ.Value = q;
                    SqlParameter pLike = cmd.Parameters.Add("@like", SqlDbType.VarChar, 210); pLike.Value = "%" + q + "%";

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvFeedback.DataSource = dt;
                        gvFeedback.DataBind();

                        lblStatus.CssClass = "text-muted";
                        lblStatus.Text = dt.Rows.Count + " result(s). (DB: " + dbName + ")";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.CssClass = "text-danger";
            lblStatus.Text = "Could not load feedback. " + ex.Message;
        }
    }

    private static void EnsureFeedbacksTable()
    {
        using (SqlConnection con = new SqlConnection(DataAccess.ConnectionString))
        {
            con.Open();

            // create table if missing (single batch; no GO)
            string createSql = @"
IF OBJECT_ID(N'dbo.feedbacks','U') IS NULL
BEGIN
    CREATE TABLE [dbo].[feedbacks] (
        [id]          INT           IDENTITY(1,1) NOT NULL
            CONSTRAINT [PK_feedbacks] PRIMARY KEY,
        [customer_id] INT           NULL,
        [title]       VARCHAR(200)  NOT NULL,
        [remark]      VARCHAR(MAX)  NOT NULL,
        [created_at]  DATETIME      NOT NULL
            CONSTRAINT [DF_feedbacks_created_at] DEFAULT (GETDATE())
    );

    IF OBJECT_ID(N'dbo.customers','U') IS NOT NULL
    BEGIN
        ALTER TABLE [dbo].[feedbacks]
          ADD CONSTRAINT [FK_feedbacks_customers]
          FOREIGN KEY ([customer_id]) REFERENCES [dbo].[customers]([id]) ON DELETE SET NULL;
    END
END";
            using (SqlCommand cmd = new SqlCommand(createSql, con))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }



    // Whitelist ORDER BY targets to prevent injection via Sorting
    private string SafeSort(string expr, string dir)
    {
        string col;
        string ex = (expr == null) ? string.Empty : expr.ToLowerInvariant();

        switch (ex)
        {
            case "id": col = "f.id"; break;
            case "created_at": col = "f.created_at"; break;
            case "title": col = "f.title"; break;
            case "customer_name": col = "customer_name"; break; // alias from SELECT
            default: col = "f.created_at"; break;
        }

        string d = (string.Equals(dir, "ASC", StringComparison.OrdinalIgnoreCase)) ? "ASC" : "DESC";
        return col + " " + d;
    }

    // Used by <%# Truncate(Eval("remark")) %>
    protected string Truncate(object val)
    {
        const int max = 180;
        string s = Convert.ToString(val ?? string.Empty);
        if (s.Length <= max) return s;
        return s.Substring(0, max) + "…";
    }
}
