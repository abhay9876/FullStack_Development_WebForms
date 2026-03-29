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
    public partial class Cart : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
        int grandTotal = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
                LoadCart();
        }

        int GetUserId(string email)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();
            SqlCommand cmd = new SqlCommand("select Id FROM Users WHERE Email = @email", con);
            cmd.Parameters.AddWithValue("@email", email);
            object result = cmd.ExecuteScalar();
            con.Close();

            if (result != null)
            {
                return Convert.ToInt32(result);
            }
            else
            {
                return 0;
            }

        }
        void LoadCart()
        {
            int id = GetUserId(Session["user"].ToString());
            SqlDataAdapter da = new SqlDataAdapter("SELECT Id, ProductName, Price, Quantity, (Price * Quantity) as TotalPrice FROM Cart WHERE UserId=@uid", cs);
            da.SelectCommand.Parameters.AddWithValue("@uid", id);

            DataTable dt = new DataTable();
            da.Fill(dt);

            GridView2.DataSource = dt;
            GridView2.DataBind();

            if (dt.Rows.Count > 0)
            {
                
                foreach (DataRow row in dt.Rows)
                {
                    grandTotal += Convert.ToInt32(row["TotalPrice"]);
                }
                lblGrandTotal.Text = "Grand Total: " + grandTotal;
                lblGrandTotal.Visible = true;
            }
        }

        protected void GridView_RowCart(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveCart")
            {

                int cartId = Convert.ToInt32(e.CommandArgument);

                SqlConnection con = new SqlConnection(cs);
                con.Open();

                SqlCommand cmd = new SqlCommand("delete from Cart where Id=@id", con);
                cmd.Parameters.AddWithValue("@id", cartId);
                cmd.ExecuteNonQuery();

                con.Close();

                LoadCart();


            }

        }

        protected void BtnPlaceOrder(object sender, EventArgs e)
        {
            int userId = GetUserId(Session["user"].ToString());

            SqlConnection con = new SqlConnection(cs);
            con.Open();

            SqlCommand checkCmd = new SqlCommand("select COUNT(*) from Cart Where UserId=@uid", con);
            checkCmd.Parameters.AddWithValue("@uid", userId);
            int count = (int)checkCmd.ExecuteScalar();

            if (count == 0)
            {
                lblMessage.Text = "Cart is empty!";
                return;
            }

            SqlDataAdapter da = new SqlDataAdapter("select ProductName, Price, Quantity, (Price * Quantity) as TotalPrice from Cart where UserId=@uid", con);
            da.SelectCommand.Parameters.AddWithValue("@uid", userId);
            DataTable cartItems = new DataTable();
            da.Fill(cartItems);
            
            foreach (DataRow row in cartItems.Rows)
            {
                grandTotal += Convert.ToInt32(row["TotalPrice"]);
            }
            SqlCommand orderCmd = new SqlCommand("INSERT INTO Orders (UserId, TotalAmount, OrderDate, Status) OUTPUT INSERTED.OrderId VALUES (@uid, @total, GETDATE(), 'Pending')", con);
            orderCmd.Parameters.AddWithValue("@uid", userId);
            orderCmd.Parameters.AddWithValue("@total", grandTotal);

            int orderId = (int)orderCmd.ExecuteScalar();

            foreach (DataRow row in cartItems.Rows)
            {
                SqlCommand itemCmd = new SqlCommand("INSERT INTO OrderItems (OrderId, ProductName, Price, Quantity, TotalPrice) VALUES (@orderId, @pname, @price, @qty, @total)", con);
                itemCmd.Parameters.AddWithValue("@orderId", orderId);
                itemCmd.Parameters.AddWithValue("@pname", row["ProductName"].ToString());
                itemCmd.Parameters.AddWithValue("@price", Convert.ToInt32(row["Price"]));
                itemCmd.Parameters.AddWithValue("@qty", Convert.ToInt32(row["Quantity"]));
                itemCmd.Parameters.AddWithValue("@total", Convert.ToInt32(row["TotalPrice"]));
                itemCmd.ExecuteNonQuery();
            }

            SqlCommand clearCartCmd = new SqlCommand("DELETE FROM Cart WHERE UserId=@uid", con);
            clearCartCmd.Parameters.AddWithValue("@uid", userId);
            clearCartCmd.ExecuteNonQuery();
            lblMessage.Text = $"Order placed successfully!! Order ID: {orderId}";
            grandTotal = 0;
            LoadCart();

            con.Close();
        }

    }
}