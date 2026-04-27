using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace aspdotnet_project
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Leave this empty
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(@"Server=DESKTOP-P3SI3D7\SQLEXPRESS;database=aspdotnet_Project;integrated security=true"))
            {
                SqlCommand cmd = new SqlCommand( "SELECT * FROM Login_tab WHERE Username=@u AND Password=@p", con);
                cmd.Parameters.AddWithValue("@u", TextBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@p", TextBox2.Text.Trim());
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    //  SET SESSION FIRST
                    Session["UserId"] = dr["UserId"].ToString();
                    //  DEBUG AFTER SETTING
                    Response.Write("SESSION SET = " + Session["UserId"]);
                    // NORMAL REDIRECT
                    Response.Redirect("HomePage.aspx");
                }
                else
                {
                    Label3.Text = "Invalid Login";
                }
            }
        }
    }
    
}
