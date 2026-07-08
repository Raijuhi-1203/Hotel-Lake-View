using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_assign_role : System.Web.UI.Page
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
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (dblrole.SelectedItem.Text != "Please Select" && dblstaff.SelectedItem.Text != "Please Select")
            {
                int saveData = mst.Assign_Role(dblrole.SelectedValue, dblrole.SelectedItem.Text, dblstaff.SelectedValue, dblstaff.SelectedItem.Text);

                if (saveData > 0)
                {

                    ShowToastMessage("Data has been saved.", MessageType.Error);

                    dblstaff.SelectedIndex = 0;
                    dblrole.SelectedIndex = 0;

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