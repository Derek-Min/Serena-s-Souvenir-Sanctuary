using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web;

public partial class Admin_Reports : System.Web.UI.Page
{
    private string ConnStr
    {
        get { return ConfigurationManager.ConnectionStrings["AppDb"].ConnectionString; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        bool isAuthenticated = (Context.User != null &&
                                Context.User.Identity != null &&
                                Context.User.Identity.IsAuthenticated);
        if (!isAuthenticated)
        {
            Response.Redirect("~/Member/Login.aspx");
            return;
        }

        // If you gatekeep admin by fixed email, do it here (optional)
        // string fixedAdmin = ConfigurationManager.AppSettings["FixedAdminEmail"];
        // bool isAdmin = !string.IsNullOrEmpty(fixedAdmin) &&
        //                string.Equals(Context.User.Identity.Name, fixedAdmin, StringComparison.OrdinalIgnoreCase);
        // if (!isAdmin) { Response.Redirect("~/Public_Pages/Default.aspx"); return; }

        if (!IsPostBack)
        {
            mvReports.ActiveViewIndex = 0; // Orders default
            SetActiveButtons();
        }
    }

    // ----- Switch buttons -----
    protected void btnShowOrders_Click(object sender, EventArgs e) { mvReports.ActiveViewIndex = 0; ResetViews(); }
    protected void btnShowProducts_Click(object sender, EventArgs e) { mvReports.ActiveViewIndex = 1; ResetViews(); }
    protected void btnShowCustomers_Click(object sender, EventArgs e) { mvReports.ActiveViewIndex = 2; ResetViews(); }
    protected void btnShowAddresses_Click(object sender, EventArgs e) { mvReports.ActiveViewIndex = 3; ResetViews(); }

    private void ResetViews()
    {
        SetActiveButtons();
        gvOrders.Visible = false;
        gvProducts.Visible = false;
        gvCustomers.Visible = false;
        gvAddresses.Visible = false;
    }

    private void SetActiveButtons()
    {
        int idx = mvReports.ActiveViewIndex;
        btnShowOrders.CssClass = (idx == 0) ? "btn btn-primary" : "btn btn-outline-primary";
        btnShowProducts.CssClass = (idx == 1) ? "btn btn-primary" : "btn btn-outline-primary";
        btnShowCustomers.CssClass = (idx == 2) ? "btn btn-primary" : "btn btn-outline-primary";
        btnShowAddresses.CssClass = (idx == 3) ? "btn btn-primary" : "btn btn-outline-primary";
    }

    // ----- Preview buttons -----
    protected void btnPreviewOrders_Click(object sender, EventArgs e)
    {
        try { var dt = GetOrders(); gvOrders.DataSource = dt; gvOrders.DataBind(); gvOrders.Visible = true; }
        catch (Exception ex) { ShowError(ex); }
    }

    protected void btnPreviewProducts_Click(object sender, EventArgs e)
    {
        try { var dt = GetProducts(); gvProducts.DataSource = dt; gvProducts.DataBind(); gvProducts.Visible = true; }
        catch (Exception ex) { ShowError(ex); }
    }

    protected void btnPreviewCustomers_Click(object sender, EventArgs e)
    {
        try { var dt = GetCustomers(); gvCustomers.DataSource = dt; gvCustomers.DataBind(); gvCustomers.Visible = true; }
        catch (Exception ex) { ShowError(ex); }
    }

    protected void btnPreviewAddresses_Click(object sender, EventArgs e)
    {
        try { var dt = GetAddresses(); gvAddresses.DataSource = dt; gvAddresses.DataBind(); gvAddresses.Visible = true; }
        catch (Exception ex) { ShowError(ex); }
    }

    // ----- Download buttons -----
    protected void btnDownloadOrders_Click(object sender, EventArgs e)
    {
        try { var dt = GetOrders(); WriteCsvToResponse(dt, "Orders_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"); }
        catch (Exception ex) { ShowError(ex); }
    }

    protected void btnDownloadProducts_Click(object sender, EventArgs e)
    {
        try { var dt = GetProducts(); WriteCsvToResponse(dt, "Products_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"); }
        catch (Exception ex) { ShowError(ex); }
    }

    protected void btnDownloadCustomers_Click(object sender, EventArgs e)
    {
        try { var dt = GetCustomers(); WriteCsvToResponse(dt, "Customers_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"); }
        catch (Exception ex) { ShowError(ex); }
    }

    protected void btnDownloadAddresses_Click(object sender, EventArgs e)
    {
        try { var dt = GetAddresses(); WriteCsvToResponse(dt, "Addresses_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"); }
        catch (Exception ex) { ShowError(ex); }
    }

    // ===== Data loaders =====

    private DataTable GetOrders()
    {
        DateTime? from = GetFromDateInclusive(txtFromDate.Text);
        DateTime? toEx = GetToDateExclusive(txtToDate.Text);
        string status = ddlOrderStatus.SelectedValue;

        using (SqlConnection conn = new SqlConnection(ConnStr))
        using (SqlCommand cmd = new SqlCommand(BuildOrdersSql(from, toEx, status), conn))
        {
            if (from.HasValue) cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = from.Value;
            if (toEx.HasValue) cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toEx.Value;
            if (!string.IsNullOrEmpty(status)) cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;

            var dt = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            return dt;
        }

    }

    private DataTable GetProducts()
    {
        DateTime? from = ParseDate(txtFromDate.Text);
        DateTime? to = ParseDate(txtToDate.Text);

        using (SqlConnection conn = new SqlConnection(ConnStr))
        {
            conn.Open();

            // Find table name: prefers dbo.products, then dbo.product
            string tableName = ResolveProductsTableName(conn);
            if (string.IsNullOrEmpty(tableName))
                throw new Exception("Products table not found. Expected [dbo].[products] or [dbo].[product].");

            // Read available columns (lowercased for matching)
            var cols = ReadColumnSet(conn, tableName);

            // Build dynamic SELECT that only uses columns that exist
            string sql = BuildProductsDynamicSql(tableName, cols, from, to);

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (from.HasValue) cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = from.Value;
                if (to.HasValue) cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = to.Value.AddDays(1);

                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }
    }

    private static string ResolveProductsTableName(SqlConnection conn)
    {
        // returns "dbo.products" or "dbo.product" (no brackets)
        const string sql = @"
SELECT TOP(1) s.name + '.' + t.name AS full_name
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE t.name IN ('products','product')
ORDER BY CASE WHEN t.name='products' THEN 0 ELSE 1 END;";
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            object o = cmd.ExecuteScalar();
            return (o == null || o == DBNull.Value) ? null : o.ToString();
        }
    }

