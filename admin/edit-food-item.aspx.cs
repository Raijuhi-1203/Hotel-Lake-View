using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_edit_food_item : System.Web.UI.Page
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
            SqlDataReader getData = mst.Select_Operation("Select * from food_item Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txtfood.Text = getData["name"].ToString();
                txtrate.Text = getData["rate"].ToString();
                txtcgst.Text = getData["cgst"].ToString();
                txtsgst.Text = getData["sgst"].ToString();
                txtqty.Text = getData["qty"].ToString();
                dbltaxble.SelectedValue = getData["taxble"].ToString();
            }
            getData.Close();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txtfood.Text.Length > 0 && txtrate.Text.Length > 0 && txtcgst.Text.Length > 0 && txtsgst.Text.Length > 0 && txtqty.Text.Length > 0)
            {
                int saveData = mst.Edit_Food(Request.QueryString[0],txtfood.Text, txtrate.Text, txtcgst.Text, txtsgst.Text, txtqty.Text, dbltaxble.SelectedValue);

                if (saveData > 0)
                {
                    ShowToastMessage("Data has been updated.", MessageType.Error);
                    Response.Redirect("manage-food-item.aspx");
                    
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