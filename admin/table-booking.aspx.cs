using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_table_booking : System.Web.UI.Page
{
    public SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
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
            mst.BindDropDown(dbltable, "id", "tableno", "select * from tableno");
            mst.BindDropDown(dblwaiter, "id", "name", "select * from waiter");
            
            SetInitialRow();
        }
    }

    protected void btnsave_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (txtdate.Text.Length > 0 && txtbillno.Text.Length > 0 && txtkotno.Text.Length > 0 && txtotal.Text.Length > 0 && dbltable.SelectedItem.Text != "Please Select" && dblwaiter.SelectedItem.Text != "Please Select")
            {
                int saveData = mst.Add_KOT(txtbillno.Text, txtkotno.Text, txtdate.Text, dbltable.SelectedValue, dbltable.SelectedItem.Text, dblwaiter.SelectedValue,dblwaiter.SelectedItem.Text,txtotal.Text);

                foreach (GridViewRow row in Gridview1.Rows)
                {
                    DropDownList ddlitem = (DropDownList)row.FindControl("dblitem");
                    TextBox rate = (TextBox)row.FindControl("txt2");
                    TextBox qty = (TextBox)row.FindControl("txt3");
                    TextBox amt = (TextBox)row.FindControl("txt4");
                    
                    if(ddlitem.SelectedItem.Text== "Please select")
                    {

                    }
                    else
                    {
                        int saveData1 = mst.Add_KOT_Item(txtbillno.Text, txtkotno.Text, ddlitem.SelectedValue, ddlitem.SelectedItem.Text, qty.Text, rate.Text, amt.Text);
                    }

                }

                if (saveData > 0)
                {
                    ShowMessage("Data has been saved.", MessageType.Error);
                    Response.Redirect("table-booking.aspx");
                }
            }
            else
            {
                ShowMessage("All * field are required.", MessageType.Success);
            }
        }
        catch (SqlException ex)
        {
            ShowMessage(ex.Message, MessageType.Error);
        }

    }

    protected void txtdate_TextChanged(object sender, EventArgs e)
    {
        KOTGENERATE();
        BILLGENERATE();
    }

    private void BILLGENERATE()
    {
        SqlDataReader readiddr = mst.Select_Operation("SELECT id FROM kot ORDER BY id DESC");
        if (readiddr.Read())
        {
            if (readiddr["id"] == DBNull.Value)
            {
                txtbillno.Text = "1";
                txtbillno.Text = "BILL" + DateTime.Now.Year + DateTime.Now.Month + Convert.ToString(txtbillno.Text);
            }
            else
            {
                txtbillno.Text = readiddr["id"].ToString();
                txtbillno.Text = Convert.ToString(Convert.ToInt32(txtbillno.Text) + 1);
                txtbillno.Text = "BILL" + DateTime.Now.Year + DateTime.Now.Month + Convert.ToString(txtbillno.Text);
            }
        }
        else
        {
            txtbillno.Text = "1";
            txtbillno.Text = "BILL" + DateTime.Now.Year + DateTime.Now.Month + Convert.ToString(txtbillno.Text);
        }

        readiddr.Close();
    }

    private void KOTGENERATE()
    {
        SqlDataReader readiddr = mst.Select_Operation("SELECT id FROM kot ORDER BY id DESC");
        if (readiddr.Read())
        {
            if (readiddr["id"] == DBNull.Value)
            {
                txtkotno.Text = "1";
                txtkotno.Text = "KOT" + DateTime.Now.Year + DateTime.Now.Month + Convert.ToString(txtkotno.Text);
            }
            else
            {
                txtkotno.Text = readiddr["id"].ToString();
                txtkotno.Text = Convert.ToString(Convert.ToInt32(txtkotno.Text) + 1);
                txtkotno.Text = "KOT" + DateTime.Now.Year + DateTime.Now.Month + Convert.ToString(txtkotno.Text);
            }
        }
        else
        {
            txtkotno.Text = "1";
            txtkotno.Text = "KOT" + DateTime.Now.Year + DateTime.Now.Month + Convert.ToString(txtkotno.Text);
        }

        readiddr.Close();
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;
        dt.Columns.Add(new DataColumn("Item", typeof(string)));
        dt.Columns.Add(new DataColumn("Column1", typeof(string)));
        dt.Columns.Add(new DataColumn("Column2", typeof(string)));
        dt.Columns.Add(new DataColumn("Column3", typeof(string)));
        dt.Columns.Add(new DataColumn("Column4", typeof(string)));
        dr = dt.NewRow();
        dr["Item"] = 1;
        dr["Column1"] = string.Empty;
        dr["Column2"] = string.Empty;
        dr["Column3"] = string.Empty;
        dr["Column4"] = string.Empty;
        dt.Rows.Add(dr);
        //Store the DataTable in ViewState  
        ViewState["CurrentTable"] = dt;
        Gridview1.DataSource = dt;
        Gridview1.DataBind();
    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
        double a = 0.0;
        for (int count = 0; count < Gridview1.Rows.Count; count++)
        {
            string amt = ((TextBox)Gridview1.Rows[count].FindControl("txt4")).Text;
            
            if (amt == "")
            {
                
            }
            else
            {
                //a = Convert.ToDouble(amt);
                a += Convert.ToDouble(amt);
            }
            
            txtotal.Text = a.ToString();

        }
    }

    private void AddNewRowToGrid()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                {
                    //extract the TextBox values  
                    DropDownList box1 = (DropDownList)Gridview1.Rows[rowIndex].Cells[1].FindControl("dblitem");
                    TextBox box2 = (TextBox)Gridview1.Rows[rowIndex].Cells[2].FindControl("txt2");
                    TextBox box3 = (TextBox)Gridview1.Rows[rowIndex].Cells[3].FindControl("txt3");
                    TextBox box4 = (TextBox)Gridview1.Rows[rowIndex].Cells[4].FindControl("txt4");
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["Item"] = i + 1;
                    dtCurrentTable.Rows[i - 1]["Column1"] = box1.Text;
                    dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                    dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                    dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                    rowIndex++;
                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
                Gridview1.DataSource = dtCurrentTable;
                Gridview1.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }
        //Set Previous Data on Postbacks  
        SetPreviousData();
    }

    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DropDownList box1 = (DropDownList)Gridview1.Rows[rowIndex].Cells[1].FindControl("dblitem");
                    TextBox box2 = (TextBox)Gridview1.Rows[rowIndex].Cells[2].FindControl("txt2");
                    TextBox box3 = (TextBox)Gridview1.Rows[rowIndex].Cells[3].FindControl("txt3");
                    TextBox box4 = (TextBox)Gridview1.Rows[rowIndex].Cells[4].FindControl("txt4");
                    box1.Text = dt.Rows[i]["Column1"].ToString();
                    box2.Text = dt.Rows[i]["Column2"].ToString();
                    box3.Text = dt.Rows[i]["Column3"].ToString();
                    box4.Text = dt.Rows[i]["Column4"].ToString();

                    rowIndex++;
                }
            }
        }
    }

    protected void Gridview1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList dblitem = (e.Row.FindControl("dblitem") as DropDownList);
            dblitem.DataSource = mst.GetData("SELECT * FROM food_item");
            dblitem.DataTextField = "name";
            dblitem.DataValueField = "id";
            dblitem.DataBind();
            dblitem.Items.Insert(0, new ListItem("Please select"));

        }
    }

    protected void dblitem_SelectedIndexChanged(object sender, EventArgs e)
    {

        DropDownList ddl = (DropDownList)sender;
        GridViewRow row = (GridViewRow)ddl.NamingContainer;
        
        TextBox rate = (TextBox)row.FindControl("txt2");
        DropDownList dblitem = (DropDownList)row.FindControl("dblitem");

        con.Open();
        string query_delete_order = "select * from food_item where id='" + dblitem.SelectedValue + "'";
        SqlCommand cmd_delete_order = new SqlCommand(query_delete_order, con);
        SqlDataReader dr_delete_order = cmd_delete_order.ExecuteReader();
        if (dr_delete_order.Read())
        {
            rate.Text = dr_delete_order["rate"].ToString();
        }
        dr_delete_order.Close();
        con.Close();

    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        LinkButton lb = (LinkButton)sender;
        GridViewRow gvRow = (GridViewRow)lb.NamingContainer;
        int rowID = gvRow.RowIndex;
        if (ViewState["CurrentTable"] != null)
        {

            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 1)
            {
                if (gvRow.RowIndex < dt.Rows.Count - 1)
                {
                    //Remove the Selected Row data and reset row number  
                    dt.Rows.Remove(dt.Rows[rowID]);
                    ResetRowID(dt);
                }
            }

            //Store the current data in ViewState for future reference  
            ViewState["CurrentTable"] = dt;

            //Re bind the GridView for the updated data  
            Gridview1.DataSource = dt;
            Gridview1.DataBind();
        }

        //Set Previous Data on Postbacks  
        SetPreviousData();

        double a = 0.0;
        for (int count = 0; count < Gridview1.Rows.Count; count++)
        {
            string amt = ((TextBox)Gridview1.Rows[count].FindControl("txt4")).Text;

            if (amt == "")
            {

            }
            else
            {
                a += Convert.ToDouble(amt);
            }

            txtotal.Text = a.ToString();

        }

    }

    private void ResetRowID(DataTable dt)
    {
        int rowNumber = 1;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                row[0] = rowNumber;
                rowNumber++;
            }
        }
    }

    protected void Gridview1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            LinkButton lb = (LinkButton)e.Row.FindControl("LinkButton1");
            if (lb != null)
            {
                if (dt.Rows.Count > 1)
                {
                    if (e.Row.RowIndex == dt.Rows.Count - 1)
                    {
                        lb.Visible = false;
                    }
                }
                else
                {
                    lb.Visible = false;
                }
            }
        }
    }

    protected void txt3_TextChanged(object sender, EventArgs e)
    {
        TextBox qty = (TextBox)sender;
        GridViewRow row = (GridViewRow)qty.NamingContainer;

        TextBox amt = (TextBox)row.FindControl("txt4");
        TextBox rate = (TextBox)row.FindControl("txt2");

        double r = Convert.ToDouble(rate.Text);
        double a = Convert.ToDouble(qty.Text);
        double total = r * a;
        amt.Text = total.ToString();
        
    }


}