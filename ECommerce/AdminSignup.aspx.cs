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
    public partial class AdminSignup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_SignUp(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

            SqlConnection con = new SqlConnection(cs);

            SqlCommand checkCmd = new SqlCommand("select COUNT(*) from Admin", con);
            con.Open();
            int count = (int)checkCmd.ExecuteScalar();
            con.Close();
            if(count >= 1)
            {
                lbl.Text = "Admin Already Exists !!";

               
                return;
            }
          
            SqlCommand cmd = new SqlCommand("insert into Admin values (@n,@e,@a,@p)", con);
            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@e", txtEmail.Text);
            cmd.Parameters.AddWithValue("@a", txtAge.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Text);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Redirect("AdminLogin.aspx");
        }
    }
}