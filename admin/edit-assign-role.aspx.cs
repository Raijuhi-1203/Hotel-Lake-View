using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_edit_assign_role : System.Web.UI.Page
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
            mst.BindDropDown(dblrole, "id", "role", "select * from role");
            mst.BindDropDown(dblstaff, "id", "name", "select * from staff");

            SqlDataReader getData = mst.Select_Operation("Select * from role_assign Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                dblrole.SelectedValue = getData["role_id"].ToString();
                dblstaff.SelectedValue = getData["staff_id"].ToString();
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (dblrole.SelectedItem.Text != "Please Select" && dblstaff.SelectedItem.Text != "Please Select")
            {
                int saveData = mst.Edit_Assign_Role(Request.QueryString[0],dblrole.SelectedValue, dblrole.SelectedItem.Text, dblstaff.SelectedValue, dblstaff.SelectedItem.Text);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been saved.", MessageType.Error);
                    Response.Redirect("manage-assign-role.aspx");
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