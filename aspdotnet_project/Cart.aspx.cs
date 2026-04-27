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
    public partial class Cart : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection( ConfigurationManager.ConnectionStrings["aspdotnet_Project"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
                Response.Redirect("Login.aspx");
            if (!IsPostBack)
                LoadCart();
        }
        void LoadCart()
        {
            SqlDataAdapter da = new SqlDataAdapter(
        "SELECT c.CartId, p.ProductName, c.Quantity, p.Price, (c.Quantity * p.Price) AS SubTotal " +
        "FROM Cart_tab c JOIN Product_tab p ON c.ProductId = p.ProductId " +
        "WHERE c.UserId=@uid", con);

            da.SelectCommand.Parameters.AddWithValue("@uid", Session["UserId"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();

            decimal total = 0;
            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["SubTotal"]);
            }

            Total.Text = "Total: ₹ " + total;
        }
        // Delete item
        protected void GridView1_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int cartId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Cart_tab WHERE CartId=@id", con);
            cmd.Parameters.AddWithValue("@id", cartId);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            LoadCart();
        }
        // Place order
        protected void btnOrder_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Orders_tab(UserId,OrderStatus) VALUES(@u,'Placed')", con);
            cmd.Parameters.AddWithValue("@u", Session["UserId"]);
            con.Open();
            cmd.ExecuteNonQuery();
            // Clear cart
            SqlCommand clear = new SqlCommand(
            "DELETE FROM Cart_tab WHERE UserId=@u", con);
            clear.Parameters.AddWithValue("@u", Session["UserId"]);
            clear.ExecuteNonQuery();
            con.Close();
            Msg.Text = "Order Placed Successfully!";
            LoadCart();

        }

    }
}
    