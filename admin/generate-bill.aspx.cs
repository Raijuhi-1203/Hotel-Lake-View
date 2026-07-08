using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_generate_bill : System.Web.UI.Page
{
    public enum MessageType { Success, Error, Info, Warning };
    protected void ShowMessage(string Message, MessageType type)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), System.Guid.NewGuid().ToString(), "ShowMessage('" + Message + "','" + type + "');", true);
    }

    Master mst = new Master();
    Encrypt enc = new Encrypt();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            kotno.Text = "KOT no. : " + Request.QueryString[0];
            BindData();

            SqlDataReader getData = mst.Select_Operation("Select * from kot Where kotno='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                lbltotal.Text = getData["total"].ToString()+" Rs.";
            }
            getData.Close();

        }
    }

    private void BindData()
    {
        lblquery.Text = "Select * from kot_tr where kotno='" + Request.QueryString[0] + "' Order by id desc ";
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
        int saveData = mst.Add_Bill(Request.QueryString[0]);
        int saveData1 = mst.Add_Bill1(Request.QueryString[0]);

        if (saveData > 0)
        {
            Response.Redirect("dashboard.aspx");
        }
    }

}