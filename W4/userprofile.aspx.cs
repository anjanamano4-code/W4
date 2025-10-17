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
    public partial class userprofile : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-NM0FPR5F\SQLEXPRESS;Database=AspExample;Integrated Security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
           if(!IsPostBack)
            {
                string str = "select Name,Age,Phone,Email,Photo from UserRegister where Id=" + Session["uid"] + "";
                SqlCommand cmd = new SqlCommand(str, con);
                con.Open();
                SqlDataReader d = cmd.ExecuteReader();
                while (d.Read())
                {
                    TextBox1.Text = d["Name"].ToString();
                    TextBox2.Text = d["Age"].ToString();
                    TextBox4.Text = d["Phone"].ToString();
                    TextBox5.Text = d["Email"].ToString();
                    Image1.ImageUrl = d["Photo"].ToString();
                }

                con.Close();
            }
        }
           

        protected void Button1_Click(object sender, EventArgs e)
        {
            string st1 = " Update UserRegister Set Age="+TextBox2.Text+",Phone="+TextBox4.Text+" where Id='" + Session["uid"] + "'";
            SqlCommand cmd1 = new SqlCommand(st1, con);
            con.Open();
            int i1=cmd1.ExecuteNonQuery();
            if(i1==1)
            {
                Label7.Text = "edited";
            }
            con.Close();

        }
    }
}