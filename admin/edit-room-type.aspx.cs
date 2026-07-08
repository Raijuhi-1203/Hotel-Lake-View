using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_edit_room_type : System.Web.UI.Page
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
            SqlDataReader getData = mst.Select_Operation("Select * from room_type Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txname.Text = getData["room_type"].ToString();
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txname.Text.Length > 0)
            {
                int saveData = mst.Edit_Room_Type(txname.Text, Request.QueryString[0]);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been updated.", MessageType.Error);
                    Response.Redirect("manage-room-type.aspx");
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