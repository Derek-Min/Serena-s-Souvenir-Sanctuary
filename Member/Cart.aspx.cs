using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using ModelCartItem = SerenaSanctuary.Models.CartItem;
// your CartItem (UnitPrice + Price bridge)

public partial class Member_Cart : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    private List<ModelCartItem> GetCart()
    {
        var typed = Session["Cart"] as List<ModelCartItem>;
        if (typed != null) return typed;

        var raw = Session["Cart"];
        var result = new List<ModelCartItem>();

        var seq = raw as IEnumerable;
        if (seq != null)
        {
            foreach (var row in seq)
            {
                if (row == null) continue;
                var t = row.GetType();
                var flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase;

                Func<string, object> getProp = name =>
                {
                    var p = t.GetProperty(name, flags);
                    return p == null ? null : p.GetValue(row, null);
                };

                int productId = 0;
                var idObj = getProp("ProductId") ?? getProp("Id");
                if (idObj != null) int.TryParse(idObj.ToString(), out productId);

                string productName = Convert.ToString(getProp("ProductName") ?? getProp("Name") ?? getProp("Title") ?? "");

                decimal price = 0m;
                var priceObj = getProp("Price") ?? getProp("UnitPrice") ?? getProp("total_amount") ?? getProp("TotalAmount");
                if (priceObj != null) decimal.TryParse(priceObj.ToString(), out price);

                int qty = 1;
                var qtyObj = getProp("Quantity") ?? getProp("Qty");
                if (qtyObj != null) int.TryParse(qtyObj.ToString(), out qty);

                result.Add(new ModelCartItem
                {
                    ProductId = productId,
                    ProductName = productName,
                    Price = price,      // now resolves to SerenaSanctuary.Models.CartItem.Price
                    Quantity = qty
                });
            }

            Session["Cart"] = result;
            return result;
        }

        Session["Cart"] = result;
        return result;
    }

    private void Bind()
    {
        var items = GetCart();

        gvCart.DataSource = items;
        gvCart.DataBind();

        // Grand total (your model exposes total_amount = UnitPrice * Quantity)
        decimal total = 0m;
        foreach (var i in items) total += i.total_amount;  // or: i.Price * i.Quantity

        lblTotal.Text = "Grand Total: RM " + total.ToString("F2");
        lnkCheckout.Visible = items.Count > 0;

        int count = 0; foreach (var i in items) count += i.Quantity;
        Session["CartCount"] = count;

        if (items.Count == 0)
        {
            lblTotal.Text = "Your cart is empty.";
            lnkCheckout.Visible = false;
        }
    }

    protected void gvCart_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
    {
        gvCart.EditIndex = e.NewEditIndex; Bind();
    }

    protected void gvCart_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
    {
        gvCart.EditIndex = -1; Bind();
    }

    protected void gvCart_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
    {
        int productId = (int)e.Keys[0];

        int newQty = 0;
        var raw = e.NewValues["Quantity"];
        if (raw != null) int.TryParse(raw.ToString(), out newQty);

        var items = GetCart();
        var item = items.Find(x => x.ProductId == productId);
        if (item != null)
        {
            if (newQty <= 0) items.Remove(item);
            else item.Quantity = newQty;
        }

        Session["Cart"] = items;
        gvCart.EditIndex = -1; Bind();
    }

    protected void gvCart_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
    {
        int productId = (int)e.Keys[0];
        var items = GetCart();
        items.RemoveAll(x => x.ProductId == productId);
        Session["Cart"] = items; Bind();
    }
}
