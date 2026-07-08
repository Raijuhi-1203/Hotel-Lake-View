using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_edit_visiter : System.Web.UI.Page
{
    public enum MessageType { Success, Error, Info, Warning };
    protected void ShowToastMessage(string Message, MessageType type)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), System.Guid.NewGuid().ToString(), "ShowToastMessage('" + Message + "','" + type + "');", true);
    }

    Master mst = new Master();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            SqlDataReader getData = mst.Select_Operation("Select * from mstcustomer Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txtname.Text = getData["cust_name"].ToString();
                txtmob.Text = getData["mobileno"].ToString();
                txtadate.Text = getData["arrival_date"].ToString();
                txtatime.Text = getData["arrival_time"].ToString();
                txtnight.Text = getData["night"].ToString();
                txtnop.Text = getData["no_of_person"].ToString();
                txtnoa.Text = getData["no_adult"].ToString();
                txtnoc.Text = getData["no_child"].ToString();
                txtnof.Text = getData["no_female"].ToString();
                txtnom.Text = getData["no_male"].ToString();
                txtemail.Text = getData["email"].ToString();
                txtage.Text = getData["age"].ToString();
                txtaadhar.Text = getData["aadhar"].ToString();
                txtpan.Text = getData["pan"].ToString();
                txtcame.Text = getData["came_from"].ToString();
                txtgoing.Text = getData["going_to"].ToString();
                txtadd1.Text = getData["address_line1"].ToString();
                txtadd2.Text = getData["address_line2"].ToString();
                txtdpdt.Text = getData["departure_date"].ToString();
                txtdptime.Text = getData["departure_time"].ToString();
                dblgender.SelectedValue = getData["gender"].ToString();
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txtname.Text.Length > 0 && txtmob.Text.Length > 0 && txtatime.Text.Length > 0 && txtadate.Text.Length > 0 && txtnight.Text.Length > 0 && txtnop.Text.Length > 0 &&  txtaadhar.Text.Length > 0)
            {
                int saveData = mst.Edit_Visiter(Request.QueryString[0], txtname.Text, txtmob.Text, txtatime.Text, txtadate.Text, txtdpdt.Text, txtdptime.Text, txtnight.Text, txtnop.Text, txtnoa.Text, txtnoc.Text, txtnof.Text, txtnom.Text, txtage.Text, dblgender.SelectedValue, txtemail.Text, txtaadhar.Text, txtpan.Text, txtcame.Text, txtgoing.Text, txtadd1.Text,txtadd2.Text);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been updated.", MessageType.Error);
                    Response.Redirect("visiter-list.aspx");
                }
            }
            else
            {
                ShowToastMessage("All * field are required.", MessageType.Error);
            }
        }
        catch (SqlException ex)
        {
            ShowToastMessage(ex.Message, MessageType.Error);
        }
    }



    protected void btnsave_ServerClick1(object sender, EventArgs e)
    {
        try
        {
            if (txtname.Text.Length > 0 && txtmob.Text.Length > 0 && txtatime.Text.Length > 0 && txtadate.Text.Length > 0 && txtnight.Text.Length > 0 && txtnop.Text.Length > 0 && txtaadhar.Text.Length > 0)
            {
                int saveData = mst.Edit_Visiter(Request.QueryString[0], txtname.Text, txtmob.Text, txtatime.Text, txtadate.Text, txtdpdt.Text, txtdptime.Text, txtnight.Text, txtnop.Text, txtnoa.Text, txtnoc.Text, txtnof.Text, txtnom.Text, txtage.Text, dblgender.SelectedValue, txtemail.Text, txtaadhar.Text, txtpan.Text, txtcame.Text, txtgoing.Text, txtadd1.Text, txtadd2.Text);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been updated.", MessageType.Error);
                    Response.Redirect("visiter-list.aspx");
                }
            }
            else
            {
                ShowToastMessage("All * field are required.", MessageType.Error);
            }
        }
        catch (SqlException ex)
        {
            ShowToastMessage(ex.Message, MessageType.Error);
        }
    }
}