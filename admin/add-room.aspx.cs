using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_add_room : System.Web.UI.Page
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
            mst.BindDropDown(dblrtype, "id", "room_type", "select * from room_type");
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (dblrtype.SelectedItem.Text != "Please Select" && txtroom.Text.Length > 0 && txtdbed.Text.Length > 0 && txtsbed.Text.Length > 0)
            {
                int saveData = mst.Add_Room(dblrtype.SelectedValue, dblrtype.SelectedItem.Text, txtroom.Text, txtsbed.Text,txtdbed.Text, txttrbed.Text);

                if (saveData > 0)
                {

                    ShowToastMessage("Data has been saved.", MessageType.Error);

                    dblrtype.SelectedIndex = 0;
                    txtsbed.Text = string.Empty;
                    txtdbed.Text = string.Empty;
                    txttrbed.Text = string.Empty;
                    txtroom.Text = string.Empty;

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