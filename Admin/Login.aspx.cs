using System;
using System.Configuration;
using System.Web;

public partial class Admin_Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bool isAdmin = false;

            object val = Session["IsAdmin"];
            if (val is bool)
            {
                isAdmin = (bool)val;
            }
            else if (val != null)
            {
                bool tmp;
                if (bool.TryParse(val.ToString(), out tmp)) isAdmin = tmp;
            }

            if (isAdmin)
            {
                Response.Redirect(ResolveUrl("~/Admin/Products.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        var email = (txtEmail.Text ?? "").Trim();
        var pass = txtPassword.Text ?? "";

        if (email.Length == 0 || pass.Length == 0)
        {
            ShowMsg("Email and password are required.", false);
            return;
        }

        // 1) Only allow the fixed admin email (from Web.config)
        var fixedEmail = ConfigurationManager.AppSettings["FixedAdminEmail"];
        if (!string.IsNullOrEmpty(fixedEmail) &&
            !email.Equals(fixedEmail, StringComparison.OrdinalIgnoreCase))
        {
            ShowMsg("This account is not authorized for admin.", false);
            return;
        }

        // 2) Validate credentials against the admins table
        if (!DataAccess.AdminValidateLogin(email, pass))
        {
            ShowMsg("Invalid admin credentials.", false);
            return;
        }

        // 3) Sign in and mark the session as admin
        int adminId = DataAccess.GetAdminIdByEmail(email);
        AuthHelper.SignIn(email, "Admin", adminId);
        Session["IsAdmin"] = true;

        // 4) Respect returnUrl if it targets /Admin/*
        var returnUrl = Request.QueryString["returnUrl"];
        if (!string.IsNullOrEmpty(returnUrl) &&
            returnUrl.StartsWith("~/Admin/", StringComparison.OrdinalIgnoreCase))
        {
            Response.Redirect(returnUrl, false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        // 5) Default landing page for admins
        Response.Redirect(ResolveUrl("~/Admin/Products.aspx"), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    // Optional: if you kept a LoginStatus on this page and wired OnLoggedOut
    protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
    {
        Session["IsAdmin"] = false;
        Session["CartCount"] = 0;

        var c = new HttpCookie("SSS_AUTH", "") { Expires = DateTime.UtcNow.AddDays(-1), Path = "/" };
        Response.Cookies.Add(c);

        System.Web.Security.FormsAuthentication.SignOut();
    }

    private void ShowMsg(string text, bool success)
    {
        lblMsg.CssClass = success ? "text-success" : "text-danger";
        lblMsg.Text = text;
    }
}
