using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace Bookstore
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBooks();
            }
        }

        protected void Btn_LogOut(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        void LoadBooks()
        {
            SqlConnection con = new SqlConnection(cs);
            SqlDataAdapter da = new SqlDataAdapter("select BookName, Author, Price, Genre from Books", con);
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
                int price = Convert.ToInt32(row.Cells[2].Text);

                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand checkCmd = new SqlCommand("select Quantity from Cart where UserId=@uid AND BookName=@bname", con);
                checkCmd.Parameters.AddWithValue("@uid", userId);
                checkCmd.Parameters.AddWithValue("@bname", name);

                object result = checkCmd.ExecuteScalar();

                if (result != null)
                {
                    SqlCommand uCmd = new SqlCommand("update Cart set Quantity = Quantity + 1 where UserId=@uid AND BookName=@bname", con);
                    uCmd.Parameters.AddWithValue("@uid", userId);
                    uCmd.Parameters.AddWithValue("@bname", name);
                    uCmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand insertCmd = new SqlCommand("insert Into Cart (UserId, BookName, Price, Quantity) Values (@uid, @bname, @price, 1)", con);
                    insertCmd.Parameters.AddWithValue("@uid", userId);
                    insertCmd.Parameters.AddWithValue("@bname", name);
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
                int price = Convert.ToInt32(row.Cells[2].Text);

                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand checkCmd = new SqlCommand("select BookName from Wishlist where UserId=@uid AND BookName=@bname", con);
                checkCmd.Parameters.AddWithValue("@uid", userId);
                checkCmd.Parameters.AddWithValue("@bname", name);

                object result = checkCmd.ExecuteScalar();

                if (result != null)
                {
                    lblMessage.Text = "Already in Wishlist!!";
                    return;
                }
                else
                {
                    SqlCommand insertCmd = new SqlCommand("insert Into Wishlist (UserId, BookName, Price) Values (@uid, @bname, @price)", con);
                    insertCmd.Parameters.AddWithValue("@uid", userId);
                    insertCmd.Parameters.AddWithValue("@bname", name);
                    insertCmd.Parameters.AddWithValue("@price", price);
                    insertCmd.ExecuteNonQuery();

                    lblMessage.Text = "Added to Wishlist!!";
                }

                con.Close();
            }
        }
    }
}
