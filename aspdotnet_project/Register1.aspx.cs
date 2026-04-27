using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

namespace aspdotnet_project
{
    public partial class Register1 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["aspdotnet_Project"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                return;
            }
            con.Open();

            //  Insert into Users table

            SqlCommand cmd1 = new SqlCommand("INSERT INTO User_tab(UserName,UserPhone,UserEmail,UserAddress,UserStatus) VALUES(@n,@p,@e,@a,@s); SELECT SCOPE_IDENTITY()", con);
            cmd1.Parameters.AddWithValue("@n", TextBox1.Text);
            cmd1.Parameters.AddWithValue("@p", TextBox2.Text);
            cmd1.Parameters.AddWithValue("@e", TextBox3.Text);
            cmd1.Parameters.AddWithValue("@a", TextBox4.Text);
            cmd1.Parameters.AddWithValue("@s", 1);
            int userId = Convert.ToInt32(cmd1.ExecuteScalar());

            //  Insert into Login table

            SqlCommand cmd2 = new SqlCommand("INSERT INTO Login_tab(UserId,Username,Password,LoginType,Status) VALUES(@uid,@u,@p,'User_tab',@Status)", con);
            cmd2.Parameters.AddWithValue("@uid", userId);
            cmd2.Parameters.AddWithValue("@u", TextBox5.Text);
            cmd2.Parameters.AddWithValue("@p", TextBox6.Text);
            cmd2.Parameters.AddWithValue("@Status", 1);
            cmd2.ExecuteNonQuery();
            con.Close();
            Label8.Text = "Registered Successfully!";
            // Optional redirect

            Response.Redirect("Login.aspx");

        }

    }

}
    
