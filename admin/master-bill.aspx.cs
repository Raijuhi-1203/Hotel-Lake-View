using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_master_bill : System.Web.UI.Page
{
    public enum MessageType { Success, Error, Info, Warning };
    protected void ShowToastMessage(string Message, MessageType type)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), System.Guid.NewGuid().ToString(), "ShowToastMessage('" + Message + "','" + type + "');", true);
    }

    Master mst = new Master();
    string rate, discount;

    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            SqlDataReader getData = mst.Select_Operation("select * from mstcustomer a left join roombooking as b on a.sno=b.sno where a.sno='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                txtcustsno.Text = getData["sno"].ToString();
                txtname.Text = getData["cust_name"].ToString();
                txtadate.Text = getData["arrival_date"].ToString();
                txtatime.Text = getData["arrival_time"].ToString();
                txtdpdate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txdptime.Text = DateTime.Now.ToString("HH:mm:ss");
                rate= getData["room_rate"].ToString();
                discount= getData["discount"].ToString();
            }
            getData.Close();
        }
    }

    private void GenerateId()
    {
        SqlDataReader readiddr = mst.Select_Operation("SELECT count(*) as id FROM masterbill ORDER BY id DESC");
        if (readiddr.Read())
        {
            if (readiddr["id"] == DBNull.Value)
            {
                lbl_auto_id.Text = "1";
                lbl_auto_id.Text = "M0000" + DateTime.Now.Month + Convert.ToString(lbl_auto_id.Text);
            }
            else
            {
                lbl_auto_id.Text = readiddr["id"].ToString();
                lbl_auto_id.Text = Convert.ToString(Convert.ToInt32(lbl_auto_id.Text) + 1);
                lbl_auto_id.Text = "M0000" + DateTime.Now.Month + Convert.ToString(lbl_auto_id.Text);
            }
        }
        else
        {
            lbl_auto_id.Text = "1";
            lbl_auto_id.Text = "M0000" + DateTime.Now.Month + Convert.ToString(lbl_auto_id.Text);
        }

        readiddr.Close();

    }

    protected void btnsubmit_ServerClick(object sender, EventArgs e)
    {
        GenerateId();
        if (Convert.ToDouble(txtdue.Text) == 0.0)
        {
            if(txtrestona.Text == "")
            {
                txtrestona.Text = "0";
            }

            int saveData = mst.Add_FinalBill(txtbasic.Text,txtgstino.Text,lbl_auto_id.Text, DateTime.Now.ToString("yyyy-MM-dd"), txtcustsno.Text, "12", txtcgst.Text, txtsgst.Text, txtngt.Text, txtgtotal.Text, txtrestona.Text);
            int saveData1 = mst.Checkout_FinalBill(txtcustsno.Text, txtdpdate.Text, txdptime.Text,txtngt.Text,"YES",dblgst.SelectedValue, dblgrace.SelectedValue, txtdpdate.Text);
            if (saveData > 0)
            {
                ShowToastMessage("Data has been saved.", MessageType.Error);
                //Response.Redirect("dashboard.aspx");
                Response.Redirect("bill-design-new.aspx?ref="+ txtcustsno.Text);
            }
        }
        else
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Payment Due. Please clear payment.')", true);
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        string cdt = DateTime.Now.ToString("yyyy-MM-dd");
        string adt = txtadate.Text;
        string ddt = txtdpdate.Text;

        //DateTime dt = DateTime.Now;
        DateTime dt = Convert.ToDateTime(ddt);
        DateTime dtt = Convert.ToDateTime(adt);
        double no;
        if (dt == dtt)
        {
            no = 1;
        }
        else
        {
            no = (dt - dtt).TotalDays;
        }
        
        
        int day = Convert.ToInt32(no);
        txtngt.Text = day.ToString();

        SqlDataReader getData = mst.Select_Operation("select * from mstcustomer a left join roombooking as b on a.sno=b.sno where a.sno='" + Request.QueryString[0] + "' ");
        if (getData.Read())
        {
            rate = getData["room_rate"].ToString();
            discount = getData["discount"].ToString();
        }
        getData.Close();

        double total = ((Convert.ToDouble(rate) - Convert.ToDouble(discount))*day);
        txtrent.Text = total.ToString();

        if(dblgst.SelectedValue == "YES")
        {
            double nrate = (Convert.ToDouble(rate) - Convert.ToDouble(discount)) / 1.12;
            txtbasic.Text = nrate.ToString("#.##");

            double cgst = 6.0;
            double sgst = 6.0;
            double ccgst = (cgst / 100) * nrate;
            double scgst = (sgst / 100) * nrate;
            txtcgst.Text = ccgst.ToString("#.##");
            txtsgst.Text = scgst.ToString("#.##");
            double gtotal = (nrate + ccgst + scgst)*day;
            txtgtotal.Text = gtotal.ToString();

            SqlDataReader getData1 = mst.Select_Operation("select isnull(sum(cast(advance_amount as float)),0)advance_amount from roomadvance where custsno='" + Request.QueryString[0] + "'");
            if (getData1.Read())
            {
                txtadvance.Text = getData1["advance_amount"].ToString();
            }
            getData1.Close();

            double due = Convert.ToDouble(txtgtotal.Text) - Convert.ToDouble(txtadvance.Text);
            if(due > 0.00)
            {
                txtrefund.Text = Math.Abs(due).ToString();
                txtdue.Text = "0.0";
            }
            else
            {
                txtdue.Text = due.ToString();
            }
            
            
            

        }
        else if(dblgst.SelectedValue == "NO")
        {
            txtcgst.Text = "0.00";
            txtsgst.Text = "0.00";
            txtgtotal.Text = total.ToString();
            txtbasic.Text = total.ToString();
            SqlDataReader getData1 = mst.Select_Operation("select isnull(sum(cast(advance_amount as float)),0)advance_amount from roomadvance where custsno='" + Request.QueryString[0] + "'");
            if (getData1.Read())
            {
                txtadvance.Text = getData1["advance_amount"].ToString();
            }
            getData1.Close();
            double due = total - Convert.ToDouble(txtadvance.Text);
            if (due < 0.00)
            {
                txtrefund.Text = Math.Abs(due).ToString();
                txtdue.Text = "0.0";
            }
            else
            {
                txtdue.Text = due.ToString();
            }
        }

    }

    protected void btnadvance_ServerClick(object sender, EventArgs e)
    {
        Response.Redirect("add-advance.aspx?ref=" + Request.QueryString[0] + "");
    }

    protected void txtrestona_TextChanged(object sender, EventArgs e)
    {
        double gtotal = Convert.ToDouble(txtgtotal.Text);
        double restona = Convert.ToDouble(txtrestona.Text);
        double total = gtotal + restona;
        txtgtotal.Text = total.ToString();
    }

    protected void btnrefund_ServerClick(object sender, EventArgs e)
    {
        Response.Redirect("refund-amount.aspx");
    }
}