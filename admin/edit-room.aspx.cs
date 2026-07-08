using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public partial class admin_edit_room : System.Web.UI.Page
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

            SqlDataReader getData = mst.Select_Operation("Select * from room Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txtroom.Text = getData["room"].ToString();
                txtsbed.Text = getData["single_bed"].ToString();
                txtdbed.Text = getData["double_bed"].ToString();
                txttrbed.Text = getData["triple_bed"].ToString();
                dblrtype.SelectedValue = getData["room_type_id"].ToString();
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (dblrtype.SelectedItem.Text != "Please Select" && txtroom.Text.Length > 0 && txtdbed.Text.Length > 0 && txtsbed.Text.Length > 0)
            {
                int saveData = mst.Edit_Room(Request.QueryString[0],dblrtype.SelectedValue, dblrtype.SelectedItem.Text, txtroom.Text, txtsbed.Text, txtdbed.Text, txttrbed.Text);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been updated.", MessageType.Error);
                    Response.Redirect("manage-room.aspx");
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