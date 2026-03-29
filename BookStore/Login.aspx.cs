using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;

namespace Bookstore
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_Login(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand("select count(*) from Users where Email = @e and Password = @p", con);
            cmd.Parameters.AddWithValue("@e", txtEmail.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Text);

            con.Open();
            int count = (int)cmd.ExecuteScalar();
            con.Close();

            if (count == 1)
            {
                Session["user"] = txtEmail.Text;
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lbl.Text = "Invalid User !!";
            }
        }
    }
}
