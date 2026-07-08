using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_print_bill90 : System.Web.UI.Page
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
            BindData();

            SqlDataReader getData = mst.Select_Operation("select max(b.cust_name)cust_name,max(b.mobileno)mobileno,max(a.payment_mode)payment_mode,sum(cast(a.advance_amount as float))advance_amount,max(a.advance_date)advance_date,max(c.room)roomno,max(d.cgst)cgst,max(d.sgst)sgst,max(d.basic_value)basic_value from roomadvance a left join mstcustomer as b on a.custsno=b.sno left join room as c on a.roomno=c.id left join masterbill as d on a.custsno=d.v_sno where a.custsno='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                total.Text = getData["advance_amount"].ToString();
                basic_value.Text = getData["basic_value"].ToString();
                cgst.Text = getData["cgst"].ToString();
                sgst.Text = getData["sgst"].ToString();
            }
            getData.Close();

        }
    }

    private void BindData()
    {
        string lblquery = "select max(b.cust_name)cust_name,max(b.mobileno)mobileno,max(a.payment_mode)payment_mode,sum(cast(a.advance_amount as float))advance_amount,max(a.advance_date)advance_date,max(c.room)roomno from roomadvance a left join mstcustomer as b on a.custsno=b.sno left join room as c on a.roomno=c.id where a.custsno='" + Request.QueryString[0] + "'";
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

}