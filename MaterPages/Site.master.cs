using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class MaterPages_MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // --- auth state ---
        bool isAuth = (Context != null &&
                       Context.User != null &&
                       Context.User.Identity != null &&
                       Context.User.Identity.IsAuthenticated);

        if (phAnonymous != null) phAnonymous.Visible = !isAuth;
        if (phLoggedIn != null) phLoggedIn.Visible = isAuth;

        // --- cart badge ---
        int cartCount = 0;
        object cc = Session["CartCount"];
        if (cc != null) int.TryParse(cc.ToString(), out cartCount);
        if (litCartCount != null)
            litCartCount.Text = (cartCount > 0) ? cartCount.ToString() : string.Empty;

        // --- admin detection (cache per user) ---
        bool isAdmin = false;
        if (isAuth)
        {
            string userKey = (Context.User.Identity.Name ?? "").ToLowerInvariant();

            string cachedFor = Session["IsAdmin_for"] as string;
            object isAdminObj = Session["IsAdmin"];

            if (cachedFor == userKey && isAdminObj is bool)
            {
                isAdmin = (bool)isAdminObj; // cast after type check
            }
            else
            {
                // Compute from roles / DB
                isAdmin = (Context.User.IsInRole("Admin") || DataAccess.IsCurrentUserAdmin());

                Session["IsAdmin"] = isAdmin;
                Session["IsAdmin_for"] = userKey;
            }
        }
        else
        {
            // not authenticated → clear any stale cache
            Session.Remove("IsAdmin");
            Session.Remove("IsAdmin_for");
        }

        // --- toggle links ---
        if (lnkAdmin != null)
        {
            lnkAdmin.Visible = isAuth && isAdmin;
            lnkAdmin.NavigateUrl = "~/Admin/Products.aspx";
        }

        if (lnkOrderLogs != null)
        {
            lnkOrderLogs.Visible = isAuth && isAdmin;
            lnkOrderLogs.NavigateUrl = "~/Admin/OrderLogs.aspx";
        }

        if (lnkReports != null)
        {
            lnkReports.Visible = isAuth && isAdmin;          // FIXED
            lnkReports.NavigateUrl = "~/Admin/Reports.aspx"; // FIXED
        }

        if (lnkProfile != null)
        {
            lnkProfile.Visible = isAuth && !isAdmin;
        }

        if (lnkFeedbackList != null)
        {
            lnkFeedbackList.Visible = isAuth && isAdmin;
            lnkFeedbackList.NavigateUrl = "/Admin/FeedbackList.aspx";
        }

        if (lnkMyOrders != null)
        {
            lnkMyOrders.Visible = isAuth && !isAdmin;
            lnkMyOrders.NavigateUrl = "~/Member/Order_status.aspx";
        }


        if (lnkAdminLogin != null)
            lnkAdminLogin.Visible = !isAuth;                  // guests only
    }

    protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
    {
        Session.Remove("IsAdmin");
        Session.Remove("IsAdmin_for");
        Session.Remove("CartCount");
        Session.Abandon();
        // FormsAuthentication.SignOut(); // if applicable
    }


}
