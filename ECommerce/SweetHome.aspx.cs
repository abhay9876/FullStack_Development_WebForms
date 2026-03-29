using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ECommerce
{
    public partial class SweetHome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtnAdmin(object sender, EventArgs e)
        {
            Response.Redirect("Admin.aspx");
        }

        protected void BtnUser(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }

    }
}