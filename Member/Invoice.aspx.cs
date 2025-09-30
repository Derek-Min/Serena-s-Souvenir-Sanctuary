using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Member_Invoice : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            Response.Redirect("~/Member/Login.aspx");
            return;
        }
        if (!IsPostBack)
        {
            int orderId;
            if (!int.TryParse(Request.QueryString["id"], out orderId))
            {
                lblError.Text = "Invalid order id.";
                return;
            }
            LoadInvoice(orderId);
        }
    }

    private int ReadOrderId()
    {
        // 1) normal: ?id=123
        string raw = Request.QueryString["id"] ?? Request.QueryString["orderId"];
        int id;
        if (int.TryParse((raw ?? "").Trim(), out id) && id > 0) return id;

        // 2) fallback: last order placed in this session
        object last = Session["LastOrderId"];
        if (last != null && int.TryParse(last.ToString(), out id) && id > 0) return id;

        return 0;
    }

    private void LoadInvoice(int orderId)
    {
        int cid = DataAccess.CurrentCustomerIdOrZero();
        if (cid <= 0) { lblError.Text = "Please sign in."; return; }

        try
        {
            using (SqlConnection con = new SqlConnection(DataAccess.ConnectionString))
            {
                con.Open();

                // ----- Header: order + customer + address -----
                SqlCommand cmdHdr = new SqlCommand(@"
SELECT TOP 1
    o.id,
    o.order_date,
    o.payment_type,
    o.total_amount,
    c.fullname,
    c.email,
    c.phone,
    ca.address,
    ca.postal_code,
    ca.city
FROM dbo.[order] o
JOIN dbo.customers c        ON c.id = o.customer_id
LEFT JOIN dbo.customer_address ca ON ca.id = o.address_id
WHERE o.id = @id AND o.customer_id = @cid;", con);

                cmdHdr.Parameters.Add("@id", SqlDbType.Int).Value = orderId;
                cmdHdr.Parameters.Add("@cid", SqlDbType.Int).Value = cid;

                DataTable hdr = new DataTable();
                new SqlDataAdapter(cmdHdr).Fill(hdr);

                if (hdr.Rows.Count == 0) { lblError.Text = "Order not found."; return; }

                DataRow r = hdr.Rows[0];
                lblOrderNo.Text = "#" + Convert.ToInt32(r["id"]);
                lblOrderDate.Text = Convert.ToDateTime(r["order_date"]).ToString("yyyy-MM-dd HH:mm");
                lblPayment.Text = Convert.ToString(r["payment_type"]);
                lblCustomerName.Text = Convert.ToString(r["fullname"]);
                lblEmail.Text = Convert.ToString(r["email"]);
                lblPhone.Text = Convert.ToString(r["phone"]);

                string addr = Convert.ToString(r["address"]);
                string postal = Convert.ToString(r["postal_code"]);
                string city = Convert.ToString(r["city"]);
                lblAddress.Text = addr;
                lblCityPostal.Text = (string.IsNullOrWhiteSpace(postal) && string.IsNullOrWhiteSpace(city)) ? "" : (postal + " " + city).Trim();

                decimal headerTotal = (r["total_amount"] == DBNull.Value) ? 0m : Convert.ToDecimal(r["total_amount"]);

                // ----- Items: detect snapshot columns on order_product -----
                Func<string, bool> HasCol = delegate (string col)
                {
                    using (SqlCommand chk = new SqlCommand(@"
SELECT 1
FROM sys.columns c
JOIN sys.tables  t ON c.object_id = t.object_id
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE s.name = 'dbo' AND t.name = 'order_product' AND c.name = @col;", con))
                    {
                        chk.Parameters.Add("@col", SqlDbType.NVarChar, 128).Value = col;
                        object o = chk.ExecuteScalar();
                        return (o != null);
                    }
                };

                string nameCol = HasCol("product_name") ? "product_name" : (HasCol("name") ? "name" : null);
                string qtyCol = HasCol("quantity") ? "quantity" : (HasCol("qty") ? "qty" : null);
                string priceCol = HasCol("unit_price") ? "unit_price" : (HasCol("price") ? "price" : null);

                Func<string, string> Br = s => "[" + s + "]";
                string productExpr = !string.IsNullOrEmpty(nameCol) ? "op." + Br(nameCol) : "p.name";
                string qtyExpr = !string.IsNullOrEmpty(qtyCol) ? "op." + Br(qtyCol) : "1";
                string priceExpr = !string.IsNullOrEmpty(priceCol) ? "op." + Br(priceCol) : "p.price";

                string sqlItems =
                    "SELECT " +
                    productExpr + " AS product_name, " +
                    qtyExpr + " AS quantity, " +
                    priceExpr + " AS unit_price, " +
                    "CAST((" + qtyExpr + ") * (" + priceExpr + ") AS DECIMAL(18,2)) AS line_total " +
                    "FROM dbo.order_product op " +
                    "LEFT JOIN dbo.products p ON p.id = op.product_id " +
                    "WHERE op.order_id = @id " +
                    "ORDER BY op.id;";

                SqlCommand cmdItems = new SqlCommand(sqlItems, con);
                cmdItems.Parameters.Add("@id", SqlDbType.Int).Value = orderId;

                DataTable items = new DataTable();
                new SqlDataAdapter(cmdItems).Fill(items);

                repItems.DataSource = items;
                repItems.DataBind();

                decimal subtotal = 0m;
                for (int i = 0; i < items.Rows.Count; i++)
                {
                    if (items.Rows[i]["line_total"] != DBNull.Value)
                        subtotal += Convert.ToDecimal(items.Rows[i]["line_total"]);
                }
                if (subtotal <= 0 && headerTotal > 0) subtotal = headerTotal;

                lblSubTotal.Text = subtotal.ToString("0.00");
                lblGrandTotal.Text = subtotal.ToString("0.00");
            }
        }
        catch (Exception ex)
        {
            lblError.Text = "Could not load invoice. " + ex.Message;
            System.Diagnostics.Trace.TraceError(ex.ToString());
        }
    }

}