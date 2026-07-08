using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_hotel_booking : System.Web.UI.Page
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
            txtadate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtatime.Text = DateTime.Now.ToString("HH:mm:ss");
            txtadvdt.Text = DateTime.Now.ToString("yyyy-MM-dd");

            rptbindresrv.DataSource = mst.GetData("select max(a.room)room from room a left join roomadvance as b on a.id=b.roomno left join mstcustomer as c on b.custsno=c.sno and c.checkout='NO' where c.checkout='NO' group by a.room");
            rptbindresrv.DataBind();

            rptbinddata.DataSource = mst.GetData("select max(a.room)room,max(b.sno)sno,max(b.custsno)custsno,max(b.roomno)roomno,max(b.advance_date),max(b.advance_amount)advance_amount,max(b.payment_mode)payment_mode,max(isnull(c.checkout,'YES'))checkout from room a left join roomadvance as b on a.id=b.roomno left join mstcustomer as c on b.custsno=c.sno and c.checkout='NO' where c.checkout is null group by a.room");
            rptbinddata.DataBind();

        }
    }

    protected void dblroomtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        mst.BindDropDown(dblroom, "id", "room", "select * from room where room_type_id='"+ dblroomtype.SelectedValue +"'");
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        GenerateId();
        GenerateAdvanceId();
        try
        {
            if (dlmode.SelectedItem.Text != "Please Select" && dblroomtype.SelectedItem.Text != "Please Select" && dblroom.SelectedItem.Text != "Please Select" && dblprefrence.SelectedItem.Text != "Please Select" && txtadate.Text.Length > 0 && txtatime.Text.Length > 0 && txtmob.Text.Length > 0 && txtvname.Text.Length > 0 && txtnight.Text.Length > 0 && txtnop.Text.Length > 0 && txtadvdt.Text.Length > 0 && txtrate.Text.Length > 0 && txtdis.Text.Length > 0 && txtnetrate.Text.Length > 0 && txtnamt.Text.Length > 0 && txtotal.Text.Length > 0)
            {
                int saveData2 = mst.Add_Customer(lbl_auto_id.Text, txtadate.Text, txtatime.Text,txtnight.Text,txtvname.Text,txtmob.Text, dlmode.SelectedValue,txtnop.Text,"NO");

                int saveData = mst.Add_RoomAdvance(lbl_advance_id.Text,lbl_auto_id.Text, txtadate.Text, dblroom.SelectedValue, txtnamt.Text,dlmode.SelectedValue);
                
                int saveData1 = mst.Add_RoomBooking(lbl_auto_id.Text, dblroom.SelectedValue, dblroom.SelectedItem.Text, dblroomtype.SelectedItem.Text,txtrate.Text,txtdis.Text,txtotal.Text);
                
                if (saveData > 0)
                {
                    ShowToastMessage("Data has been saved.", MessageType.Error);
                    Response.Redirect("print-bill.aspx?ref=" + lbl_advance_id.Text + "");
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
        SqlDataReader readiddr = mst.Select_Operation("SELECT top 1 id as id FROM roomadvance ORDER BY id DESC");
        if (readiddr.Read())
        {
            if (readiddr["id"] == DBNull.Value)
            {
                lbl_advance_id.Text = "1";
                lbl_advance_id.Text = "A0000" +  Convert.ToString(lbl_advance_id.Text);
            }
            else
            {
                lbl_advance_id.Text = readiddr["id"].ToString();
                lbl_advance_id.Text = Convert.ToString(Convert.ToInt32(lbl_advance_id.Text) + 1);
                lbl_advance_id.Text = "A0000" +  Convert.ToString(lbl_advance_id.Text);
            }
        }
        else
        {
            lbl_advance_id.Text = "1";
            lbl_advance_id.Text = "A0000" +  Convert.ToString(lbl_advance_id.Text);
        }

        readiddr.Close();

    }

    private void GenerateId()
    {
        SqlDataReader readiddr = mst.Select_Operation("SELECT top 1 id as id FROM mstcustomer ORDER BY id DESC");
        if (readiddr.Read())
        {
            if (readiddr["id"] == DBNull.Value)
            {
                lbl_auto_id.Text = "1";
                lbl_auto_id.Text = "V0000" +  Convert.ToString(lbl_auto_id.Text);
            }
            else
            {
                lbl_auto_id.Text = readiddr["id"].ToString();
                lbl_auto_id.Text = Convert.ToString(Convert.ToInt32(lbl_auto_id.Text) + 1);
                lbl_auto_id.Text = "V0000" +  Convert.ToString(lbl_auto_id.Text);
            }
        }
        else
        {
            lbl_auto_id.Text = "1";
            lbl_auto_id.Text = "V0000" +  Convert.ToString(lbl_auto_id.Text);
        }

        readiddr.Close();

    }

    protected void dblprefrence_SelectedIndexChanged(object sender, EventArgs e)
    {
        SqlDataReader getData = mst.Select_Operation("Select * from room Where id='" + dblroom.SelectedValue + "' ");
        if (getData.Read())
        {
            if (dblprefrence.SelectedValue == "Single")
            {
                txtrate.Text = getData["single_bed"].ToString();
            }
            else if (dblprefrence.SelectedValue == "Double")
            {
                txtrate.Text = getData["double_bed"].ToString();
            }
            else if (dblprefrence.SelectedValue == "Triple")
            {
                txtrate.Text = getData["triple_bed"].ToString();
            }
        }
        getData.Close();
    }

    protected void txtnight_TextChanged(object sender, EventArgs e)
    {
        double night = Convert.ToDouble(txtnight.Text);
        double rate = Convert.ToDouble(txtrate.Text);
        double dis = 0.00;
        if (txtdis.Text == "")
        {
            dis = 0.00;
        }
        else
        {
            dis = Convert.ToDouble(txtdis.Text);
        }
        

        double total = (night * rate)-(dis * night);


        
        txtnetrate.Text = total.ToString();
        txtotal.Text = total.ToString();

    }

    protected void txtdis_TextChanged(object sender, EventArgs e)
    {
        double rate = Convert.ToDouble(txtrate.Text);
        double dis = Convert.ToDouble(txtdis.Text);
        double ngt = Convert.ToDouble(txtnight.Text);

        double total =  (rate - dis)*ngt;
        txtnetrate.Text = total.ToString();
        txtotal.Text = total.ToString();
    }

    protected void rptbinddata_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }

    protected void rptbinddata_ItemCommand(object source, RepeaterCommandEventArgs e)
    {

    }

    protected void rptbindresrv_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }

    protected void rptbindresrv_ItemCommand(object source, RepeaterCommandEventArgs e)
    {

    }

    protected void txtrate_TextChanged(object sender, EventArgs e)
    {
        double rate = Convert.ToDouble(txtrate.Text);
        
        double ngt = Convert.ToDouble(txtnight.Text);

        double total = rate * ngt;
        txtnetrate.Text = total.ToString();
        txtotal.Text = total.ToString();
    }

}