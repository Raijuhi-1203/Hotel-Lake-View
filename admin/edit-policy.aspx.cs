using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_edit_policy : System.Web.UI.Page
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
            SqlDataReader getData = mst.Select_Operation("Select * from policy Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txtctime.Text = getData["checkout_time"].ToString();
                txtghour.Text = getData["grace_hour"].ToString();
                dbltype.SelectedValue = getData["type"].ToString();
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txtctime.Text.Length > 0 && txtghour.Text.Length > 0)
            {
                int saveData = mst.Edit_Policy(Request.QueryString[0],txtctime.Text, txtghour.Text, dbltype.SelectedValue);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been saved.", MessageType.Error);
                    Response.Redirect("manage-policy.aspx");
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