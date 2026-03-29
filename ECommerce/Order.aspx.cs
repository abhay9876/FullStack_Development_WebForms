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
    public partial class Order : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null)
                Response.Redirect("Login.aspx");

            if (!IsPostBack)
            {
                LoadOrders();
            }
               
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

        void LoadOrders()
        {
            int userId = GetUserId(Session["user"].ToString());

            string query = @"SELECT o.OrderId, o.OrderDate, o.Status, 
                            oi.ProductName, oi.Price, oi.Quantity, oi.TotalPrice 
                            FROM Orders o 
                            INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId 
                            WHERE o.UserId = " + userId + " ORDER BY o.OrderDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, cs);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvOrders.DataSource = dt;
            gvOrders.DataBind();
        }
    }
}