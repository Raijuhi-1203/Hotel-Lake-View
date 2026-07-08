using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_firm_details : System.Web.UI.Page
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
            SqlDataReader getData = mst.Select_Operation("Select * from firm_details Where id='1'");
            if (getData.Read())
            {
                txtname.Text = getData["firm_Name"].ToString();
                txtmail.Text = getData["firm_email"].ToString();
                txtmobile.Text = getData["firm_mobileno"].ToString();
                txtgstin.Text = getData["firm_gstino"].ToString();
                txtaddress.Text = getData["firm_address"].ToString();
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txtname.Text.Length > 0 && txtmobile.Text.Length > 0 && txtmail.Text.Length > 0 && txtgstin.Text.Length > 0 && txtaddress.Text.Length > 0)
            {
                int saveData = mst.Edit_FirmDetails("1", txtname.Text, txtmobile.Text, txtmail.Text, txtgstin.Text, txtaddress.Text);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been updated.", MessageType.Error);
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