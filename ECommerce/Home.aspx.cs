using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ECommerce
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Btn_Login(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void Btn_SignUp(object sender, EventArgs e)
        {
            Response.Redirect("SignUp.aspx");
        }

       

    }
}