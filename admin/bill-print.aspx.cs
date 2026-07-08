using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_bill_print : System.Web.UI.Page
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

            SqlDataReader getData = mst.Select_Operation("select max(b.cust_name)cust_name,max(b.mobileno)mobileno,max(a.payment_mode)payment_mode,sum(cast(a.advance_amount as float))advance_amount,max(a.advance_date)advance_date,max(c.room)roomno from roomadvance a left join mstcustomer as b on a.custsno=b.sno left join room as c on a.roomno=c.id where a.custsno='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                total.Text = getData["advance_amount"].ToString();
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