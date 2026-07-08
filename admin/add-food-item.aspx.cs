using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_add_food_item : System.Web.UI.Page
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
            if (txtfood.Text.Length > 0 && txtrate.Text.Length>0 && txtcgst.Text.Length>0 && txtsgst.Text.Length>0 && txtqty.Text.Length>0)
            {
                int saveData = mst.Add_Food(txtfood.Text, txtrate.Text, txtcgst.Text, txtsgst.Text, txtqty.Text, dbltaxble.SelectedValue);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been saved.", MessageType.Error);
                    txtfood.Text = String.Empty;
                    txtrate.Text = String.Empty;
                    txtcgst.Text = String.Empty;
                    txtsgst.Text = String.Empty;
                    txtqty.Text = String.Empty;
                    dbltaxble.SelectedIndex = 0;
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