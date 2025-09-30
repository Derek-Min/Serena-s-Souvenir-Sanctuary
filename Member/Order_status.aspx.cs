using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Member_Orders : Page
{
    // ----- Optional overrides (leave null to auto-detect where possible) -----
    private const string OVERRIDE_ORDERS_SCHEMA = "dbo";
    private const string OVERRIDE_ORDERS_TABLE = "order";   // your table is [dbo].[order]

    private const string OVERRIDE_ITEMS_SCHEMA = null;       // e.g. "dbo"
    private const string OVERRIDE_ITEMS_TABLE = null;       // e.g. "order_product"

    private const string OVERRIDE_QTY = null;             // items table: quantity column
    private const string OVERRIDE_PRICE = null;             // items table: unit price column
    private const string OVERRIDE_AMOUNT = null;             // items table: line total column

    // ----- resolved names -----
    private string _ordersSchema, _ordersName;
    private string _itemsSchema, _itemsName;
    private string _qtyCol, _priceCol, _amountCol, _statusCol, _dateCol, _cancelledAtCol;
    private string _custNameCol, _custPhoneCol, _custAddrCol;

    protected void Page_Load(object sender, EventArgs e)
    {
        int customerId = GetCurrentCustomerId();
        if (customerId <= 0)
        {
            Response.Redirect("~/Member/Login.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl));
            return;
        }

        EnsureSchemaResolved();

        if (!IsPostBack)
            BindOrders(customerId);
    }

    private int GetCurrentCustomerId()
    {
        try { return DataAccess.CurrentCustomerIdOrZero(); }
        catch
        {
            object o = Session["CustomerId"];
            return (o == null) ? 0 : Convert.ToInt32(o);
        }
    }

    private void BindOrders(int customerId)
    {
        try
        {
            DataTable dt = GetOrderHeaders(customerId);
            gvOrders.DataSource = dt;
            gvOrders.DataBind();

            pnlEmpty.Visible = (dt == null || dt.Rows.Count == 0);
            pnlMsg.Visible = false;
            pnlOrderInfo.Visible = false;
            pnlItems.Visible = false;
        }
        catch (Exception ex)
        {
            pnlMsg.Visible = true;
            pnlMsg.CssClass = "alert alert-danger";
            litMsg.Text = "Could not load orders: " + ex.Message;
            pnlEmpty.Visible = true;
        }
    }

    private bool HasUsableItemMoney()
    {
        return (!string.IsNullOrEmpty(_amountCol)) ||
               (!string.IsNullOrEmpty(_priceCol) && !string.IsNullOrEmpty(_qtyCol));
    }

    // ===== Grid events =====

    protected void gvOrders_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (gvOrders.SelectedDataKey == null) return;

        int orderId = Convert.ToInt32(gvOrders.SelectedDataKey.Values["OrderId"]);
        litOrderNo.Text = "#" + orderId;

        LoadOrderContact(orderId);
        BindItems(orderId);               // show items + footer total
        pnlItems.Visible = true;
    }

    protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (!string.Equals(e.CommandName, "CancelOrder", StringComparison.OrdinalIgnoreCase)) return;

        int rowIndex = Convert.ToInt32(e.CommandArgument);
        int orderId = Convert.ToInt32(gvOrders.DataKeys[rowIndex].Values["OrderId"]);
        string status = Convert.ToString(gvOrders.DataKeys[rowIndex].Values["Status"]);

        if (!"Pending".Equals(status, StringComparison.OrdinalIgnoreCase))
        {
            pnlMsg.Visible = true;
            pnlMsg.CssClass = "alert alert-warning";
            litMsg.Text = "Only pending orders can be cancelled.";
            return;
        }

        string ordersFull = Bracketed(_ordersSchema, _ordersName);
        string sql = "UPDATE " + ordersFull + " SET status = N'Cancelled'";
        if (!string.IsNullOrEmpty(_cancelledAtCol)) sql += ", " + _cancelledAtCol + " = GETDATE()";
        sql += " WHERE id = @id AND status = N'Pending'";

        DataAccess.Execute(sql, new object[,] { { "@id", orderId } });

        BindOrders(GetCurrentCustomerId());
        pnlMsg.Visible = true;
        pnlMsg.CssClass = "alert alert-success";
        litMsg.Text = "Order #" + orderId + " has been cancelled.";
    }

    protected void gvOrders_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow) return;

        DataRowView rv = e.Row.DataItem as DataRowView;
        string status = rv == null ? null : Convert.ToString(rv["Status"]);
        int cancelColIndex = gvOrders.Columns.Count - 1; // last column = Cancel button field

        if (!"Pending".Equals(status, StringComparison.OrdinalIgnoreCase))
        {
            if (cancelColIndex >= 0 && e.Row.Cells[cancelColIndex].Controls.Count > 0)
                e.Row.Cells[cancelColIndex].Controls[0].Visible = false;
        }
    }

    // ===== schema helpers =====

    private string Bracketed(string schema, string name)
    {
        return "[" + schema + "].[" + name + "]";
    }

    private void EnsureSchemaResolved()
    {
        // orders
        _ordersSchema = OVERRIDE_ORDERS_SCHEMA;
        _ordersName = OVERRIDE_ORDERS_TABLE;

        // items (optional)
        _itemsSchema = OVERRIDE_ITEMS_SCHEMA;
        _itemsName = OVERRIDE_ITEMS_TABLE;

        if (string.IsNullOrEmpty(_itemsSchema) || string.IsNullOrEmpty(_itemsName))
            ResolveFirstExistingTable(new string[] { "order_product", "order_item", "order_items", "order_detail", "order_details" }, out _itemsSchema, out _itemsName);

        // items columns (if items table exists)
        _qtyCol = OVERRIDE_QTY;
        _priceCol = OVERRIDE_PRICE;
        _amountCol = OVERRIDE_AMOUNT;

        if (!string.IsNullOrEmpty(_itemsSchema) && !string.IsNullOrEmpty(_itemsName))
            DiscoverMoneyColumns();

        // orders fields
        _statusCol = ResolveFirstExistingColumn(_ordersSchema, _ordersName, new string[] { "status", "order_status", "state" }) ?? "status";
        _dateCol = ResolveFirstExistingColumn(_ordersSchema, _ordersName, new string[] { "created_at", "order_date", "date" }) ?? "order_date";
        _cancelledAtCol = ResolveFirstExistingColumn(_ordersSchema, _ordersName, new string[] { "cancelled_at", "canceled_at", "cancelledon" });

        _custNameCol = ResolveFirstExistingColumn(_ordersSchema, _ordersName, new string[] { "customer_name", "full_name", "name", "recipient_name", "ship_name" });
        _custPhoneCol = ResolveFirstExistingColumn(_ordersSchema, _ordersName, new string[] { "phone", "phone_number", "tel", "contact", "mobile" });
        _custAddrCol = ResolveFirstExistingColumn(_ordersSchema, _ordersName, new string[] { "address", "shipping_address", "ship_address", "addr", "address1", "street" });
    }

    private void ResolveFirstExistingTable(string[] names, out string schema, out string table)
    {
        schema = null; table = null;

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < names.Length; i++)
        {
            if (i > 0) sb.Append(",");
            sb.Append("'").Append(names[i].Replace("'", "''")).Append("'");
        }

        DataTable dt = DataAccess.Query(
            "SELECT TOP (1) s.name AS s, t.name AS t FROM sys.tables t " +
            "JOIN sys.schemas s ON s.schema_id = t.schema_id " +
            "WHERE t.name IN (" + sb.ToString() + ") ORDER BY t.name;");

        if (dt.Rows.Count > 0)
        {
            schema = Convert.ToString(dt.Rows[0]["s"]);
            table = Convert.ToString(dt.Rows[0]["t"]);
        }
    }

    private string ResolveFirstExistingColumn(string schema, string table, string[] candidates)
    {
        if (string.IsNullOrEmpty(schema) || string.IsNullOrEmpty(table)) return null;

        for (int i = 0; i < candidates.Length; i++)
        {
            DataTable dt = DataAccess.Query(
                "SELECT 1 FROM sys.columns c " +
                "JOIN sys.tables t  ON c.object_id = t.object_id " +
                "JOIN sys.schemas s ON s.schema_id = t.schema_id " +
                "WHERE s.name = @sch AND t.name = @tbl AND c.name = @col",
                new object[,] { { "@sch", schema }, { "@tbl", table }, { "@col", candidates[i] } });

            if (dt.Rows.Count > 0) return candidates[i];
        }
        return null;
    }

    private void DiscoverMoneyColumns()
    {
        DataTable cols = DataAccess.Query(
            "SELECT c.name AS n, ty.name AS t " +
            "FROM sys.columns c " +
            "JOIN sys.tables  tb ON c.object_id = tb.object_id " +
            "JOIN sys.schemas sc ON sc.schema_id = tb.schema_id " +
            "JOIN sys.types   ty ON ty.user_type_id = c.user_type_id " +
            "WHERE sc.name = @sch AND tb.name = @tbl",
            new object[,] { { "@sch", _itemsSchema }, { "@tbl", _itemsName } });

        // helpers (C#5-friendly)
        Func<string, string> L = s => (s ?? "").ToLowerInvariant();
        Func<string, bool> IsInt = t =>
        {
            t = L(t);
            return (t == "int" || t == "bigint" || t == "smallint" || t == "tinyint");
        };
        Func<string, bool> IsNum = t =>
        {
            t = L(t);
            return (t == "decimal" || t == "numeric" || t == "money" || t == "smallmoney" || t == "float" || t == "real");
        };

        if (_qtyCol == null)
        {
            for (int i = 0; i < cols.Rows.Count; i++)
            {
                string n = Convert.ToString(cols.Rows[i]["n"]);
                string t = Convert.ToString(cols.Rows[i]["t"]);
                string nl = L(n);
                if (IsInt(t) && (nl == "qty" || nl == "quantity" || nl.IndexOf("qty", StringComparison.Ordinal) >= 0 || nl.IndexOf("quant", StringComparison.Ordinal) >= 0))
                { _qtyCol = n; break; }
            }
        }

        if (_priceCol == null)
        {
            for (int i = 0; i < cols.Rows.Count; i++)
            {
                string n = Convert.ToString(cols.Rows[i]["n"]);
                string t = Convert.ToString(cols.Rows[i]["t"]);
                string nl = L(n);
                if (IsNum(t) && (nl == "unit_price" || nl == "price" || (nl.IndexOf("unit", StringComparison.Ordinal) >= 0 && nl.IndexOf("price", StringComparison.Ordinal) >= 0) || nl.IndexOf("unitprice", StringComparison.Ordinal) >= 0 || nl.IndexOf("cost", StringComparison.Ordinal) >= 0))
                { _priceCol = n; break; }
            }
        }

        if (_amountCol == null)
        {
            for (int i = 0; i < cols.Rows.Count; i++)
            {
                string n = Convert.ToString(cols.Rows[i]["n"]);
                string t = Convert.ToString(cols.Rows[i]["t"]);
                string nl = L(n);
                if (IsNum(t) && (nl.IndexOf("amount", StringComparison.Ordinal) >= 0 || nl.IndexOf("total", StringComparison.Ordinal) >= 0 || nl.IndexOf("line_total", StringComparison.Ordinal) >= 0 || nl.IndexOf("subtotal", StringComparison.Ordinal) >= 0))
                { _amountCol = n; break; }
            }
        }
    }

    // ===== Data =====

    private DataTable GetOrderHeaders(int customerId)
    {
        string ordersFull = Bracketed(_ordersSchema, _ordersName);

        bool hasItemsTable = (!string.IsNullOrEmpty(_itemsSchema) && !string.IsNullOrEmpty(_itemsName));
        bool useItemsMoney = hasItemsTable && HasUsableItemMoney();

        string subtotalExpr, itemsCountExpr;

        if (useItemsMoney)
        {
            string itemsFull = Bracketed(_itemsSchema, _itemsName);

            if (!string.IsNullOrEmpty(_priceCol) && !string.IsNullOrEmpty(_qtyCol))
                subtotalExpr = "ISNULL((SELECT SUM(op." + _qtyCol + " * op." + _priceCol + ") FROM " + itemsFull + " op WHERE op.order_id = o.id), 0)";
            else
                subtotalExpr = "ISNULL((SELECT SUM(op." + _amountCol + ") FROM " + itemsFull + " op WHERE op.order_id = o.id), 0)";

            itemsCountExpr = (!string.IsNullOrEmpty(_qtyCol))
                ? "ISNULL((SELECT SUM(op." + _qtyCol + ") FROM " + itemsFull + " op WHERE op.order_id = o.id), 0)"
                : "ISNULL((SELECT COUNT(*) FROM " + itemsFull + " op WHERE op.order_id = o.id), 0)";
        }
        else
        {
            // fallback to header values when items table is missing or unusable
            subtotalExpr = "o.total_amount";
            itemsCountExpr = "o.quantity";
        }

        string statusExpr = "ISNULL(o." + _statusCol + ", N'Pending')";
        string dateExpr = "ISNULL(o." + _dateCol + ", GETDATE())";

        string sql =
            "SELECT o.id AS OrderId," +
            " " + statusExpr + " AS Status," +
            " " + dateExpr + " AS CreatedAt," +
            " " + subtotalExpr + " AS Subtotal," +
            " " + itemsCountExpr + " AS ItemsCount" +
            " FROM " + ordersFull + " o WHERE o.customer_id = @cid ORDER BY o.id DESC;";

        return DataAccess.Query(sql, new object[,] { { "@cid", customerId } });
    }

    private void LoadOrderContact(int orderId)
    {
        string ordersFull = Bracketed(_ordersSchema, _ordersName);

        if (string.IsNullOrEmpty(_custNameCol) && string.IsNullOrEmpty(_custPhoneCol) && string.IsNullOrEmpty(_custAddrCol))
        { pnlOrderInfo.Visible = false; return; }

        string cols = "id";
        if (!string.IsNullOrEmpty(_custNameCol)) cols += ", " + _custNameCol + " AS CustName";
        if (!string.IsNullOrEmpty(_custPhoneCol)) cols += ", " + _custPhoneCol + " AS CustPhone";
        if (!string.IsNullOrEmpty(_custAddrCol)) cols += ", " + _custAddrCol + " AS CustAddr";

        DataTable dt = DataAccess.Query("SELECT " + cols + " FROM " + ordersFull + " WHERE id = @id",
                                        new object[,] { { "@id", orderId } });

        if (dt.Rows.Count == 0) { pnlOrderInfo.Visible = false; return; }

        DataRow r = dt.Rows[0];
        litCustName.Text = HttpUtility.HtmlEncode(GetVal(r, "CustName"));
        litPhone.Text = HttpUtility.HtmlEncode(GetVal(r, "CustPhone"));
        string addr = GetVal(r, "CustAddr");
        litAddress.Text = string.IsNullOrEmpty(addr) ? "" : HttpUtility.HtmlEncode(addr).Replace("\r\n", "<br/>").Replace("\n", "<br/>");

        pnlOrderInfo.Visible = (!string.IsNullOrEmpty(litCustName.Text) || !string.IsNullOrEmpty(litPhone.Text) || !string.IsNullOrEmpty(addr));
    }

    private static string GetVal(DataRow r, string col)
    {
        return (r.Table.Columns.Contains(col) && r[col] != DBNull.Value) ? Convert.ToString(r[col]) : "";
    }

    // ========== Items binding with footer Grand Total ==========
    private void BindItems(int orderId)
    {
        litOrderNo.Text = "#" + orderId;

        // Prefer snapshot columns on order_product; fall back to products if missing
        const string sqlSnap =
@"SELECT
    COALESCE(op.product_name, p.name) AS ProductName,
    COALESCE(op.unit_price,  p.price) AS UnitPrice,
    COALESCE(op.quantity,    1)       AS Qty,
    CAST(COALESCE(op.unit_price, p.price) * COALESCE(op.quantity, 1) AS DECIMAL(10,2)) AS LineTotal
FROM dbo.order_product op
LEFT JOIN dbo.products p ON p.id = op.product_id
WHERE op.order_id = @id
ORDER BY op.id ASC;";

        DataTable dt;
        try
        {
            dt = DataAccess.Query(sqlSnap, new object[,] { { "@id", orderId } });
        }
        catch
        {
            const string sqlFallback =
@"SELECT
    p.name  AS ProductName,
    p.price AS UnitPrice,
    1       AS Qty,
    CAST(p.price * 1 AS DECIMAL(10,2)) AS LineTotal
FROM dbo.order_product op
JOIN dbo.products p ON p.id = op.product_id
WHERE op.order_id = @id
ORDER BY op.id ASC;";
            dt = DataAccess.Query(sqlFallback, new object[,] { { "@id", orderId } });
        }

        gvItems.DataSource = dt;
        gvItems.DataBind();
        pnlItems.Visible = true;

        // ---- Grand Total: prefer header total from dbo.[order], else sum lines ----
        decimal grand = 0m;
        DataTable head = DataAccess.Query(
            "SELECT total_amount FROM dbo.[order] WHERE id=@id",
            new object[,] { { "@id", orderId } });

        if (head.Rows.Count > 0 && head.Rows[0]["total_amount"] != DBNull.Value)
        {
            grand = Convert.ToDecimal(head.Rows[0]["total_amount"]);
        }
        else
        {
            for (int i = 0; i < dt.Rows.Count; i++)
                if (dt.Rows[i]["LineTotal"] != DBNull.Value)
                    grand += Convert.ToDecimal(dt.Rows[i]["LineTotal"]);
        }

        // Footer: columns are 0=Product, 1=Qty, 2=Unit(RM), 3=Line(RM)
        if (gvItems.ShowFooter && gvItems.Rows.Count > 0 && gvItems.FooterRow != null)
        {
            gvItems.FooterRow.Cells[2].Text = "Total price";
            gvItems.FooterRow.Cells[3].Text = grand.ToString("0.00");
            gvItems.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Right;
            gvItems.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
            gvItems.FooterRow.Font.Bold = true;
        }
    }
}