    private static System.Collections.Generic.HashSet<string> ReadColumnSet(SqlConnection conn, string schemaAndTable)
    {
        const string sql = @"SELECT LOWER(c.name) FROM sys.columns c WHERE c.object_id = OBJECT_ID(@obj)";
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.Add("@obj", SqlDbType.NVarChar, 256).Value = schemaAndTable; // e.g., dbo.products
            var set = new System.Collections.Generic.HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read()) set.Add(r.GetString(0));
            return set;
        }
    }

    private static string Quote(string identifier)
    {
        // bracket-quote SQL identifiers safely
        return "[" + identifier.Replace("]", "]]") + "]";
    }

    private static string FirstMatch(System.Collections.Generic.HashSet<string> cols, string[] candidates)
    {
        for (int i = 0; i < candidates.Length; i++)
        {
            if (cols.Contains(candidates[i])) return candidates[i];
        }
        return null;
    }

    private static string BuildProductsDynamicSql(string schemaAndTable, System.Collections.Generic.HashSet<string> cols,
                                                  System.DateTime? from, System.DateTime? to)
    {
        // Map friendly names to whatever column exists
        string idCol = FirstMatch(cols, new[] { "productid", "product_id", "id", "pid" });
        string nameCol = FirstMatch(cols, new[] { "name", "productname", "title" });
        string catCol = FirstMatch(cols, new[] { "category", "category_id", "type" });
        string priceCol = FirstMatch(cols, new[] { "price", "unit_price", "amount", "cost" });
        string stockCol = FirstMatch(cols, new[] { "stock", "quantity", "qty", "onhand" });
        string created = FirstMatch(cols, new[] { "createdat", "created_at", "createddate", "create_date", "createdon", "datecreated" });
        string updated = FirstMatch(cols, new[] { "updatedat", "updated_at", "updateddate", "update_date", "updatedon", "dateupdated" });

        // Build SELECT list with only available columns, alias to friendly headers
        var sb = new StringBuilder("SELECT ");
        bool first = true;
        Action<string, string> add = (col, alias) =>
        {
            if (string.IsNullOrEmpty(col)) return;
            if (!first) sb.Append(", ");
            sb.Append("p.").Append(Quote(col)).Append(" AS ").Append(Quote(alias));
            first = false;
        };

        add(idCol, "ProductId");
        add(nameCol, "Name");
        add(catCol, "Category");
        add(priceCol, "Price");
        add(stockCol, "Stock");
        add(created, "CreatedAt");
        add(updated, "UpdatedAt");

        // Fallback if nothing matched: select * to show something
        if (first) sb.Append("p.*");

        sb.Append(" FROM ").Append(Quote(schemaAndTable.Split('.')[0]))
          .Append(".").Append(Quote(schemaAndTable.Split('.')[1])).Append(" p");

        // WHERE by dates only if matching columns exist
        var hasWhere = false;
        if (from.HasValue || to.HasValue)
        {
            // Prefer CreatedAt; else UpdatedAt
            string dateCol = created ?? updated;
            if (!string.IsNullOrEmpty(dateCol))
            {
                if (!hasWhere) { sb.Append(" WHERE "); hasWhere = true; }
                bool needAnd = false;
                if (from.HasValue) { sb.Append("p.").Append(Quote(dateCol)).Append(" >= @FromDate"); needAnd = true; }
                if (to.HasValue)
                {
                    if (needAnd) sb.Append(" AND ");
                    sb.Append("p.").Append(Quote(dateCol)).Append(" < @ToDate");
                }
            }
        }

        // ORDER BY: Name if possible, else Id, else 1
        if (!string.IsNullOrEmpty(nameCol))
            sb.Append(" ORDER BY p.").Append(Quote(nameCol));
        else if (!string.IsNullOrEmpty(idCol))
            sb.Append(" ORDER BY p.").Append(Quote(idCol)).Append(" DESC");
        else
            sb.Append(" ORDER BY 1");

        return sb.ToString();
    }



    private DataTable GetCustomers()
    {
        using (SqlConnection conn = new SqlConnection(ConnStr))
        using (SqlCommand cmd = new SqlCommand(BuildCustomersSql(), conn))
        {
            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
            return dt;
        }
    }

    private DataTable GetAddresses()
    {
        using (SqlConnection conn = new SqlConnection(ConnStr))
        using (SqlCommand cmd = new SqlCommand(BuildAddressesSql(), conn))
        {
            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
            return dt;
        }
    }

    // ===== SQL builders =====

    private string BuildOrdersSql(DateTime? from, DateTime? to, string status)
    {
        var sb = new StringBuilder(@"
SELECT 
    o.[id]           AS OrderId,
    o.[order_date]   AS OrderDate,
    c.[fullname]     AS CustomerName,
    o.[status]       AS Status,
    o.[total_amount] AS TotalAmount
FROM   [dbo].[order] AS o
LEFT JOIN [dbo].[customers] AS c ON c.[id] = o.[customer_id]
WHERE  1=1");

        if (from.HasValue) sb.Append(" AND o.[order_date] >= @FromDate");
        if (to.HasValue) sb.Append(" AND o.[order_date] <  @ToDate");
        if (!string.IsNullOrEmpty(status)) sb.Append(" AND o.[status] = @Status");

        sb.Append(" ORDER BY o.[order_date] DESC, o.[id] DESC");
        return sb.ToString();
    }

    // === Customers SQL ===
    private string BuildCustomersSql()
    {
        return @"
SELECT 
    c.[id]       AS CustomerId,
    c.[fullname] AS FullName,
    c.[email]    AS Email,
    c.[phone]    AS Phone
FROM [dbo].[customers] c
ORDER BY c.[fullname] ASC, c.[id] ASC";
    }

    // === Addresses SQL ===
    private string BuildAddressesSql()
    {
        return @"
SELECT 
    a.[id]          AS AddressId,
    a.[customer_id] AS CustomerId,
    c.[fullname]    AS FullName,
    c.[email]       AS Email,
    a.[address]     AS Address,
    a.[postal_code] AS PostalCode,
    a.[city]        AS City
FROM [dbo].[customer_address] a
JOIN [dbo].[customers] c ON c.[id] = a.[customer_id]
ORDER BY c.[fullname] ASC, a.[id] ASC";
    }



    // ===== Utilities =====

    // More forgiving date parse
    // SQL DATETIME valid range
    private static readonly DateTime SqlMinDate = new DateTime(1753, 1, 1, 0, 0, 0);
    private static readonly DateTime SqlMaxDate = new DateTime(9999, 12, 31, 23, 59, 59);

    // Parse your yyyy-MM-dd and a few common formats (keep yours if you already have one)
    private static DateTime? ParseDate(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;

        DateTime d;
        string[] fmts = { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy" };
        if (DateTime.TryParseExact(input.Trim(), fmts, CultureInfo.InvariantCulture,
                                   DateTimeStyles.None, out d))
            return d;

        if (DateTime.TryParse(input.Trim(), CultureInfo.CurrentCulture,
                              DateTimeStyles.AssumeLocal, out d))
            return d;

        return null;
    }

    // Clamp to SQL DATETIME range (or return null if you prefer)
    private static DateTime? ClampToSqlDate(DateTime? d)
    {
        if (!d.HasValue) return null;
        if (d.Value < SqlMinDate) return SqlMinDate;
        if (d.Value > SqlMaxDate) return SqlMaxDate;
        return d.Value;
    }

    // Get start-of-day safely for From
    private static DateTime? GetFromDateInclusive(string text)
    {
        var d = ParseDate(text);
        if (!d.HasValue) return null;
        d = new DateTime(d.Value.Year, d.Value.Month, d.Value.Day, 0, 0, 0);
        return ClampToSqlDate(d);
    }

    // Get next-day (exclusive) safely for To
    private static DateTime? GetToDateExclusive(string text)
    {
        var d = ParseDate(text);
        if (!d.HasValue) return null;
        var day = new DateTime(d.Value.Year, d.Value.Month, d.Value.Day, 0, 0, 0);

        // exclusive upper bound = next day, but don’t exceed SqlMaxDate
        if (day >= SqlMaxDate.AddDays(-1)) return SqlMaxDate;
        return day.AddDays(1);
    }


    // Rebind whichever view is active (dates/status mainly affect Orders)
    protected void FilterChanged(object sender, EventArgs e)
    {
        // Optional: validate range
        DateTime? from = ParseDate(txtFromDate.Text);
        DateTime? to = ParseDate(txtToDate.Text);
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            // swap so the query still works
            DateTime tmp = from.Value; from = to; to = tmp;
            txtFromDate.Text = from.Value.ToString("yyyy-MM-dd");
            txtToDate.Text = to.Value.ToString("yyyy-MM-dd");
        }

        switch (mvReports.ActiveViewIndex)
        {
            case 0: // Orders
                btnPreviewOrders_Click(null, EventArgs.Empty);
                break;
            case 1: // Products (only applies if your products have date columns)
                btnPreviewProducts_Click(null, EventArgs.Empty);
                break;
            case 2: // Customers (no date filter)
                btnPreviewCustomers_Click(null, EventArgs.Empty);
                break;
            case 3: // Addresses (no date filter)
                btnPreviewAddresses_Click(null, EventArgs.Empty);
                break;
        }
    }

    // Clear filters
    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtFromDate.Text = "";
        txtToDate.Text = "";
        ddlOrderStatus.ClearSelection();
        ddlOrderStatus.Items[0].Selected = true; // (All)
        FilterChanged(null, EventArgs.Empty);
    }


    private void WriteCsvToResponse(DataTable table, string downloadFileName)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "text/csv";
        Response.AddHeader("Content-Disposition",
            string.Format("attachment;filename={0}", downloadFileName));
        Response.ContentEncoding = Encoding.UTF8;

        StringBuilder sb = new StringBuilder();

        // Header
        for (int i = 0; i < table.Columns.Count; i++)
        {
            if (i > 0) sb.Append(",");
            sb.Append(EscapeCsv(table.Columns[i].ColumnName));
        }
        sb.AppendLine();

        // Rows
        foreach (DataRow row in table.Rows)
        {
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i > 0) sb.Append(",");
                object val = row[i];
                sb.Append(EscapeCsv(val == null ? "" : Convert.ToString(val)));
            }
            sb.AppendLine();
        }

        Response.Write(sb.ToString());
        Response.Flush();
        Response.End();
    }

    private static string EscapeCsv(string input)
    {
        if (input == null) return "";
        bool mustQuote = (input.IndexOf(',') >= 0) ||
                         (input.IndexOf('"') >= 0) ||
                         (input.IndexOf('\r') >= 0) ||
                         (input.IndexOf('\n') >= 0);
        if (mustQuote)
        {
            input = input.Replace("\"", "\"\"");
            return "\"" + input + "\"";
        }
        return input;
    }

    private void ShowError(Exception ex)
    {
        lblError.Visible = true;
        lblError.Text = "Sorry, we couldn't generate the report. " +
                        HttpUtility.HtmlEncode(ex.Message);
    }
}
