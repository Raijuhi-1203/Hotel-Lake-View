using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_edit_staff : System.Web.UI.Page
{
    public enum MessageType { Success, Error, Info, Warning };
    protected void ShowToastMessage(string Message, MessageType type)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), System.Guid.NewGuid().ToString(), "ShowToastMessage('" + Message + "','" + type + "');", true);
    }

    Master mst = new Master();
    Encrypt enc = new Encrypt();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            SqlDataReader getData = mst.Select_Operation("Select * from staff Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txt_name.Text = getData["name"].ToString();
                txt_mobileno.Text = getData["mobileno"].ToString();
                txt_email.Text = getData["email"].ToString();
                txt_password.Text = getData["password"].ToString();
                txt_address.Text = getData["address"].ToString();
            }
            getData.Close();
        }
    }


    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txt_name.Text.Length > 0)
            {
                
                int saveData = mst.Edit_Staff(txt_name.Text, txt_email.Text, txt_password.Text, txt_mobileno.Text, txt_address.Text, Request.QueryString[0]);

                if (saveData > 0)
                {

                    ShowToastMessage("Data has been updatted.", MessageType.Error);

                    Response.Redirect("manage-staff.aspx");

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