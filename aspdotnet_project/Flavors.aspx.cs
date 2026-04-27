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
    public partial class Flavors : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(

      ConfigurationManager.ConnectionStrings["aspdotnet_Project"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write("Flavors Page Loaded<br>");
            Response.Write("Session: " + Session["UserId"]);

            if (!IsPostBack)
            {
                LoadProducts();
            }
        }
        void LoadProducts()
        {
            try
            {
                //Response.Write("LoadProducts called<br>");

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Product_tab", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                //Response.Write("Rows: " + dt.Rows.Count + "<br>");

                rptProducts.DataSource = dt;
                rptProducts.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + ex.Message);
            }
        }

       
            protected void AddToCart_Click(object sender, EventArgs e)
            {
                if (Session["UserId"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                int pid = Convert.ToInt32(((Button)sender).CommandArgument);

                SqlCommand check = new SqlCommand(
                    "SELECT COUNT(*) FROM Cart_tab WHERE UserId=@u AND ProductId=@p", con);

                check.Parameters.AddWithValue("@u", Session["UserId"]);
                check.Parameters.AddWithValue("@p", pid);

                con.Open();
                int count = (int)check.ExecuteScalar();

                if (count > 0)
                {
                    SqlCommand update = new SqlCommand(
                        "UPDATE Cart_tab SET Quantity = Quantity + 1 WHERE UserId=@u AND ProductId=@p", con);

                    update.Parameters.AddWithValue("@u", Session["UserId"]);
                    update.Parameters.AddWithValue("@p", pid);
                    update.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand insert = new SqlCommand(
                        "INSERT INTO Cart_tab(UserId,ProductId,Quantity,SubTotal,CartStatus) VALUES(@u,@p,1,0,'Active')", con);

                    insert.Parameters.AddWithValue("@u", Session["UserId"]);
                    insert.Parameters.AddWithValue("@p", pid);
                    insert.ExecuteNonQuery();
                }

                con.Close();

                // ✅ stay on same page
                ((Button)sender).Text = "Added!";
            }



            protected void btnCart_Click(object sender, EventArgs e)
        {
            Response.Redirect("Cart.aspx");
        }
    }
}
