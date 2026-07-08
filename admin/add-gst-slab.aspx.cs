using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_add_gst_slab : System.Web.UI.Page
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
            mst.BindDropDown(dblgst,"id", "gst", "select * from gst");
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txtstart.Text.Length > 0 && txtend.Text.Length > 0)
            {
                int saveData = mst.Add_GST_Slab(txtstart.Text, txtend.Text, dblgst.SelectedItem.Text);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been saved.", MessageType.Error);
                    txtstart.Text = String.Empty;
                    txtend.Text = String.Empty;
                    dblgst.SelectedIndex = 0;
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