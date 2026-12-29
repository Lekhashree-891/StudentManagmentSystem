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
    public partial class EditStudent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                Loadstudent();
            }
        }
        private void Loadstudent()

        {
            int id = Convert.ToInt32(Request.QueryString["id"]);

            string cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from Students where id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader dr = cmd.ExecuteReader();
                if(dr.Read())
                {
                    TxtName.Text = dr["Name"].ToString();
                    TxtAge.Text = dr["Age"].ToString();
                    TxtClass.Text = dr["Class"].ToString();
                    TxtEmail.Text = dr["Email"].ToString();
                }


            }
        }
        protected void BtnEdit_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Request.QueryString["id"]);

            string cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Update Students set Name=@Name,Age=@Age," +
                    "Class=@Class,Email=@Email where id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@Name", TxtName.Text);
                cmd.Parameters.AddWithValue("@Age", TxtAge.Text);
                cmd.Parameters.AddWithValue("@Class", TxtClass.Text);
                cmd.Parameters.AddWithValue("@Email", TxtEmail.Text);
                int affected_rows = cmd.ExecuteNonQuery();
                if (affected_rows>0)
                {
                    Response.Redirect("StudentList.aspx");

                }
                else
                {
                    LblMessage.Text = "Update Failed";
                }
            }
        }

        protected void BtnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("StudentList.aspx");
        }
    }
}