using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace aspdotnet_project
{
    public partial class HomePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Write("HOME SESSION: " + Session["UserId"]);

            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }
            protected void btnExplore_Click(object sender, EventArgs e)

        {

            Response.Redirect("Flavors.aspx");
        }
    }
}