using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class auth_dashboard : System.Web.UI.Page
{
    Master mst = new Master();
    public SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public enum MessageType { Success, Error, Info, Warning };
    protected void ShowMessage(string Message, MessageType type)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), System.Guid.NewGuid().ToString(), "ShowMessage('" + Message + "','" + type + "');", true);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
            GetData();

            rptbinddata.DataSource = mst.GetData("SELECT a.tableno,isnull(cast(b.total as float),0)total FROM tableno a left join kot as b on a.tableno=b.tableno and b.flag='K' order by a.id asc");
            rptbinddata.DataBind();

            rptbindresrv.DataSource = mst.GetData("select max(a.room)room from room a left join roomadvance as b on a.id=b.roomno left join mstcustomer as c on b.custsno=c.sno and c.checkout='NO' where c.checkout='NO' group by a.room");
            rptbindresrv.DataBind();

            Repeater1.DataSource = mst.GetData("select max(a.room)room,max(b.sno)sno,max(b.custsno)custsno,max(b.roomno)roomno,max(b.advance_date),max(b.advance_amount)advance_amount,max(b.payment_mode)payment_mode,max(isnull(c.checkout,'YES'))checkout from room a left join roomadvance as b on a.id=b.roomno left join mstcustomer as c on b.custsno=c.sno and c.checkout='NO' where c.checkout is null group by a.room");
            Repeater1.DataBind();

            string lblquery1 = "select a.sno,a.cust_name,a.night,b.roomno,b.room_type,b.room_rate,b.discount,b.total as net_total,(cast(night as int)*cast(room_rate as float))total,(select sum(cast(advance_amount as float)) from roomadvance where custsno=a.sno)advance from mstcustomer a left join roombooking as b on a.sno=b.sno where a.checkout='NO'";
            mst.PopulateGridview(lblquery1, GridView1);

            string lblquery = "select a.sno,a.cust_name,a.night,b.roomno,b.room_type,b.room_rate,b.discount,b.total as net_total,(cast(night as int)*cast(room_rate as float))total,(select sum(cast(advance_amount as float)) from roomadvance where custsno=a.sno)advance from mstcustomer a left join roombooking as b on a.sno=b.sno where a.checkout='NO' and (select sum(cast(advance_amount as float)) from roomadvance where custsno=a.sno)=0";
            mst.PopulateGridview(lblquery, GridView2);

        }
    }

    private void BindData()
    {
        string lblquery = "Select * from kot where flag='K' Order by id desc ";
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

    private void GetData()
    {
        lbltotalcollection.Text = Convert.ToString(mst.Count_data("select isnull(sum(cast(total as float)),0) from kot where flag='P'"));

        lblrestaurent.Text = Convert.ToString(mst.Count_data("select isnull(sum(cast(total as float)),0) from kot where flag='P'"));

        lbltotalbill.Text = Convert.ToString(mst.Count_data("select isnull(count(*),0) from kot where flag='P'"));

        //lbllodging.Text = Convert.ToString(mst.Count_data("Select count(*) from items_model"));

    }

    protected void rptbinddata_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }

    protected void rptbinddata_ItemCommand(object source, RepeaterCommandEventArgs e)
    {

    }

    protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }

    protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
    {

    }

    protected void rptbindresrv_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }

    protected void rptbindresrv_ItemCommand(object source, RepeaterCommandEventArgs e)
    {

    }

}