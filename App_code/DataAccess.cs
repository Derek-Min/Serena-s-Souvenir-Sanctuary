using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

public static class DataAccess
{
    public static string ConnectionString
    {
        get
        {
            var cs = ConfigurationManager.ConnectionStrings["AppDb"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                throw new ConfigurationErrorsException("Missing connection string 'AppDb' in <connectionStrings>.");
            return cs.ConnectionString;
        }
    }

    // ---------------- Initialization / Diagnostics ----------------

    // Call this once at app start (e.g., Global.asax Application_Start) or before DB ops.
    public static void EnsureReady()
    {
        string server;    // declare first
        string database;  // declare first

        EnsureConnectedWhere(out server, out database);

        // Write to trace so you can see it in VS Output or any logger.
        System.Diagnostics.Trace.WriteLine(
            string.Format("[DB] Connected to server='{0}', database='{1}'", server, database));

        EnsureAdminsTableHasIsActive();   // self-heal schema if drifted
        EnsureDefaultAdminFromConfig();   // ensure fixed admin row exists
    }


    private static void EnsureConnectedWhere(out string server, out string database)
    {
        using (var con = new SqlConnection(ConnectionString))
        {
            con.Open();
            server = con.DataSource;
            database = con.Database;
        }
    }

    private static void EnsureAdminsTableHasIsActive()
    {
        const string checkSql = @"
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='admins' AND COLUMN_NAME='is_active'
)
BEGIN
    ALTER TABLE dbo.admins
    ADD is_active BIT NOT NULL CONSTRAINT DF_admins_is_active DEFAULT(1) WITH VALUES;
END";

        using (var con = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(checkSql, con))
        {
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // ---------------- Admin helpers ----------------

    // Ensure the single admin (from web.config) exists in the SAME DB the site uses.
    public static void EnsureDefaultAdminFromConfig()
    {
        string email = ConfigurationManager.AppSettings["FixedAdminEmail"];
        string hash = ConfigurationManager.AppSettings["FixedAdminPasswordHash"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(hash)) return;

        const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.admins WHERE email=@e)
  UPDATE dbo.admins
     SET [password]=@p, [role]='Admin', is_active=1, fullname=ISNULL(fullname,'Site Admin')
   WHERE email=@e;
ELSE
  INSERT INTO dbo.admins (fullname, email, [password], [role], is_active)
  VALUES ('Site Admin', @e, @p, 'Admin', 1);";

        using (var con = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.Add("@e", SqlDbType.VarChar, 150).Value = email;
            cmd.Parameters.Add("@p", SqlDbType.VarChar, 256).Value = hash;
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public static bool AdminValidateLogin(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || password == null) return false;

        // make sure we're good to go
        EnsureReady();

        using (var con = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(
            "SELECT [password] FROM dbo.admins WHERE email=@e AND is_active=1", con))
        {
            cmd.Parameters.Add("@e", SqlDbType.VarChar, 150).Value = email;
            con.Open();

            object obj;
            try
            {
                obj = cmd.ExecuteScalar();
            }
            catch (SqlException ex)
            {
                // If you still ever hit "Invalid column name 'is_active'", this will tell you.
                System.Diagnostics.Trace.WriteLine("[SQL ERROR] " + ex.Message);
                throw;
            }

            if (obj == null || obj == DBNull.Value) return false;

            string stored = Convert.ToString(obj);
            bool looksHashed = IsHex64(stored);
            string candidate = looksHashed ? SecurityHelper.HashPassword(password) : password;

            return string.Equals(stored, candidate, StringComparison.OrdinalIgnoreCase);
        }
    }

    public static int GetAdminIdByEmail(string email)
    {
        EnsureReady();

        using (var con = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand("SELECT id FROM dbo.admins WHERE email=@e", con))
        {
            cmd.Parameters.Add("@e", SqlDbType.VarChar, 150).Value = email;
            con.Open();
            object obj = cmd.ExecuteScalar();
            return (obj == null || obj == DBNull.Value) ? 0 : Convert.ToInt32(obj);
        }
    }

    private static bool IsHex64(string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length != 64) return false;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            bool ok = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
            if (!ok) return false;
        }
        return true;
    }

