
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace ECommerce
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        protected void Btn_LogOut(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

       void LoadProducts()
        {
            SqlConnection con = new SqlConnection(cs);
            SqlDataAdapter da = new SqlDataAdapter("select ProductName,Price,Category from Products", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
           
           
            GridView1.DataSource = dt;
            GridView1.DataBind();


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
        protected void Grid_Row(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddCart")
            {
                if (Session["user"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                string email = Session["user"].ToString();
                int userId = GetUserId(email);
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = GridView1.Rows[index];
                string name = row.Cells[0].Text;
                int price = Convert.ToInt32(row.Cells[1].Text);

                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand checkCmd = new SqlCommand("select Quantity from Cart where UserId=@uid AND ProductName=@pname", con);
                checkCmd.Parameters.AddWithValue("@uid", userId);
                checkCmd.Parameters.AddWithValue("@pname", name);

                object result = checkCmd.ExecuteScalar();

                if (result != null)
                {
                    
                    SqlCommand uCmd = new SqlCommand("update Cart set Quantity = Quantity + 1 where UserId=@uid AND ProductName=@pname", con);
                    uCmd.Parameters.AddWithValue("@uid", userId);
                    uCmd.Parameters.AddWithValue("@pname", name);
                    uCmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand insertCmd = new SqlCommand("insert INto Cart (UserId, ProductName, Price, Quantity) Values (@uid, @pname, @price, 1)", con);
                    insertCmd.Parameters.AddWithValue("@uid", userId);
                    insertCmd.Parameters.AddWithValue("@pname", name);
                    insertCmd.Parameters.AddWithValue("@price", price);
                    insertCmd.ExecuteNonQuery();
                }
                

                con.Close();
            }

            if (e.CommandName == "Wishlist")
            {
                if (Session["user"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }
                string email = Session["user"].ToString();
                int userId = GetUserId(email);
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = GridView1.Rows[index];
                string name = row.Cells[0].Text;
                int price = Convert.ToInt32(row.Cells[1].Text);

                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand checkCmd = new SqlCommand("select ProductName from Wishlist where UserId=@uid AND ProductName=@pname", con);
                checkCmd.Parameters.AddWithValue("@uid", userId);
                checkCmd.Parameters.AddWithValue("@pname", name);

                object result = checkCmd.ExecuteScalar();

                if (result != null)
                {
                    lblMessage.Text = "Already in Wishlist!!";
                    return;
                }
                else
                {
                    SqlCommand insertCmd = new SqlCommand("insert Into Wishlist (UserId, ProductName, Price) Values (@uid, @pname, @price)", con);
                    insertCmd.Parameters.AddWithValue("@uid", userId);
                    insertCmd.Parameters.AddWithValue("@pname", name);
                    insertCmd.Parameters.AddWithValue("@price", price);
                    insertCmd.ExecuteNonQuery();

                    lblMessage.Text = "Added to Wishlist!!";
                }


            }
        }
    }
}

 