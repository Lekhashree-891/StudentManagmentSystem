using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagmentSystem
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("select Count(*) from Users where Username=@Username and Password=@Password", con);
                cmd.Parameters.AddWithValue("@Username", TxtUsername.Text);
                cmd.Parameters.AddWithValue("@Password", TxtPassword.Text);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if(count>0)
                {
                    Response.Redirect("StudentList.aspx");
                }
                else
                {
                    LblMessage.Text = "Invalid Username or Password";
                }

            }
        }
    }
}