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
    public partial class p4 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-NM0FPR5F\SQLEXPRESS;Database=AspExample;Integrated Security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {


                string s = "select Id,Name from UserRegister ";
                SqlDataAdapter dr = new SqlDataAdapter(s, con);
                DataSet ds = new DataSet();
                dr.Fill(ds);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "Name";
                DropDownList1.DataValueField = "Id";
                DropDownList1.DataBind();
            }


        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Label1.Text = DropDownList1.SelectedItem.Text;
            Label2.Text = DropDownList1.SelectedItem.Value;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string str1 = "Select * from UserRegister";
            SqlDataAdapter da = new SqlDataAdapter(str1,con);
            DataSet ds1 = new DataSet();
            da.Fill(ds1);
            GridView1.DataSource = ds1;
            GridView1.DataBind();

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            String s3 = "select * from UserRegister";
            SqlDataAdapter da = new SqlDataAdapter(s3, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            DataList1.DataSource = ds;
            DataList1.DataBind();
                
        }
    }
}