using System;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

public partial class Admin_Products : System.Web.UI.Page
{
    private static readonly string[] AllowedExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const int MaxBytes = 2 * 1024 * 1024; // 2MB
    private const string ImagesDirRel = "~/Images/products";

    protected void Page_Load(object sender, EventArgs e)
    {
        AuthHelper.RequireRole("Admin");
        if (!IsPostBack) Bind();
    }

    void Bind()
    {
        gvProducts.DataSource = DataAccess.Query("SELECT id, name, price, quantity, is_show FROM products ORDER BY id DESC");
        gvProducts.DataBind();
    }

    protected void gvProducts_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gvProducts.EditIndex = e.NewEditIndex; Bind();
    }

    protected void gvProducts_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvProducts.EditIndex = -1; Bind();
    }

    protected void gvProducts_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridViewRow row = gvProducts.Rows[e.RowIndex];
        FileUpload fu = row.FindControl("fuEditImage") as FileUpload;

        // Validate & save file (optional)
        if (fu != null && fu.HasFile)
        {
            string err;
            int id = Convert.ToInt32(e.Keys["id"]);
            if (!ValidateUploadBasics(fu, out err)) { lblAdmin.Text = err; e.Cancel = true; return; }
            if (!SaveImageToDisk(id, fu, out err)) { lblAdmin.Text = err; e.Cancel = true; return; }
        }

        using (var con = new SqlConnection(DataAccess.ConnectionString))
        using (var cmd = new SqlCommand(
            "UPDATE products SET name=@n, price=@pr, quantity=@q, is_show=@s WHERE id=@id", con))
        {
            cmd.Parameters.AddWithValue("@n", e.NewValues["name"]);
            cmd.Parameters.AddWithValue("@pr", Convert.ToDecimal(e.NewValues["price"]));
            cmd.Parameters.AddWithValue("@q", Convert.ToInt32(e.NewValues["quantity"]));
            cmd.Parameters.AddWithValue("@s", Convert.ToBoolean(e.NewValues["is_show"]));
            cmd.Parameters.AddWithValue("@id", e.Keys["id"]);
            con.Open(); cmd.ExecuteNonQuery();
        }

        gvProducts.EditIndex = -1; Bind();
        lblAdmin.Text = "Product updated.";
    }

    protected void gvProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = Convert.ToInt32(e.Keys["id"]);

        try
        {
            // try hard delete first (only works if no order_product rows)
            int rows = DataAccess.Execute(
                "DELETE FROM dbo.products WHERE id=@id",
                new object[,] { { "@id", id } });

            // if you save images to disk and want to clean them on hard delete:
            // if (rows > 0) RemoveExistingImages(id);

            lblAdmin.Text = "Product deleted.";
        }
        catch (SqlException ex)
        {
            // 547 = foreign key violation (referenced in order_product)
            if (ex.Number == 547)
            {
                // soft delete / archive instead
                DataAccess.Execute(
                    "UPDATE dbo.products SET deleted_at = GETDATE(), is_show = 0 WHERE id=@id",
                    new object[,] { { "@id", id } });

                lblAdmin.Text = "Product is used in orders, so it was archived (hidden) instead of deleted.";
            }
            else
            {
                lblAdmin.Text = "Delete failed: " + ex.Message;
            }
        }

        Bind();
    }


    protected void btnAdd_Click(object sender, EventArgs e)
    {
        decimal price; int qty;
        if (!decimal.TryParse(txtPrice.Text, out price) || !int.TryParse(txtQty.Text, out qty))
        { lblAdmin.Text = "Invalid price or quantity."; return; }

        // Insert first, get new id
        int newId;
        using (var con = new SqlConnection(DataAccess.ConnectionString))
        using (var cmd = new SqlCommand(
            "INSERT INTO products (name, price, quantity, is_show) VALUES (@n,@p,@q,1); SELECT CAST(SCOPE_IDENTITY() AS INT);", con))
        {
            cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@p", price);
            cmd.Parameters.AddWithValue("@q", qty);
            con.Open();
            newId = (int)cmd.ExecuteScalar();
        }

        // Optional image
        if (fuAddImage.HasFile)
        {
            string err;
            if (!ValidateUploadBasics(fuAddImage, out err))
            { lblAdmin.Text = "Added without image: " + err; }
            else
            {
                if (!SaveImageToDisk(newId, fuAddImage, out err))
                    lblAdmin.Text = "Added, but image save failed: " + err;
            }
        }

        txtName.Text = txtPrice.Text = txtQty.Text = string.Empty;
        Bind();
        if (string.IsNullOrEmpty(lblAdmin.Text)) lblAdmin.Text = "Product added.";
    }

    // ------------ helpers ------------
    private static bool ValidateUploadBasics(FileUpload fu, out string error)
    {
        error = null;
        string ext = Path.GetExtension(fu.FileName ?? "").ToLowerInvariant();
        bool okExt = false; for (int i = 0; i < AllowedExts.Length; i++) if (ext == AllowedExts[i]) { okExt = true; break; }
        if (!okExt) { error = "Only JPG, PNG, GIF, WEBP allowed."; return false; }
        if (fu.PostedFile.ContentLength > MaxBytes) { error = "Image too large (max 2MB)."; return false; }
        return true;
    }

    private bool SaveImageToDisk(int productId, FileUpload fu, out string error)
    {
        error = null;

        string ext = Path.GetExtension(fu.FileName ?? "").ToLowerInvariant();
        string dir = Server.MapPath(ImagesDirRel);

        try
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            // remove old files with any allowed ext
            RemoveExistingImages(productId);

            // save as {id}{ext}
            string dest = Path.Combine(dir, productId + ext);
            fu.SaveAs(dest);
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    private void RemoveExistingImages(int productId)
    {
        string dir = Server.MapPath(ImagesDirRel);
        if (!Directory.Exists(dir)) return;

        for (int i = 0; i < AllowedExts.Length; i++)
        {
            string path = Path.Combine(dir, productId + AllowedExts[i]);
            if (File.Exists(path))
            {
                try { File.Delete(path); } catch { /* ignore */ }
            }
        }
    }
}