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
    public partial class p1 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-NM0FPR5F\SQLEXPRESS;Database=AspExample;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {


            Panel3.Visible = true;
            Label24.Text = TextBox1.Text;
            Label25.Text = TextBox2.Text;
            Label26.Text = TextBox13.Text;
            Label27.Text = TextBox4.Text;
            Label28.Text = TextBox5.Text;
            Label29.Text = RadioButtonList1.SelectedItem.Text;
            Label30.Text = DropDownList1.SelectedItem.Text + " ";
            String s = " ";
            for (int i = 0; i < CheckBoxList1.Items.Count; i++)
            {
                if (CheckBoxList1.Items[i].Selected)
                {
                    s = s + CheckBoxList1.Items[i] + ",";
                }
            }
            Label31.Text = s;
            String s1 = " ";
            s1 = "~/phs/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(s1));
            Image1.ImageUrl = s1;
            Label33.Text = TextBox10.Text;
            Label34.Text = TextBox11.Text;
            Label35.Text = TextBox12.Text;



        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string p = "~/aspp/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string sel = " ";
            for (int i = 0; i < CheckBoxList1.Items.Count; i++)
            {
                if (CheckBoxList1.Items[i].Selected)
                {
                    sel += CheckBoxList1.Items[i].Text;
                }
            }
            string str="insert into UserRegister values('"+TextBox1.Text+"',"+TextBox2.Text+","+TextBox4.Text+",'"+ TextBox5.Text+"','"+RadioButtonList1.Text+"','"+DropDownList1.Text+"','"+sel+"','"+p+"','"+TextBox10.Text+"','"+TextBox11.Text+"')";
            SqlCommand cmd = new SqlCommand(str, con);
            con.Open();
            int i1=cmd.ExecuteNonQuery();
            con.Close();
            if(i1==1)
                {
                Label36.Text = "inserted";

            }
        }

        protected void TextBox10_TextChanged(object sender, EventArgs e)
        {
            string s2="select count(Id) from UserRegister where Username='"+TextBox10.Text+"'";
            SqlCommand cmd = new  SqlCommand(s2, con);
            con.Open();
            string s3 = cmd.ExecuteScalar().ToString();
            con.Close();
            int id1 = Convert.ToInt32(s3);
            if(id1>=1)
            {
                Label37.Visible = true;

                Label37.Text = "username already exist";
            }
            else
            {
                Label37.Visible = false;

            }

        }
    }
}