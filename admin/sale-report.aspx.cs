using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_sale_report : System.Web.UI.Page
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
        }
    }

    private void BindData()
    {
        lblquery.Text = "select sum(cast(total as float))total,max(date)date,'0.00' as discount,'0.00' as cgst,'0.00' as sgst,'0.00' as bill_total from kot where flag='P' group by date";
        mst.PopulateGridview(lblquery.Text, grdproducts);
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



    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        lblquery.Text = "select sum(cast(total as float))total,max(date)date,'0.00' as discount,'0.00' as cgst,'0.00' as sgst,'0.00' as bill_total from kot where flag='P' and date between '"+ txtfdt.Text +"' and '"+ txtodt.Text +"'   group by date";
        mst.PopulateGridview(lblquery.Text, grdproducts);
    }


}