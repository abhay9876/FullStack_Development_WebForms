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
    public partial class Wishlist : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
                LoadWish();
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
        void LoadWish()
        {
            int id = GetUserId(Session["user"].ToString());
            SqlDataAdapter da = new SqlDataAdapter("SELECT Id, ProductName, Price FROM Wishlist WHERE UserId=@uid", cs);
            da.SelectCommand.Parameters.AddWithValue("@uid", id);

            DataTable dt = new DataTable();
            da.Fill(dt);

            GridView3.DataSource = dt;
            GridView3.DataBind();

           
        }


        protected void GridView_RowWish(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveWish")
            {

                int cartId = Convert.ToInt32(e.CommandArgument);

                SqlConnection con = new SqlConnection(cs);
                con.Open();

                SqlCommand cmd = new SqlCommand("delete from Wishlist where Id=@id", con);
                cmd.Parameters.AddWithValue("@id", cartId);
                cmd.ExecuteNonQuery();

                con.Close();

                LoadWish();


            }

            if(e.CommandName == "AddCart")
            {
                if (Session["user"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                string email = Session["user"].ToString();
                int userId = GetUserId(email);
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = GridView3.Rows[index];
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

                    lblMessage.Text = "Already in the Cart !!";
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

        }
    }
}