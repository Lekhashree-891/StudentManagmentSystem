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
    public partial class AddStudent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            if(TxtName.Text==""||TxtAge.Text==""||TxtClass.Text==""||TxtEmail.Text=="")
            {
                LblMessage.Text = "All Fields are required";
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Insert into Students(Name,Age,Class,Email)" +
                    "values(@Name,@Age,@Class,@Email)", con);
                cmd.Parameters.AddWithValue("@Name", TxtName.Text);
                cmd.Parameters.AddWithValue("@Age", TxtAge.Text);
                cmd.Parameters.AddWithValue("@Class", TxtClass.Text);
                cmd.Parameters.AddWithValue("@Email", TxtEmail.Text);
                int affected_rows =  cmd.ExecuteNonQuery();
                if(affected_rows>0)
                {
                    Response.Redirect("StudentList.aspx");
                }
                else
                {
                    LblMessage.Text = "Insert Failed";
                }

            }
        }

        protected void BtnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("StudentList.aspx");
        }
    }
}