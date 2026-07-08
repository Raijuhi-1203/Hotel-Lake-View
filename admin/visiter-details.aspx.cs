using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_visiter_details : System.Web.UI.Page
{
    Master mst = new Master();
    string sno;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            
            SqlDataReader getData = mst.Select_Operation("Select * from mstcustomer Where id='" + Request.QueryString[0] + "' ");
            if (getData.Read())
            {
                lbl_name.Text = getData["cust_name"].ToString();
                lbl_tanker_no.Text = getData["arrival_date"].ToString();
                lbl_capacity.Text = getData["departure_date"].ToString();
                lbl_atime.Text = getData["arrival_time"].ToString();
                lbl_is_active.Text = "Visiter No. : "+getData["sno"].ToString();
                lbl_dtime.Text = getData["departure_time"].ToString();
                lbl_remark.Text = getData["night"].ToString();
                lbl_adult.Text = getData["no_adult"].ToString();
                //lbl_mob.Text = getData["mobileno"].ToString();
                lbl_mob1.Text = "Mobile No. : " + getData["mobileno"].ToString();
                lbl_mail.Text = getData["email"].ToString();
                //lbl_gender.Text = getData["gender"].ToString();
                lbl_gender1.Text = "Gender : " + getData["gender"].ToString();
                lbl_aadhar.Text = getData["aadhar"].ToString();
                lbl_pan.Text = getData["pan"].ToString();
                lbl_add.Text = getData["address_line1"].ToString() + getData["address_line2"].ToString();
                sno= getData["sno"].ToString();
            }
            getData.Close();
            BindData();
        }
    }

    private void BindData()
    {
        string lblquery = "select a.*,b.room from roomadvance a left join room as b on a.roomno=b.id where custsno='"+ sno + "'";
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