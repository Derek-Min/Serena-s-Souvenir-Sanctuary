using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_OrderLogs : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        AuthHelper.RequireRole("Admin");
        if (!IsPostBack)
        {
            DataAccess.EnsureReady();
            BindOrders();
        }
    }

    private void BindOrders()
    {
        const string sql = @"
SELECT
    o.id,
    o.order_date,
    o.status,
    o.payment_type,
    o.total_amount,
    o.quantity,
    c.email AS customer_email
FROM dbo.[order] o
JOIN dbo.customers c ON c.id = o.customer_id
ORDER BY o.order_date DESC, o.id DESC;";

        gvOrders.DataSource = DataAccess.Query(sql);
        gvOrders.DataBind();
        pnlItems.Visible = false;
        lblAdmin.Text = "";
    }

    protected void gvOrders_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow) return;

        var drv = (DataRowView)e.Row.DataItem;
        string status = Convert.ToString(drv["status"]);

        var ddl = (DropDownList)e.Row.FindControl("ddlStatus");
        if (ddl != null)
        {
            ListItem item = ddl.Items.FindByText(status);
            if (item != null)
            {
                ddl.ClearSelection();
                item.Selected = true;
            }
        }
    }

    protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "viewItems")
        {
            int orderId = Convert.ToInt32(e.CommandArgument);
            BindItems(orderId);
        }
        else if (e.CommandName == "saveStatus")
        {
            int orderId = Convert.ToInt32(e.CommandArgument);
            SaveStatus(orderId, (LinkButton)e.CommandSource);
        }
    }

    private void BindItems(int orderId)
    {
        litOrderId.Text = orderId.ToString();

        // Preferred path (if order_product has product_name, unit_price, quantity)
        const string sqlSnap = @"
SELECT
    COALESCE(op.product_name, p.name) AS product_name,
    COALESCE(op.unit_price,  p.price) AS unit_price,
    COALESCE(op.quantity,    1)       AS quantity,
    CAST(COALESCE(op.unit_price, p.price) * COALESCE(op.quantity, 1) AS DECIMAL(10,2)) AS line_total
FROM dbo.order_product op
LEFT JOIN dbo.products p ON p.id = op.product_id
WHERE op.order_id = @id
ORDER BY op.id ASC;";

        DataTable dt;

        try
        {
            // Try snapshot-first query
            dt = DataAccess.Query(sqlSnap, new object[,] { { "@id", orderId } });
        }
        catch
        {
            // Fallback if snapshot columns don't exist: use current product name/price, assume quantity = 1
            const string sqlFallback = @"
SELECT
    p.name AS product_name,
    p.price AS unit_price,
    1       AS quantity,
    CAST(p.price * 1 AS DECIMAL(10,2)) AS line_total
FROM dbo.order_product op
JOIN dbo.products p ON p.id = op.product_id
WHERE op.order_id = @id
ORDER BY op.id ASC;";
            dt = DataAccess.Query(sqlFallback, new object[,] { { "@id", orderId } });
        }

        gvItems.DataSource = dt;
        gvItems.DataBind();
        pnlItems.Visible = true;

        // ---- Grand Total (footer) ----
        decimal grand = 0m;

        // Prefer the header total from dbo.[order]
        var dtHead = DataAccess.Query(
            "SELECT total_amount FROM dbo.[order] WHERE id=@id",
            new object[,] { { "@id", orderId } });

        if (dtHead.Rows.Count > 0 && dtHead.Rows[0]["total_amount"] != DBNull.Value)
        {
            grand = Convert.ToDecimal(dtHead.Rows[0]["total_amount"]);
        }
        else
        {
            // Fallback: sum the line totals we just bound
            foreach (DataRow r in dt.Rows)
                if (r["line_total"] != DBNull.Value)
                    grand += Convert.ToDecimal(r["line_total"]);
        }

        if (gvItems.Rows.Count > 0 && gvItems.FooterRow != null)
        {
            // Columns: 0=Product, 1=Unit, 2=Qty, 3=Total price
            gvItems.FooterRow.Cells[2].Text = "Total price";
            gvItems.FooterRow.Cells[3].Text = grand.ToString("0.00");
            gvItems.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Right;
            gvItems.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
            gvItems.FooterRow.Font.Bold = true;
        }

    }

    private void SaveStatus(int orderId, LinkButton btnSource)
    {
        try
        {
            GridViewRow row = (GridViewRow)btnSource.NamingContainer;
            var ddl = (DropDownList)row.FindControl("ddlStatus");
            if (ddl == null) return;

            string newStatus = ddl.SelectedValue ?? "Pending";

            // Get current status
            DataTable dt = DataAccess.Query("SELECT status FROM dbo.[order] WHERE id=@id",
                                             new object[,] { { "@id", orderId } });
            if (dt.Rows.Count == 0) { lblAdmin.Text = "Order not found."; return; }

            string oldStatus = Convert.ToString(dt.Rows[0]["status"]);
            if (string.Equals(oldStatus, newStatus, StringComparison.OrdinalIgnoreCase))
            {
                lblAdmin.Text = "No change.";
                return;
            }

            // Update
            using (var con = new SqlConnection(DataAccess.ConnectionString))
            using (var cmd = new SqlCommand("UPDATE dbo.[order] SET status=@s WHERE id=@id", con))
            {
                cmd.Parameters.Add("@s", SqlDbType.VarChar, 30).Value = newStatus;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = orderId;
                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblAdmin.Text = "Status updated.";
            BindOrders();
            BindItems(orderId);
        }
        catch (Exception ex)
        {
            lblAdmin.Text = "Failed to update status: " + ex.Message;
        }
    }
}
