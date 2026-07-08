using System;
using System.Activities.Expressions;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public class Master
{
    public SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public Master()
    {
        
    }

    Encrypt enc = new Encrypt()
;    public string generateId(string fieldName,string query)
    {
        string generatedId = "";

        SqlDataReader get_data = Select_Operation(query);
        if (get_data.Read())
        {
            if (get_data[fieldName] == DBNull.Value)
            {
                generatedId = "1";
            }
            else
            {
                generatedId = Convert.ToString(Convert.ToInt32(get_data[fieldName].ToString()) + 1);
            }
        }
        else
        {
            generatedId = "1";
        }

        get_data.Close();


        return generatedId;
    }

    public int Update_Change_Password(string backend_password,string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_backend Set backend_password=@backend_password Where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@backend_password", SqlDbType.NVarChar).Value = backend_password;
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public decimal Sum_data(string query)
    {
        con.Close();
        con.Open();
        decimal count_data = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;

            count_data = Convert.ToDecimal(cmd.ExecuteScalar());
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (count_data);
    }

    public DataTable GetData(string query)
    {
        DataTable dt = new DataTable();
        string constr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            using (SqlCommand cmd = new SqlCommand(query))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter())
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;
                    sda.SelectCommand = cmd;
                    sda.Fill(dt);
                    cmd.Dispose();
                }
            }
            con.Close();
            return dt;

           
        }
    }

    public SqlDataReader Delete_Operation(string query)
    {
        SqlCommand cmd = new SqlCommand();
        SqlDataReader reader = null;
        try
        {
            con.Close();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (reader);
    }

    public int Count_data(string query)
    {
        con.Close();
        con.Open();
        int data = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            data = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (data);
    }

    public SqlDataReader Select_Operation(string query)
    {
       
        SqlCommand cmd = new SqlCommand();
        SqlDataReader reader = null;
        try
        {
            con.Close();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (reader);
    }

    public void BindDropDownNone(DropDownList dbl_list, string valueField, string textField, string query)
    {
        dbl_list.Items.Clear();
        dbl_list.Items.Add(new ListItem("None", ""));
        dbl_list.AppendDataBoundItems = true;

        String strConnString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        String strQuery = query;
        SqlConnection con = new SqlConnection(strConnString);
        SqlCommand cmd = new SqlCommand();
        cmd.CommandType = CommandType.Text;
        cmd.CommandText = strQuery;
        cmd.Connection = con;

        try
        {
            con.Open();

            dbl_list.DataSource = cmd.ExecuteReader();
            dbl_list.DataTextField = textField;
            dbl_list.DataValueField = valueField;
            dbl_list.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            con.Close();
            con.Dispose();
        }
    }

    public void BindDropDown(DropDownList dbl_list, string valueField, string textField, string query)
    {
        dbl_list.Items.Clear();
        dbl_list.Items.Add(new ListItem("Please Select", ""));
        dbl_list.AppendDataBoundItems = true;

        String strConnString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        String strQuery = query;
        SqlConnection con = new SqlConnection(strConnString);
        SqlCommand cmd = new SqlCommand();
        cmd.CommandType = CommandType.Text;
        cmd.CommandText = strQuery;
        cmd.Connection = con;

        try
        {
            con.Open();

            dbl_list.DataSource = cmd.ExecuteReader();
            dbl_list.DataTextField = textField;
            dbl_list.DataValueField = valueField;
            dbl_list.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            con.Close();
            con.Dispose();
        }
    }

    public void BindDropDownAll(DropDownList dbl_list, string valueField, string textField, string query)
    {
        dbl_list.Items.Clear();
        dbl_list.Items.Add(new ListItem("All", ""));
        dbl_list.AppendDataBoundItems = true;

        String strConnString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        String strQuery = query;
        SqlConnection con = new SqlConnection(strConnString);
        SqlCommand cmd = new SqlCommand();
        cmd.CommandType = CommandType.Text;
        cmd.CommandText = strQuery;
        cmd.Connection = con;

        try
        {
            con.Open();

            dbl_list.DataSource = cmd.ExecuteReader();
            dbl_list.DataTextField = textField;
            dbl_list.DataValueField = valueField;
            dbl_list.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            con.Close();
            con.Dispose();
        }
    }

    public void PopulateGridview(string query, GridView grd_list)
    {
        DataTable dtbl = new DataTable();
        con.Close();
        con.Open();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = query;
        cmd.Connection = con;
        SqlDataAdapter sqlDa = new SqlDataAdapter(cmd);
        //  cmd.Parameters.AddWithValue("@search", txt_search.Text.Trim());
        sqlDa.Fill(dtbl);
        if (dtbl.Rows.Count > 0)
        {
            grd_list.DataSource = dtbl;
            grd_list.DataBind();
        }
        else
        {
            dtbl.Rows.Add(dtbl.NewRow());
            grd_list.DataSource = dtbl;
            grd_list.DataBind();

            grd_list.Rows[0].Cells.Clear();
            grd_list.Rows[0].Cells.Add(new TableCell());
            grd_list.Rows[0].Cells[0].ColumnSpan = dtbl.Columns.Count;
            grd_list.Rows[0].Cells[0].Text = "No Data Found ..!";
            grd_list.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
        }

        con.Close();

    }

    public void Bind_Checkbox(CheckBoxList chklist,string valueField, string textField,string query)
    {
        DataSet ds = new DataSet();
        SqlDataAdapter adp = new SqlDataAdapter(query, con);
        adp.Fill(ds);
        chklist.DataSource = ds;
        chklist.DataTextField = textField;
        chklist.DataValueField = valueField;
        chklist.DataBind();
        con.Close();
    }

    public int Insert_Enquiry(string name,string mobileno,string email,string message,string date)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_enquiry(enquiry_name,enquiry_email,enquiry_contact,enquiry_message,enquiry_create_date) values (@enquiry_name,@enquiry_email,@enquiry_contact,@enquiry_message,@enquiry_create_date) ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@enquiry_name", SqlDbType.NVarChar).Value = name;
            cmd.Parameters.AddWithValue("@enquiry_email", email);
            cmd.Parameters.AddWithValue("@enquiry_contact", mobileno);
            cmd.Parameters.AddWithValue("@enquiry_message", SqlDbType.NVarChar).Value = message;
            cmd.Parameters.AddWithValue("@enquiry_create_date", date);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }


    public int Add_Staff(string name, string email, string password, string mobileno, string address)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into staff(name,email,mobileno,password,address) values (@name,@email,@mobileno,@password,@address) ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            cmd.Parameters.AddWithValue("@address", address);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();


        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_FirmDetails(string id, string firm_Name, string firm_mobileno, string firm_email, string firm_gstino, string firm_address)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update firm_details set firm_Name=@firm_Name,firm_email=@firm_email,firm_mobileno=@firm_mobileno,firm_gstino=@firm_gstino,firm_address=@firm_address where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@firm_Name", firm_Name);
            cmd.Parameters.AddWithValue("@firm_email", firm_email);
            cmd.Parameters.AddWithValue("@firm_mobileno", firm_mobileno);
            cmd.Parameters.AddWithValue("@firm_gstino", firm_gstino);
            cmd.Parameters.AddWithValue("@firm_address", firm_address);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Staff(string name, string email, string password, string mobileno, string address, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update staff set name=@name,email=@email,mobileno=@mobileno,password=@password,address=@address where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@id", id);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Role(string role)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into role(role) values (@role) ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@role", role);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Role(string role,string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update role set role=@role where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Assign_Role(string role_id, string role_name, string staff_id, string staff_name)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into role_assign(role_id,role_name,staff_id,staff_name) values (@role_id,@role_name,@staff_id,@staff_name) ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@role_id", role_id);
            cmd.Parameters.AddWithValue("@role_name", role_name);
            cmd.Parameters.AddWithValue("@staff_id", staff_id);
            cmd.Parameters.AddWithValue("@staff_name", staff_name);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Assign_Role(string id,string role_id, string role_name, string staff_id, string staff_name)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update role_assign set role_id=@role_id,role_name=@role_name,staff_id=@staff_id,staff_name=@staff_name where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@role_id", role_id);
            cmd.Parameters.AddWithValue("@role_name", role_name);
            cmd.Parameters.AddWithValue("@staff_id", staff_id);
            cmd.Parameters.AddWithValue("@staff_name", staff_name);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Waiter(string name, string aadharno, string mobileno, string address)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into waiter(name,aadharno,mobileno,address) values (@name,@aadharno,@mobileno,@address) ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@aadharno", aadharno);
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            cmd.Parameters.AddWithValue("@address", address);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Waiter(string id,string name, string aadharno, string mobileno, string address)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update waiter set name=@name,aadharno=@aadharno,mobileno=@mobileno,address=@address where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@aadharno", aadharno);
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            cmd.Parameters.AddWithValue("@address", address);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Food(string name, string rate, string cgst, string sgst, string taxble, string qty)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into food_item(name,rate,cgst,sgst,taxble,qty) values (@name,@rate,@cgst,@sgst,@taxble,@qty)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@rate", rate);
            cmd.Parameters.AddWithValue("@cgst", cgst);
            cmd.Parameters.AddWithValue("@sgst", sgst);
            cmd.Parameters.AddWithValue("@taxble", taxble);
            cmd.Parameters.AddWithValue("@qty", qty);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    
    public int Edit_Food(string id,string name, string rate, string cgst, string sgst, string taxble, string qty)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update food_item set name=@name,rate=@rate,cgst=@cgst,sgst=@sgst,taxble=@taxble,qty=@qty where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@rate", rate);
            cmd.Parameters.AddWithValue("@cgst", cgst);
            cmd.Parameters.AddWithValue("@sgst", sgst);
            cmd.Parameters.AddWithValue("@taxble", taxble);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Table(string tableno)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into tableno(tableno) values (@tableno)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@tableno", tableno);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Table(string id,string tableno)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update tableno set tableno=@tableno where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@tableno", tableno);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Room_Type(string room_type, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update room_type set room_type=@room_type where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@room_type", room_type);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Room_Type(string room_type)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into room_type(room_type) values (@room_type)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@room_type", room_type);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Room(string room_type_id, string room_type, string room, string single_bed, string double_bed, string triple_bed)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into room(triple_bed,room_type_id,room_type,room,single_bed,double_bed) values (@triple_bed,@room_type_id,@room_type,@room,@single_bed,@double_bed)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@room_type_id", room_type_id);
            cmd.Parameters.AddWithValue("@room_type", room_type);
            cmd.Parameters.AddWithValue("@room", room);
            cmd.Parameters.AddWithValue("@single_bed", single_bed);
            cmd.Parameters.AddWithValue("@double_bed", double_bed);
            cmd.Parameters.AddWithValue("@triple_bed", triple_bed);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Room(string id,string room_type_id, string room_type, string room, string single_bed, string double_bed, string triple_bed)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update room set room_type_id=@room_type_id,room_type=@room_type,room=@room,single_bed=@single_bed,double_bed=@double_bed,triple_bed=@triple_bed where id=@id";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@room_type_id", room_type_id);
            cmd.Parameters.AddWithValue("@room_type", room_type);
            cmd.Parameters.AddWithValue("@room", room);
            cmd.Parameters.AddWithValue("@single_bed", single_bed);
            cmd.Parameters.AddWithValue("@double_bed", double_bed);
            cmd.Parameters.AddWithValue("@triple_bed", triple_bed);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_GST(string gst, string sgst, string cgst, string igst)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into gst(gst,sgst,cgst,igst) values (@gst,@sgst,@cgst,@igst)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@gst", gst);
            cmd.Parameters.AddWithValue("@sgst", sgst);
            cmd.Parameters.AddWithValue("@cgst", cgst);
            cmd.Parameters.AddWithValue("@igst", igst);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_GST(string id, string gst, string sgst, string cgst, string igst)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update gst set gst=@gst,sgst=@sgst,cgst=@cgst,igst=@igst where id=@id";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@gst", gst);
            cmd.Parameters.AddWithValue("@sgst", sgst);
            cmd.Parameters.AddWithValue("@cgst", cgst);
            cmd.Parameters.AddWithValue("@igst", igst);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Policy(string checkout_time, string grace_hour, string type)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into policy(checkout_time,grace_hour,type) values (@checkout_time,@grace_hour,@type)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@checkout_time", checkout_time);
            cmd.Parameters.AddWithValue("@grace_hour", grace_hour);
            cmd.Parameters.AddWithValue("@type", type);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Policy(string id,string checkout_time, string grace_hour, string type)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update policy set checkout_time=@checkout_time,grace_hour=@grace_hour,type=@type where id=@id";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@checkout_time", checkout_time);
            cmd.Parameters.AddWithValue("@grace_hour", grace_hour);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    
    public int Add_GST_Slab(string start_time, string end_time, string gst)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into gst_slab(start_time,end_time,gst) values (@start_time,@end_time,@gst)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@start_time", start_time);
            cmd.Parameters.AddWithValue("@end_time", end_time);
            cmd.Parameters.AddWithValue("@gst", gst);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_GST_Slab(string id,string start_time, string end_time, string gst)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update gst_slab set start_time=@start_time,end_time=@end_time,gst=@gst where id=@id";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@start_time", start_time);
            cmd.Parameters.AddWithValue("@end_time", end_time);
            cmd.Parameters.AddWithValue("@gst", gst);
            cmd.Parameters.AddWithValue("@id", id);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_KOT(string billno, string kotno, string date, string tableno_id, string tableno, string waiter_id, string waiter, string total)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into kot(billno,kotno,date,tableno_id,tableno,waiter_id,waiter,total,flag) values (@billno,@kotno,@date,@tableno_id,@tableno,@waiter_id,@waiter,@total,@flag)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@billno", billno);
            cmd.Parameters.AddWithValue("@kotno", kotno);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.Parameters.AddWithValue("@tableno_id", tableno_id);
            cmd.Parameters.AddWithValue("@tableno", tableno);
            cmd.Parameters.AddWithValue("@waiter_id", waiter_id);
            cmd.Parameters.AddWithValue("@waiter", waiter);
            cmd.Parameters.AddWithValue("@total", total);
            cmd.Parameters.AddWithValue("@flag", "K");
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_KOT_Item(string billno, string kotno, string item_id, string item_name, string qty, string rate, string amount)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into kot_tr(flag,billno,kotno,item_id,item_name,qty,rate,amount) values (@flag,@billno,@kotno,@item_id,@item_name,@qty,@rate,@amount)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@billno", billno);
            cmd.Parameters.AddWithValue("@kotno", kotno);
            cmd.Parameters.AddWithValue("@item_id", item_id);
            cmd.Parameters.AddWithValue("@item_name", item_name);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@rate", rate);
            cmd.Parameters.AddWithValue("@amount", amount);
            cmd.Parameters.AddWithValue("@flag", "K");
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Bill(string kotno)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update kot_tr set flag='P' where kotno=@kotno";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@kotno", kotno);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }
    public int Add_Bill1(string kotno)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update kot set flag='P' where kotno=@kotno";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@kotno", kotno);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Customer(string sno, string arrival_date, string arrival_time, string night, string cust_name, string mobileno, string payment_mode, string no_of_person, string checkout)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into mstcustomer (sno,arrival_date,arrival_time,night,cust_name,mobileno,payment_mode,no_of_person,checkout) values (@sno,@arrival_date,@arrival_time,@night,@cust_name,@mobileno,@payment_mode,@no_of_person,@checkout)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@sno", sno);
            cmd.Parameters.AddWithValue("@arrival_date", arrival_date);
            cmd.Parameters.AddWithValue("@arrival_time", arrival_time);
            cmd.Parameters.AddWithValue("@night", night);
            cmd.Parameters.AddWithValue("@cust_name", cust_name);
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            cmd.Parameters.AddWithValue("@payment_mode", payment_mode);
            cmd.Parameters.AddWithValue("@no_of_person", no_of_person);
            cmd.Parameters.AddWithValue("@checkout", checkout);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_RoomAdvance(string sno, string custsno, string advance_date, string roomno, string advance_amount, string payment_mode)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into roomadvance(sno,custsno,roomno,advance_date,advance_amount,payment_mode) values (@sno,@custsno,@roomno,@advance_date,@advance_amount,@payment_mode)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@sno", sno);
            cmd.Parameters.AddWithValue("@roomno", roomno);
            cmd.Parameters.AddWithValue("@custsno", custsno);
            cmd.Parameters.AddWithValue("@advance_date", advance_date);
            cmd.Parameters.AddWithValue("@advance_amount", advance_amount);
            cmd.Parameters.AddWithValue("@payment_mode", payment_mode);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_RoomBooking(string sno, string room_id, string roomno, string room_type, string room_rate, string discount, string total)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into roombooking (sno,room_id,roomno,room_type,room_rate,discount,total) values (@sno,@room_id,@roomno,@room_type,@room_rate,@discount,@total)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@sno", sno);
            cmd.Parameters.AddWithValue("@room_id", room_id);
            cmd.Parameters.AddWithValue("@roomno", roomno);
            cmd.Parameters.AddWithValue("@room_type", room_type);
            cmd.Parameters.AddWithValue("@room_rate", room_rate);
            cmd.Parameters.AddWithValue("@discount", discount);
            cmd.Parameters.AddWithValue("@total", total);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Advance(string sno, string custsno, string roomno, string advance_date, string advance_amount, string payment_mode)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into roomadvance(sno,custsno,roomno,advance_date,advance_amount,payment_mode) values (@sno,@custsno,@roomno,@advance_date,@advance_amount,@payment_mode)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@sno", sno);
            cmd.Parameters.AddWithValue("@roomno", roomno);
            cmd.Parameters.AddWithValue("@custsno", custsno);
            cmd.Parameters.AddWithValue("@advance_date", advance_date);
            cmd.Parameters.AddWithValue("@advance_amount", advance_amount);
            cmd.Parameters.AddWithValue("@payment_mode", payment_mode);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_FinalBill(string basic_value, string gstino, string billno, string bill_date, string v_sno, string gst, string cgst, string sgst, string days, string grand_total, string restona_bill)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into masterbill(refund_amount,basic_value,gstino,billno,bill_date,v_sno,gst,cgst,sgst,days,grand_total,restona_bill) values (@refund_amount,@basic_value,@gstino,@billno,@bill_date,@v_sno,@gst,@cgst,@sgst,@days,@grand_total,@restona_bill)";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@restona_bill", restona_bill);
            cmd.Parameters.AddWithValue("@basic_value", basic_value);
            cmd.Parameters.AddWithValue("@gstino", gstino);
            cmd.Parameters.AddWithValue("@billno", billno);
            cmd.Parameters.AddWithValue("@bill_date", bill_date);
            cmd.Parameters.AddWithValue("@v_sno", v_sno);
            cmd.Parameters.AddWithValue("@gst", gst);
            cmd.Parameters.AddWithValue("@cgst", cgst);
            cmd.Parameters.AddWithValue("@sgst", sgst);
            cmd.Parameters.AddWithValue("@days", days);
            cmd.Parameters.AddWithValue("@grand_total", grand_total);
            cmd.Parameters.AddWithValue("@refund_amount", "0.00");
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Checkout_FinalBill(string sno, string departure_date, string departure_time, string night, string checkout, string gst, string grace, string exit_date)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update mstcustomer set departure_date=@departure_date,departure_time=@departure_time,night=@night,checkout=@checkout,gst=@gst,grace=@grace,exit_date=@exit_date where sno=@sno";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@departure_date", departure_date);
            cmd.Parameters.AddWithValue("@departure_time", departure_time);
            cmd.Parameters.AddWithValue("@night", night);
            cmd.Parameters.AddWithValue("@gst", gst);
            cmd.Parameters.AddWithValue("@checkout", checkout);
            cmd.Parameters.AddWithValue("@grace", grace);
            cmd.Parameters.AddWithValue("@exit_date", exit_date);
            cmd.Parameters.AddWithValue("@sno", sno);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Visiter(string sno, string cust_name, string mobileno, string arrival_time, string arrival_date, string departure_date, string departure_time, string night, string no_of_person, string no_adult, string no_child, string no_female, string no_male, string age, string gender, string email, string aadhar, string pan, string came_from, string going_to, string address_line1, string address_line2)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update mstcustomer set address_line2=@address_line2,address_line1=@address_line1,going_to=@going_to,came_from=@came_from,pan=@pan,aadhar=@aadhar,email=@email,age=@age,gender=@gender,no_male=@no_male,arrival_date=@arrival_date,arrival_time=@arrival_time,mobileno=@mobileno,cust_name=@cust_name,departure_date=@departure_date,departure_time=@departure_time,night=@night,no_of_person=@no_of_person,no_adult=@no_adult,no_child=@no_child,no_female=@no_female where id=@id";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@aadhar", aadhar);
            cmd.Parameters.AddWithValue("@pan", pan);
            cmd.Parameters.AddWithValue("@came_from", came_from);
            cmd.Parameters.AddWithValue("@going_to", going_to);
            cmd.Parameters.AddWithValue("@address_line1", address_line1);
            cmd.Parameters.AddWithValue("@address_line2", address_line2);
            cmd.Parameters.AddWithValue("@departure_date", departure_date);
            cmd.Parameters.AddWithValue("@departure_time", departure_time);
            cmd.Parameters.AddWithValue("@night", night);
            cmd.Parameters.AddWithValue("@cust_name", cust_name);
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            cmd.Parameters.AddWithValue("@arrival_time", arrival_time);
            cmd.Parameters.AddWithValue("@arrival_date", arrival_date);
            cmd.Parameters.AddWithValue("@id", sno);
            cmd.Parameters.AddWithValue("@no_of_person", no_of_person);
            cmd.Parameters.AddWithValue("@no_adult", no_adult);
            cmd.Parameters.AddWithValue("@no_child", no_child);
            cmd.Parameters.AddWithValue("@no_female", no_female);
            cmd.Parameters.AddWithValue("@no_male", no_male);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@email", email);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Refund(string visiter_id, string amount)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd1 = new SqlCommand();
            cmd1.Connection = con;
            cmd1.CommandText = "insert into refund(visiter_id,amount) values (@visiter_id,@amount)";
            cmd1.CommandType = CommandType.Text;
            cmd1.Parameters.AddWithValue("@visiter_id", visiter_id);
            cmd1.Parameters.AddWithValue("@amount", amount);
            SqlDataReader sdr1 = cmd1.ExecuteReader();
            sdr1.Close();
            con.Close();

            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update masterbill set refund_amount=@refund_amount where v_sno=@v_sno";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@v_sno", visiter_id);
            cmd.Parameters.AddWithValue("@refund_amount", amount);
            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();

        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }


}