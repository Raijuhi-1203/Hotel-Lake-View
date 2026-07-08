using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_add_advance : System.Web.UI.Page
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
            mst.BindDropDown(dblroomtype, "id", "room_type", "select * from room_type");

            SqlDataReader getData = mst.Select_Operation("select * from mstcustomer a left join roombooking as b on a.sno=b.sno where a.sno='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                dblroomtype.SelectedItem.Text = getData["room_type"].ToString();
                
                txtroomid.Text = getData["room_id"].ToString();
                txtroomno.Text = getData["roomno"].ToString();
               // dblprefrence.SelectedValue = getData["staff_id"].ToString();
                txtadate.Text = getData["arrival_date"].ToString();
                txtatime.Text = getData["arrival_time"].ToString();
                txtmob.Text = getData["mobileno"].ToString();
                txtvname.Text = getData["cust_name"].ToString();
                txtnight.Text = getData["night"].ToString();
                txtnop.Text = getData["no_of_person"].ToString();
            }
            getData.Close();
        }
    }


    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        GenerateAdvanceId();
        try
        {
            if (txtadvdt.Text.Length > 0 && txtnamt.Text.Length > 0 && dlmode.SelectedItem.Text!= "Select Please")
            {
                int saveData = mst.Add_Advance(lbl_advance_id.Text,Request.QueryString[0],txtroomid.Text, txtadvdt.Text,  txtnamt.Text,dlmode.SelectedItem.Text);

                if (saveData > 0)
                {

                    ShowToastMessage("Data has been saved.", MessageType.Error);
                    Response.Redirect("dashboard.aspx");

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


    private void GenerateAdvanceId()
    {
        SqlDataReader readiddr = mst.Select_Operation("SELECT count(*) as id FROM roomadvance ORDER BY id DESC");
        if (readiddr.Read())
        {
            if (readiddr["id"] == DBNull.Value)
            {
                lbl_advance_id.Text = "1";
                lbl_advance_id.Text = "A0000" + DateTime.Now.Month + Convert.ToString(lbl_advance_id.Text);
            }
            else
            {
                lbl_advance_id.Text = readiddr["id"].ToString();
                lbl_advance_id.Text = Convert.ToString(Convert.ToInt32(lbl_advance_id.Text) + 1);
                lbl_advance_id.Text = "A0000" + DateTime.Now.Month + Convert.ToString(lbl_advance_id.Text);
            }
        }
        else
        {
            lbl_advance_id.Text = "1";
            lbl_advance_id.Text = "A0000" + DateTime.Now.Month + Convert.ToString(lbl_advance_id.Text);
        }

        readiddr.Close();

    }


}