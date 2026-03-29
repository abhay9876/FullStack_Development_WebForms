using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ECommerce
{
    public partial class AdminLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btn_Login(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand("select count(*) from Admin where Email = @e and Password = @p", con);
            cmd.Parameters.AddWithValue("@e", txtEmail.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Text);

            con.Open();
            int count = (int)cmd.ExecuteScalar();
            con.Close();

            if (count == 1)
            {
                Session["user"] = txtEmail.Text;
                Response.Redirect("AdminDashboard.aspx");
            }
            else
            {
                lbl.Text = "Invalid User !!";
            }
        }
    }
}