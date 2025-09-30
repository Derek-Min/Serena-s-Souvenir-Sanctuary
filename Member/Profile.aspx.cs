using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Member_Profile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    void Bind()
    {
        var dt = DataAccess.Query("SELECT fullname, email, phone FROM customers WHERE id=@id",
            new object[,] { { "@id", DataAccess.CurrentCustomerIdOrZero() } });
        dvProfile.DataSource = dt;
        dvProfile.DataBind();
    }

    protected void dvProfile_ItemUpdating(object sender, System.Web.UI.WebControls.DetailsViewUpdateEventArgs e)
    {
        using (var con = new System.Data.SqlClient.SqlConnection(DataAccess.ConnectionString))
        using (var cmd = new System.Data.SqlClient.SqlCommand("UPDATE customers SET fullname=@n, phone=@p WHERE id=@id", con))
        {
            cmd.Parameters.AddWithValue("@n", e.NewValues["fullname"]);
            cmd.Parameters.AddWithValue("@p", e.NewValues["phone"]);
            cmd.Parameters.AddWithValue("@id", DataAccess.CurrentCustomerIdOrZero());
            con.Open();
            cmd.ExecuteNonQuery();
        }
        dvProfile.ChangeMode(System.Web.UI.WebControls.DetailsViewMode.Edit);
        Bind();
        lblProfile.Text = "Profile updated.";
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        dvProfile.ItemUpdating += dvProfile_ItemUpdating;
    }
}