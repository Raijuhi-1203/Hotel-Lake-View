using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_edit_gst_slab : System.Web.UI.Page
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
            mst.BindDropDown(dblgst, "id", "gst", "select * from gst");
            SqlDataReader getData = mst.Select_Operation("Select * from gst_slab Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txtend.Text = getData["end_time"].ToString();
                txtstart.Text = getData["start_time"].ToString();
                dblgst.SelectedItem.Text = getData["gst"].ToString();
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txtstart.Text.Length > 0 && txtend.Text.Length > 0)
            {
                int saveData = mst.Edit_GST_Slab(Request.QueryString[0],txtstart.Text, txtend.Text, dblgst.SelectedItem.Text);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been saved.", MessageType.Error);
                    Response.Redirect("manage-gst-slab.aspx");
                    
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