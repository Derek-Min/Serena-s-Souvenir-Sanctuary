using System;
using System.Collections.Generic;
using System.Data;
using System.IO;                         // <-- added
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ShopCartItem = SerenaSanctuary.Models.CartItem;

public partial class Public_Pages_Products : System.Web.UI.Page
{
    // supported extensions (must match what you save in Admin)
    private static readonly string[] _exts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataAccess.EnsureReady();
            LoadProducts();
        }
    }

    private void LoadProducts()
    {
        var products = GetProductsFromDatabase();
        rptProducts.DataSource = products;
        rptProducts.DataBind();
        pnlNoProducts.Visible = (products == null || products.Count == 0);

        pnlMessage.Visible = false;
    }

    // -------- images on each card (direct file path; placeholder if missing) --------
    protected void rptProducts_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

        var img = (Image)e.Item.FindControl("imgProduct");
        if (img == null) return;

        var p = e.Item.DataItem as Product;
        if (p == null) return;

        img.ImageUrl = GetProductImageUrl(p.ProductId);
    }

    // Resolve ~/Images/products/{id}.{ext} if present, else placeholder
    private string GetProductImageUrl(int productId)
    {
        string dirAbs = Server.MapPath("~/Images/products");
        if (Directory.Exists(dirAbs))
        {
            for (int i = 0; i < _exts.Length; i++)
            {
                string fnAbs = Path.Combine(dirAbs, productId + _exts[i]);
                if (File.Exists(fnAbs))
                {
                    // cache-buster so a fresh upload shows immediately
                    return ResolveUrl("~/Images/products/" + productId + _exts[i] + "?t=" + DateTime.UtcNow.Ticks);
                }
            }
        }

        // make sure this file exists in your project
        return ResolveUrl("~/content/img/placeholder.png");
    }

    // -------- add to cart --------
    protected void btnAddToCart_Command(object sender, CommandEventArgs e)
    {
        if (!string.Equals(e.CommandName, "AddToCart", StringComparison.OrdinalIgnoreCase)) return;

        int productId;
        string arg = (e.CommandArgument == null ? string.Empty : e.CommandArgument.ToString());
        if (int.TryParse(arg, out productId) && productId > 0)
            AddProductToCart(productId);
    }

    private void AddProductToCart(int productId)
    {
        try
        {
            var product = GetProductById(productId);
            if (product != null && product.IsInStock)
            {
                AddToCart(product);
                ShowMessage(product.ProductName + " has been added to your cart!", true);
            }
            else
            {
                ShowMessage("Sorry, this product is currently out of stock.", false);
            }
        }
        catch
        {
            ShowMessage("An error occurred while adding the product to cart. Please try again.", false);
        }
    }

    // -------- cart helpers --------
    private List<ShopCartItem> GetCart()
    {
        var cart = Session["Cart"] as List<ShopCartItem>;
        if (cart == null) { cart = new List<ShopCartItem>(); Session["Cart"] = cart; }
        return cart;
    }

    private void AddToCart(Product product)
    {
        var cart = GetCart();
        var existing = cart.FirstOrDefault(i => i.ProductId == product.ProductId);
        if (existing != null) existing.Quantity += 1;
        else cart.Add(new ShopCartItem { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = 1 });

        Session["Cart"] = cart;
        Session["CartCount"] = cart.Sum(x => x.Quantity);
    }

    private void ShowMessage(string message, bool isSuccess)
    {
        litMessage.Text = message;
        pnlMessage.Visible = true;
        pnlMessage.CssClass = isSuccess ? "mb-4 alert alert-success" : "mb-4 alert alert-danger";
    }

    // -------- view model --------
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }   // not in table; null
        public int StockQuantity { get; set; }
        public bool IsInStock { get; set; }
        public string StockStatus { get; set; }
        public string StockBadgeClass { get; set; }
    }

    // -------- DB reads (no ImageData references) --------
    private List<Product> GetProductsFromDatabase()
    {
        var dt = DataAccess.Query(@"
            SELECT
                p.id        AS ProductId,
                p.name      AS ProductName,
                p.price     AS Price,
                p.quantity,
                p.is_show
            FROM dbo.products p
            WHERE p.deleted_at IS NULL
              AND p.is_show = 1
            ORDER BY p.id DESC");

        var list = new List<Product>();
        foreach (DataRow r in dt.Rows)
        {
            int qty = (r["quantity"] == DBNull.Value ? 0 : Convert.ToInt32(r["quantity"]));
            bool visible = (r["is_show"] != DBNull.Value && Convert.ToBoolean(r["is_show"]));

            var p = new Product();
            p.ProductId = Convert.ToInt32(r["ProductId"]);
            p.ProductName = Convert.ToString(r["ProductName"]);
            p.Price = Convert.ToDecimal(r["Price"]);
            p.Description = null;
            p.StockQuantity = qty;
            p.IsInStock = (visible && qty > 0);
            p.StockStatus = (qty <= 0 ? "Out of Stock" : (qty < 5 ? "Low Stock" : "In Stock"));
            p.StockBadgeClass = (qty <= 0 ? "badge-out-of-stock" : (qty < 5 ? "badge-low-stock" : "badge-in-stock"));

            list.Add(p);
        }
        return list;
    }

    private Product GetProductById(int productId)
    {
        var dt = DataAccess.Query(@"
            SELECT
                p.id        AS ProductId,
                p.name      AS ProductName,
                p.price     AS Price,
                p.quantity,
                p.is_show
            FROM dbo.products p
            WHERE p.id = @id
              AND p.deleted_at IS NULL",
            new object[,] { { "@id", productId } });

        if (dt.Rows.Count == 0) return null;

        var r = dt.Rows[0];
        int qty = (r["quantity"] == DBNull.Value ? 0 : Convert.ToInt32(r["quantity"]));
        bool visible = (r["is_show"] != DBNull.Value && Convert.ToBoolean(r["is_show"]));

        var p = new Product();
        p.ProductId = Convert.ToInt32(r["ProductId"]);
        p.ProductName = Convert.ToString(r["ProductName"]);
        p.Price = Convert.ToDecimal(r["Price"]);
        p.Description = null;
        p.StockQuantity = qty;
        p.IsInStock = (visible && qty > 0);
        p.StockStatus = (qty <= 0 ? "Out of Stock" : (qty < 5 ? "Low Stock" : "In Stock"));
        p.StockBadgeClass = (qty <= 0 ? "badge-out-of-stock" : (qty < 5 ? "badge-low-stock" : "badge-in-stock"));

        return p;
    }
}
