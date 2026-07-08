using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_bill_design_new : System.Web.UI.Page
{
    public enum MessageType { Success, Error, Info, Warning };
    protected void ShowMessage(string Message, MessageType type)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), System.Guid.NewGuid().ToString(), "ShowMessage('" + Message + "','" + type + "');", true);
    }

    Master mst = new Master();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            SqlDataReader getData = mst.Select_Operation("select max(d.grand_total)grand_total,max(d.restona_bill)restona_bill,max(b.cust_name)cust_name,max(b.mobileno)mobileno,max(a.payment_mode)payment_mode,sum(cast(a.advance_amount as float))advance_amount,max(a.advance_date)advance_date,max(c.room)roomno,max(d.cgst)cgst,max(d.sgst)sgst,max(d.basic_value)basic_value from roomadvance a left join mstcustomer as b on a.custsno=b.sno left join room as c on a.roomno=c.id left join masterbill as d on a.custsno=d.v_sno where a.custsno='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                total.Text = getData["grand_total"].ToString();
                basic_value.Text = getData["basic_value"].ToString();
                cgst.Text = getData["cgst"].ToString();
                sgst.Text = getData["sgst"].ToString();
                restona.Text = getData["restona_bill"].ToString();
                name.Text = getData["cust_name"].ToString();
                name2.Text = getData["cust_name"].ToString();
            }
            getData.Close();

            SqlDataReader getData1 = mst.Select_Operation("select max(b.no_of_person)no_of_person,max(b.mobileno)mobileno,max(b.address_line1)address_line1,max(b.departure_time)departure_time,max(b.address_line2)address_line2,max(b.sno)sno,max(b.night)night,max(b.arrival_date)arrival_date,max(b.arrival_time)arrival_time,max(b.departure_date)departure_date,max(d.gstino)gstino,max(d.billno)billno from roomadvance a left join mstcustomer as b on a.custsno=b.sno left join masterbill as d on a.custsno=d.v_sno where a.custsno='" + Request.QueryString[0] + "' ");
            if (getData1.Read())
            {
                billno.Text = getData1["billno"].ToString();
                gstin.Text = getData1["gstino"].ToString();
                address.Text = getData1["address_line1"].ToString()+", "+ getData1["address_line2"].ToString();
                vid.Text = getData1["sno"].ToString();
                adate.Text = getData1["arrival_date"].ToString()+", "+ getData1["arrival_time"].ToString();
                dtime.Text = getData1["departure_date"].ToString()+", "+ getData1["departure_time"].ToString();
                nationality.Text = "Indian";
                day.Text = getData1["night"].ToString();
                phone.Text = getData1["mobileno"].ToString();
                person.Text = getData1["no_of_person"].ToString();
                checkout.Text = "YES";
            }
            getData1.Close();

            BindData();
        }
    }

    private void BindData()
    {
        string lblquery = "select a.sno,c.room,a.advance_date,a.advance_amount,a.payment_mode,b.cust_name,b.mobileno from roomadvance a left join mstcustomer as b on a.custsno=b.sno left join room as c on c.id=a.roomno where a.custsno='" + Request.QueryString[0] + "' union all select v_sno as sno,'' as room,bill_date as advance_date,restona_bill as advance_amount,'Cash' as payment_mode,'' as cust_name,'' as mobileno from masterbill where v_sno='"+ Request.QueryString[0] + "'";
        mst.PopulateGridview(lblquery, grdproducts);
    }

    protected void grdproducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdproducts.PageIndex = e.NewPageIndex;
        BindData();
    }


    protected void grdproducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

        }
    }


    protected void btnback_ServerClick(object sender, EventArgs e)
    {
        Response.Redirect("dashboard.aspx");
    }


}