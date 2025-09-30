using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using SerenaSanctuary.Models;

public partial class Member_Checkout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
    }

    // Normalize Session["Cart"] to List<CartItem>, even if it was stored with an older/different shape
    private List<CartItem> GetCart()
    {
        var typed = Session["Cart"] as List<CartItem>;
        if (typed != null) return typed;

        var raw = Session["Cart"] as IEnumerable;
        var result = new List<CartItem>();

        if (raw != null)
        {
            foreach (var row in raw)
            {
                if (row == null) continue;
                var t = row.GetType();
                var flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase;

                Func<string, object> get = name =>
                {
                    var p = t.GetProperty(name, flags);
                    return p == null ? null : p.GetValue(row, null);
                };

                int productId = 0;
                var idObj = get("ProductId") ?? get("Id");
                if (idObj != null) int.TryParse(idObj.ToString(), out productId);

                string productName = Convert.ToString(get("ProductName") ?? get("Name") ?? get("Title") ?? "");

                decimal price = 0m;
                var priceObj = get("Price") ?? get("UnitPrice") ?? get("total_amount") ?? get("TotalAmount");
                if (priceObj != null) decimal.TryParse(priceObj.ToString(), out price);

                int qty = 1;
                var qtyObj = get("Quantity") ?? get("Qty");
                if (qtyObj != null) int.TryParse(qtyObj.ToString(), out qty);

                result.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = productName,
                   UnitPrice = price,      // bridged to UnitPrice by your model
                    Quantity = qty
                });
            }

            Session["Cart"] = result;
            return result;
        }

        // nothing there -> create empty
        Session["Cart"] = result;
        return result;
    }

    protected void btnPlaceOrder_Click(object sender, EventArgs e)
    {
        var items = GetCart();
        lblOrderStatus.Visible = true;

        if (!Page.IsValid || items == null || items.Count == 0)
        {
            lblOrderStatus.CssClass = "text-danger";
            lblOrderStatus.Text = "Add items and complete your details to continue.";
            return;
        }

        int customerId = DataAccess.CurrentCustomerIdOrZero();
        if (customerId == 0) { Response.Redirect(ResolveUrl("~/Member/Login.aspx")); return; }

        string paymentType = string.IsNullOrEmpty(rbPaymentType.SelectedValue) ? "COD" : rbPaymentType.SelectedValue;

        using (var con = new SqlConnection(DataAccess.ConnectionString))
        {
            con.Open();
            var tx = con.BeginTransaction();
            bool committed = false;

            try
            {
                // 1) Address
                int addressId;
                using (var cmdAddr = new SqlCommand(
                    "INSERT INTO customer_address (customer_id, address, postal_code, city) " +
                    "OUTPUT INSERTED.id VALUES (@cid,@addr,@pc,@city)", con, tx))
                {
                    cmdAddr.Parameters.AddWithValue("@cid", customerId);
                    cmdAddr.Parameters.AddWithValue("@addr", txtAddress.Text.Trim());
                    cmdAddr.Parameters.AddWithValue("@pc", txtPostal.Text.Trim());
                    cmdAddr.Parameters.AddWithValue("@city", txtCity.Text.Trim());
                    addressId = (int)cmdAddr.ExecuteScalar();
                }

                // 2) Payment
                int paymentId;
                using (var cmdPay = new SqlCommand(
                    "INSERT INTO payment_account (customer_id, type, name, account_name, account_number) " +
                    "OUTPUT INSERTED.id VALUES (@cid,@t,@n,@an,@no)", con, tx))
                {
                    cmdPay.Parameters.AddWithValue("@cid", customerId);
                    cmdPay.Parameters.AddWithValue("@t", paymentType);
                    cmdPay.Parameters.AddWithValue("@n", "N/A");
                    cmdPay.Parameters.AddWithValue("@an", "N/A");
                    cmdPay.Parameters.AddWithValue("@no", "N/A");
                    paymentId = (int)cmdPay.ExecuteScalar();
                }

                // 3) Totals (from cart; may be 0 if no prices in cart)
                int totalQty = 0; decimal total = 0m;
                for (int i = 0; i < items.Count; i++)
                {
                    int q = items[i].Quantity > 0 ? items[i].Quantity : 1;
                    totalQty += q;
                    total += (items[i].UnitPrice * q);
                }

                // 4) Order header
                int orderId;
                using (var cmdOrder = new SqlCommand(
                    "INSERT INTO [order] (customer_id, payment_id, address_id, payment_type, status, total_amount, quantity, order_date) " +
                    "OUTPUT INSERTED.id VALUES (@cid,@pid,@aid,@ptype,@status,@total,@qty,GETDATE())", con, tx))
                {
                    cmdOrder.Parameters.AddWithValue("@cid", customerId);
                    cmdOrder.Parameters.AddWithValue("@pid", paymentId);
                    cmdOrder.Parameters.AddWithValue("@aid", addressId);
                    cmdOrder.Parameters.AddWithValue("@ptype", paymentType);
                    cmdOrder.Parameters.AddWithValue("@status", "Pending");
                    cmdOrder.Parameters.AddWithValue("@total", total);
                    cmdOrder.Parameters.AddWithValue("@qty", totalQty);
                    orderId = (int)cmdOrder.ExecuteScalar();
                }

                // 5) Items (FIX: use items[i].ProductId)
                for (int i = 0; i < items.Count; i++)
                {
                    using (var cmdItem = new SqlCommand(
                        "INSERT INTO order_product (order_id, product_id) VALUES (@o,@p)", con, tx))
                    {
                        cmdItem.Parameters.AddWithValue("@o", orderId);
                        cmdItem.Parameters.AddWithValue("@p", items[i].ProductId);
                        cmdItem.ExecuteNonQuery();
                    }
                }

                // 6) Reliable header total: recompute from products.price
                decimal dbTotal = 0m;
                for (int i = 0; i < items.Count; i++)
                {
                    decimal price = 0m;
                    using (var cmdP = new SqlCommand("SELECT price FROM dbo.products WHERE id=@id", con, tx))
                    {
                        cmdP.Parameters.AddWithValue("@id", items[i].ProductId);
                        object v = cmdP.ExecuteScalar();
                        if (v != null && v != DBNull.Value) price = Convert.ToDecimal(v);
                    }
                    int q = items[i].Quantity > 0 ? items[i].Quantity : 1;
                    dbTotal += (price * q);
                }
                using (var cmdFix = new SqlCommand(
                    "UPDATE dbo.[order] SET total_amount=@t WHERE id=@id", con, tx))
                {
                    cmdFix.Parameters.AddWithValue("@t", dbTotal);
                    cmdFix.Parameters.AddWithValue("@id", orderId);
                    cmdFix.ExecuteNonQuery();
                }

                tx.Commit();
                committed = true;

                

                Session.Remove("Cart");
                Session["CartCount"] = 0;
                lblOrderStatus.CssClass = "text-success";
                lblOrderStatus.Text = "Order placed successfully!";

                // suppose you end up with the new order id in: int newOrderId;


          


                Response.Redirect("~/Member/Order_status.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            catch (Exception ex)
            {
                if (!committed) { try { tx.Rollback(); } catch { } }
                System.Diagnostics.Trace.TraceError(ex.ToString());
                lblOrderStatus.CssClass = "text-danger";
                lblOrderStatus.Text = "Error placing order: " + ex.Message;
            }
        }
    }



}
