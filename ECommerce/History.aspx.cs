using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ECommerce
{
    public partial class History : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null)
                Response.Redirect("Login.aspx");

            if (!IsPostBack)
                LoadOrderHistory();
        }

        int GetUserId(string email)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Id FROM Users WHERE Email=@email", con);
            cmd.Parameters.AddWithValue("@email", email);
            int id = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return id;
        }

        void LoadOrderHistory()
        {
            int userId = GetUserId(Session["user"].ToString());

            string query = "SELECT OrderId, OrderDate, TotalAmount, Status FROM Orders WHERE UserId = " + userId + " ORDER BY OrderDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, cs);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvOrderHistory.DataSource = dt;
            gvOrderHistory.DataBind();
        }











    }
}