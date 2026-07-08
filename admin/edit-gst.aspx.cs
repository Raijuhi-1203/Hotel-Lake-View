using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_edit_gst : System.Web.UI.Page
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
            SqlDataReader getData = mst.Select_Operation("Select * from gst Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txigst.Text = getData["igst"].ToString();
                txtgst.Text = getData["gst"].ToString();
                txtcgst.Text = getData["cgst"].ToString();
                txtsgst.Text = getData["sgst"].ToString();
                
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txtgst.Text.Length > 0 && txtcgst.Text.Length > 0 && txtsgst.Text.Length > 0 && txigst.Text.Length > 0)
            {
                int saveData = mst.Edit_GST(Request.QueryString[0],txtgst.Text, txtcgst.Text, txtsgst.Text, txigst.Text);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been saved.", MessageType.Error);
                    Response.Redirect("manage-gst.aspx");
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