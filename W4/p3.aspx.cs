using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace W4
{
    public partial class p3 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-NM0FPR5F\SQLEXPRESS;Database=AspExample;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string s = "select count(Id) from UserRegister where Username='"+TextBox1.Text +"'and Password='" +TextBox2.Text +"'";
            SqlCommand cmd = new SqlCommand(s, con);
            con.Open();
            string cid = cmd.ExecuteScalar().ToString();
            con.Close();
            if(cid=="1")
            {
                string s1 = "select Id from UserRegister where Username='" + TextBox1.Text + "'and password='" + TextBox2.Text + "'";
                SqlCommand cmd1 = new SqlCommand(s1, con);
                con.Open();
                string id = cmd.ExecuteScalar().ToString();
                con.Close();
                Session["uid"] = id;




                Response.Redirect("userprofile.aspx");
                //Label3.Text = "Success";

            }
            else
            {
                Label3.Text = "Invalid username and password";
            }

        }
    }
}