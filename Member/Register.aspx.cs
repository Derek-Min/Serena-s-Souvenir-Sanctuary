using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Member_Register : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        string hashed = SecurityHelper.HashPassword(txtPassword.Text);
        string sql = "INSERT INTO customers (fullname, email, password, phone) VALUES (@fullname, @email, @password, @phone)";
        try
        {
            using (SqlConnection con = new SqlConnection(DataAccess.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@fullname", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@password", hashed);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
            lblMessage.CssClass = "text-success";
            lblMessage.Text = "Registration successful. You may now login.";
            txtFullName.Text = txtEmail.Text = txtPhone.Text = "";
        }
        catch (Exception ex)
        {
            lblMessage.CssClass = "text-danger";
            lblMessage.Text = "Error: " + ex.Message;
        }
    }
}