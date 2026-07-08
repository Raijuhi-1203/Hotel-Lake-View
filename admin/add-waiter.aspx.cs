using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_add_department : System.Web.UI.Page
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

        }
    }


    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txt_name.Text.Length > 0 && txt_mobileno.Text.Length > 0 && txtano.Text.Length > 0 && txt_address.Text.Length > 0)
            {
                int saveData = mst.Add_Waiter(txt_name.Text, txtano.Text, txt_mobileno.Text, txt_address.Text);

                if (saveData > 0)
                {

                    ShowToastMessage("Data has been saved.", MessageType.Error);

                    txt_name.Text = String.Empty;
                    txt_mobileno.Text = String.Empty;
                    txtano.Text = String.Empty;
                    txt_address.Text = String.Empty;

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