    public static bool IsCurrentUserAdmin()
    {
        var http = HttpContext.Current;
        if (http == null || http.User == null || http.User.Identity == null || !http.User.Identity.IsAuthenticated)
            return false;

        // Prefer our cookie if present
        var cookie = http.Request.Cookies["SSS_AUTH"];
        if (cookie != null)
        {
            var role = cookie["role"];
            if (!string.IsNullOrEmpty(role) && role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        // Fallback: check admins table by FormsAuth identity (email)
        string email = http.User.Identity.Name;
        if (string.IsNullOrEmpty(email)) return false;

        using (var con = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.admins WHERE email=@e AND is_active=1", con))
        {
            cmd.Parameters.Add("@e", SqlDbType.VarChar, 150).Value = email;
            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }

    // ---------------- Generic DB helpers ----------------

    public static DataTable Query(string sql, object[,] parameters = null)
    {
        EnsureReady();

        using (var con = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, con))
        using (var da = new SqlDataAdapter(cmd))
        {
            if (parameters != null)
            {
                for (int i = 0; i < parameters.GetLength(0); i++)
                    cmd.Parameters.AddWithValue(parameters[i, 0].ToString(),
                                                parameters[i, 1] ?? DBNull.Value);
            }

            var dt = new DataTable();
            try
            {
                con.Open();
                da.Fill(dt);
                return dt;
            }
            catch (SqlException ex)
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("SQL Error: " + ex.Message);
                sb.AppendLine("SQL:");
                sb.AppendLine(cmd.CommandText);
                sb.AppendLine("Params:");
                foreach (SqlParameter p in cmd.Parameters)
                {
                    var val = (p.Value == null || p.Value == DBNull.Value) ? "NULL" : p.Value.ToString();
                    sb.AppendLine(" " + p.ParameterName + " = " + val);
                }
                throw new Exception(sb.ToString(), ex);
            }

        }
    }


    public static int Execute(string sql, object[,] parameters = null)
    {
        EnsureReady();

        using (var con = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, con))
        {
            if (parameters != null)
            {
                for (int i = 0; i < parameters.GetLength(0); i++)
                    cmd.Parameters.AddWithValue(parameters[i, 0].ToString(), parameters[i, 1] ?? DBNull.Value);
            }
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }

    public static int CurrentCustomerIdOrZero()
    {
        var http = HttpContext.Current;
        if (http == null) return 0;

        // Prefer our cookie
        HttpCookie cookie = http.Request.Cookies["SSS_AUTH"];
        if (cookie != null)
        {
            string idValue = cookie["id"];
            int id; // declare before using in TryParse
            if (!string.IsNullOrEmpty(idValue) && int.TryParse(idValue, out id))
                return id;
        }


        // Fallback: resolve by FormsAuth identity
        if (http.User != null && http.User.Identity != null && http.User.Identity.IsAuthenticated)
        {
            string email = http.User.Identity.Name;
            if (!string.IsNullOrEmpty(email))
            {
                using (var con = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("SELECT id FROM dbo.customers WHERE email=@e", con))
                {
                    cmd.Parameters.Add("@e", SqlDbType.VarChar, 150).Value = email;
                    con.Open();
                    object obj = cmd.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value)
                        return Convert.ToInt32(obj);
                }
            }
        }
        return 0;
    }
}

// ---------------- Security / Cart / Auth (unchanged) ----------------

public static class SecurityHelper
{
    public static string HashPassword(string plain)
    {
        using (var sha = System.Security.Cryptography.SHA256.Create())
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(plain ?? "");
            var hash = sha.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }
}

[Serializable]
public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal Price { get { return UnitPrice; } set { UnitPrice = value; } }
    public int Quantity { get; set; }
    public decimal total_amount { get { return UnitPrice * Quantity; } }
}

public static class CartHelper
{
    private const string CartKey = "Cart";

    private static System.Web.SessionState.HttpSessionState Session
    { get { var ctx = HttpContext.Current; return (ctx != null) ? ctx.Session : null; } }

    public static System.Collections.Generic.List<CartItem> Items
    {
        get
        {
            var list = Session[CartKey] as System.Collections.Generic.List<CartItem>;
            if (list == null) { list = new System.Collections.Generic.List<CartItem>(); Session[CartKey] = list; }
            return list;
        }
    }

    public static void AddToCart(int id, string name, decimal price, int qty)
    {
        if (qty <= 0) qty = 1;
        var existing = Items.Find(i => i.ProductId == id);
        if (existing == null)
            Items.Add(new CartItem { ProductId = id, ProductName = name, UnitPrice = price, Quantity = qty });
        else
            existing.Quantity += qty;
        UpdateBadge();
    }

    public static void UpdateQuantity(int id, int qty)
    { var it = Items.Find(i => i.ProductId == id); if (it != null) it.Quantity = Math.Max(1, qty); UpdateBadge(); }

    public static void Remove(int id) { Items.RemoveAll(i => i.ProductId == id); UpdateBadge(); }
    public static void Clear() { Items.Clear(); UpdateBadge(); }

    public static int CountItems() { int c = 0; foreach (var i in Items) c += i.Quantity; return c; }

    private static void UpdateBadge()
    { var ctx = HttpContext.Current; if (ctx != null) ctx.Session["CartCount"] = CountItems(); }
}

public static class AuthHelper
{
    public static void SignIn(string email, string role, int id)
    {
        var ctx = HttpContext.Current; if (ctx == null) return;

        var c = new HttpCookie("SSS_AUTH");
        c["email"] = email ?? ""; c["role"] = role ?? ""; c["id"] = id.ToString();
        c.HttpOnly = true; c.Path = "/"; c.Expires = DateTime.UtcNow.AddHours(8);
        ctx.Response.Cookies.Add(c);

        System.Web.Security.FormsAuthentication.SetAuthCookie(email ?? "", false);
    }

    public static void RequireRole(string role)
    {
        var ctx = HttpContext.Current; if (ctx == null) return;

        bool authed = (ctx.User != null && ctx.User.Identity != null && ctx.User.Identity.IsAuthenticated);
        if (!authed)
        {
            string login = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
                         ? "~/Admin/Login.aspx" : "~/Member/Login.aspx";
            ctx.Response.Redirect(VirtualPathUtility.ToAbsolute(login), true);
            return;
        }

        string cookieRole = null; var cookie = ctx.Request.Cookies["SSS_AUTH"];
        if (cookie != null) cookieRole = cookie["role"];

        if (!string.Equals(cookieRole, role, StringComparison.OrdinalIgnoreCase))
            ctx.Response.Redirect(VirtualPathUtility.ToAbsolute("~/Public_Pages/Default.aspx"), true);
    }
}
