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
    public partial class p5 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-NM0FPR5F\SQLEXPRESS;Database=AspExample;Integrated Security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            Bind_grid();

        }
        public void Bind_grid()
        {
            string s = "select * from UserRegister";

            SqlDataAdapter da = new SqlDataAdapter(s, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void LinkButton1_Command(object sender, CommandEventArgs e)//e=id
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            string del = "delete from UserRegister where Id=" + getid + "";
            SqlCommand cmd = new SqlCommand(del, con);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if(i==1)
            {
                Label1.Text = "Deleted";

            }
            Bind_grid();
        }
    }
}