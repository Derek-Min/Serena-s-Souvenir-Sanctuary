using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Member_Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string hash = SecurityHelper.HashPassword(txtPassword.Text);
        var dt = DataAccess.Query("SELECT id, fullname, email, 'Member' as role FROM customers WHERE email=@e AND password=@p",
            new object[,] { { "@e", email }, { "@p", hash } });

        if (dt.Rows.Count == 0) // try admin
        {
            dt = DataAccess.Query("SELECT id, fullname, email, role FROM admins WHERE email=@e AND password=@p",
                new object[,] { { "@e", email }, { "@p", hash } });
        }

        if (dt.Rows.Count == 1)
        {
            var row = dt.Rows[0];
            string role = row["role"].ToString();
            AuthHelper.SignIn(email, role, Convert.ToInt32(row["id"]));
            Response.Redirect("/Public_Pages/Default.aspx");
        }
        else
        {
            lblMessage.CssClass = "text-danger";
            lblMessage.Text = "Invalid credentials.";
        }
    }
}