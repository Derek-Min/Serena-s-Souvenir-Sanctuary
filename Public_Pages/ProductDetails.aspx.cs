using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using SerenaSanctuary.Models;               // CartItem (UnitPrice + Price bridge)
using ShopCartItem = SerenaSanctuary.Models.CartItem;

public partial class Public_Pages_ProductDetails : Page
{
    // Parse ?id=... from the query string
    private int ProductId
    {
        get
        {
            int id;
            return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataAccess.EnsureReady();

            int id = ProductId;
            if (id > 0)
            {
                BindProduct(id);
            }
            else
            {
                Response.Redirect(ResolveUrl("~/Public_Pages/Default.aspx"));
            }
        }
    }

    private void BindProduct(int id)
    {
        var p = GetProductById(id);
        if (p == null)
        {
            Response.Redirect(ResolveUrl("~/Public_Pages/Default.aspx"));
            return;
        }

        // supply the exact names used by your .aspx: name, price, quantity, ImageFileName
        var model = new[]
        {
            new {
                ProductId     = p.ProductId,
                name          = p.ProductName,
                price         = p.Price,
                quantity      = p.StockQuantity,
                ImageFileName = p.ImageFileName
            }
        };

        productView.DataSource = model;
        productView.DataBind();

        // Ensure image is set even if markup didn't bind ImageUrl
        var img = (Image)productView.FindControl("imgProduct");
        if (img != null)
        {
            string rel = "~/images/placeholder.png";
            if (!string.IsNullOrEmpty(p.ImageFileName))
            {
                rel = "~/images/products/" + p.ImageFileName;
                try
                {
                    string phys = Server.MapPath(rel);
                    if (!File.Exists(phys))
                        rel = "~/images/placeholder.png";
                }
                catch
                {
                    rel = "~/images/placeholder.png";
                }
            }
            img.ImageUrl = ResolveUrl(rel);
        }
    }

    protected void btnAddToCart_Click(object sender, EventArgs e)
    {
        var p = GetProductById(ProductId);
        var qtyBox = (TextBox)productView.FindControl("txtQty");
        var lbl = (Label)productView.FindControl("lblStatus");

        if (p == null || qtyBox == null || lbl == null)
            return;

        int qty = 1;
        int.TryParse(qtyBox.Text, out qty);
        if (qty < 1) qty = 1;

        // Use the same Session cart used elsewhere
        var cart = Session["Cart"] as List<ShopCartItem>;
        if (cart == null) cart = new List<ShopCartItem>();

        var existing = cart.Find(x => x.ProductId == p.ProductId);
        if (existing != null)
        {
            existing.Quantity += qty;
        }
        else
        {
            cart.Add(new ShopCartItem
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                UnitPrice = p.Price,   // use UnitPrice explicitly
                Quantity = qty
            });
        }

        Session["Cart"] = cart;

        // update badge count for header if you use it
        int count = 0; foreach (var i in cart) count += i.Quantity;
        Session["CartCount"] = count;

        lbl.CssClass = "text-success ms-3";
        lbl.Text = "Added to cart.";
    }

    // ===================== DB ALIGNED WITH products TABLE =====================
    // Schema: id, category_id, name, quantity, price, is_show, deleted_at
    private Product GetProductById(int id)
    {
        var dt = DataAccess.Query(@"
            SELECT TOP 1 id, name, price, quantity, is_show
            FROM dbo.products
            WHERE id = @id
              AND deleted_at IS NULL
              AND is_show = 1",
            new object[,] { { "@id", id } });

        if (dt.Rows.Count == 0) return null;

        var r = dt.Rows[0];
        int qty = r["quantity"] == DBNull.Value ? 0 : Convert.ToInt32(r["quantity"]);
        bool visible = r["is_show"] != DBNull.Value && Convert.ToBoolean(r["is_show"]);

        int pid = Convert.ToInt32(r["id"]);
        string pname = Convert.ToString(r["name"]);

        var p = new Product
        {
            ProductId = pid,
            ProductName = pname,
            Price = Convert.ToDecimal(r["price"]),
            StockQuantity = qty,
            // compute file name by scanning /images/products
            ImageFileName = FindProductImageFile(pid, pname)
        };

        return p;
    }

    // ===================== IMAGE DISCOVERY HELPERS =====================
    private static string NormalizeName(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        s = s.Trim().ToLowerInvariant();
        return Regex.Replace(s, "[^a-z0-9]", ""); // remove spaces/dashes/symbols
    }

    private static bool HasAllowedExt(string path)
    {
        string[] exts = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        foreach (var ext in exts)
            if (path.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    private string FindProductImageFile(int id, string name)
    {
        string dirRel = "~/images/products/";
        string dir;
        try { dir = Server.MapPath(dirRel); }
        catch { return null; }

        if (!Directory.Exists(dir)) return null;

        string[] exts = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

        // 1) by numeric id first
        foreach (var ext in exts)
        {
            string fn = id + ext;
            if (File.Exists(Path.Combine(dir, fn))) return fn;
        }

        string nId = NormalizeName(id.ToString());
        string nName = NormalizeName(name);

        string[] files = Directory.GetFiles(dir);

        // 2) exact normalized match
        foreach (var p in files)
        {
            string baseName = Path.GetFileNameWithoutExtension(p);
            string norm = NormalizeName(baseName);
            if ((norm == nId || norm == nName) && HasAllowedExt(p))
                return Path.GetFileName(p);
        }

        // 3) startswith / contains normalized name
        foreach (var p in files)
        {
            string baseName = Path.GetFileNameWithoutExtension(p);
            string norm = NormalizeName(baseName);
            if ((norm.StartsWith(nName) || norm.IndexOf(nName, StringComparison.Ordinal) >= 0) && HasAllowedExt(p))
                return Path.GetFileName(p);
        }

        return null; // not found -> placeholder
    }

    // ===================== LOCAL VIEW MODEL =====================
    private class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ImageFileName { get; set; }
    }
}
