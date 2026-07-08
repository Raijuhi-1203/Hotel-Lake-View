using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_print_bill : System.Web.UI.Page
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
            SqlDataReader getData = mst.Select_Operation("select a.*,b.* from roomadvance a left join mstcustomer as b on a.custsno=b.sno where a.sno='" + Request.QueryString[0] + "'");
            if(getData.Read())
            { 
                total.Text = getData["advance_amount"].ToString();
            }
            getData.Close();
            BindData();
        }
    }

    private void BindData()
    {
        string lblquery = "select a.*,b.*,c.room as rno from roomadvance a left join mstcustomer as b on a.custsno=b.sno left join room as c on a.roomno=c.id where a.sno='" + Request.QueryString[0] + "'";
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