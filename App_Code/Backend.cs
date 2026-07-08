using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for Backend
/// </summary>
public class Backend
{
    public SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public Backend()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Add_Firm_Details(string firm_name, string firm_mobile_no_1,string firm_mobile_no_2,string firm_email,string firm_address_1,string firm_address_2,string firm_state_id,string firm_state_name,
        string firm_city_id,string firm_city_name,string firm_pincode,string firm_logo,string firm_gstin,string firm_license,string firm_wp_link,string firm_fb_link,string firm_tw_link,
        string firm_insta_link,string firm_yt_link,string firm_linkedin_link)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Insert into ecommerce_firm_details(firm_name,firm_mobile_no_1,firm_mobile_no_2,firm_email,firm_address_1,firm_address_2,firm_state_id,firm_state_name,firm_city_id,firm_city_name,firm_pincode,firm_logo,firm_gstin,firm_license,firm_wp_link,firm_fb_link,firm_tw_link,firm_insta_link,firm_yt_link,firm_linkedin_link) values (@firm_name,@firm_mobile_no_1,@firm_mobile_no_2,@firm_email,@firm_address_1,@firm_address_2,@firm_state_id,@firm_state_name,@firm_city_id,@firm_city_name,@firm_pincode,@firm_logo,@firm_gstin,@firm_license,@firm_wp_link,@firm_fb_link,@firm_tw_link,@firm_insta_link,@firm_yt_link,@firm_linkedin_link)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@firm_name", SqlDbType.NVarChar).Value = firm_name;
            cmd.Parameters.AddWithValue("@firm_mobile_no_1", SqlDbType.NVarChar).Value = firm_mobile_no_1;
            cmd.Parameters.AddWithValue("@firm_mobile_no_2", SqlDbType.NVarChar).Value = firm_mobile_no_2;
            cmd.Parameters.AddWithValue("@firm_email", SqlDbType.NVarChar).Value = firm_email;
            cmd.Parameters.AddWithValue("@firm_address_1", SqlDbType.NVarChar).Value = firm_address_1;
            cmd.Parameters.AddWithValue("@firm_address_2", SqlDbType.NVarChar).Value = firm_address_2;
            cmd.Parameters.AddWithValue("@firm_state_id", SqlDbType.NVarChar).Value = firm_state_id;
            cmd.Parameters.AddWithValue("@firm_state_name", SqlDbType.NVarChar).Value = firm_state_name;
            cmd.Parameters.AddWithValue("@firm_city_id", SqlDbType.NVarChar).Value = firm_city_id;
            cmd.Parameters.AddWithValue("@firm_city_name", SqlDbType.NVarChar).Value = firm_city_name;
            cmd.Parameters.AddWithValue("@firm_pincode", SqlDbType.NVarChar).Value = firm_pincode;
            cmd.Parameters.AddWithValue("@firm_logo", SqlDbType.NVarChar).Value = firm_logo;
            cmd.Parameters.AddWithValue("@firm_gstin", SqlDbType.NVarChar).Value = firm_gstin;
            cmd.Parameters.AddWithValue("@firm_license", SqlDbType.NVarChar).Value = firm_license;
            cmd.Parameters.AddWithValue("@firm_wp_link", SqlDbType.NVarChar).Value = firm_wp_link;
            cmd.Parameters.AddWithValue("@firm_fb_link", SqlDbType.NVarChar).Value = firm_fb_link;
            cmd.Parameters.AddWithValue("@firm_tw_link", SqlDbType.NVarChar).Value = firm_tw_link;
            cmd.Parameters.AddWithValue("@firm_insta_link", SqlDbType.NVarChar).Value = firm_insta_link;
            cmd.Parameters.AddWithValue("@firm_yt_link", SqlDbType.NVarChar).Value = firm_yt_link;
            cmd.Parameters.AddWithValue("@firm_linkedin_link", SqlDbType.NVarChar).Value = firm_linkedin_link;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }


    public int Edit_Firm_Details(string firm_name, string firm_mobile_no_1, string firm_mobile_no_2, string firm_email, string firm_address_1, string firm_address_2, string firm_state_id, string firm_state_name,
      string firm_city_id, string firm_city_name, string firm_pincode,  string firm_gstin, string firm_license, string firm_wp_link, string firm_fb_link, string firm_tw_link,
      string firm_insta_link, string firm_yt_link, string firm_linkedin_link)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_firm_details Set firm_name=@firm_name,firm_mobile_no_1=@firm_mobile_no_1,firm_mobile_no_2=@firm_mobile_no_2,firm_email=@firm_email,firm_address_1=@firm_address_1,firm_address_2=@firm_address_2,firm_state_id=@firm_state_id,firm_state_name=@firm_state_name,firm_city_id=@firm_city_id,firm_city_name=@firm_city_name,firm_pincode=@firm_pincode,firm_gstin=@firm_gstin,firm_license=@firm_license,firm_wp_link=@firm_wp_link,firm_fb_link=@firm_fb_link,firm_tw_link=@firm_tw_link,firm_insta_link=@firm_insta_link,firm_yt_link=@firm_yt_link,firm_linkedin_link=@firm_linkedin_link";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@firm_name", SqlDbType.NVarChar).Value = firm_name;
            cmd.Parameters.AddWithValue("@firm_mobile_no_1", SqlDbType.NVarChar).Value = firm_mobile_no_1;
            cmd.Parameters.AddWithValue("@firm_mobile_no_2", SqlDbType.NVarChar).Value = firm_mobile_no_2;
            cmd.Parameters.AddWithValue("@firm_email", SqlDbType.NVarChar).Value = firm_email;
            cmd.Parameters.AddWithValue("@firm_address_1", SqlDbType.NVarChar).Value = firm_address_1;
            cmd.Parameters.AddWithValue("@firm_address_2", SqlDbType.NVarChar).Value = firm_address_2;
            cmd.Parameters.AddWithValue("@firm_state_id", SqlDbType.NVarChar).Value = firm_state_id;
            cmd.Parameters.AddWithValue("@firm_state_name", SqlDbType.NVarChar).Value = firm_state_name;
            cmd.Parameters.AddWithValue("@firm_city_id", SqlDbType.NVarChar).Value = firm_city_id;
            cmd.Parameters.AddWithValue("@firm_city_name", SqlDbType.NVarChar).Value = firm_city_name;
            cmd.Parameters.AddWithValue("@firm_pincode", SqlDbType.NVarChar).Value = firm_pincode;
            cmd.Parameters.AddWithValue("@firm_gstin", SqlDbType.NVarChar).Value = firm_gstin;
            cmd.Parameters.AddWithValue("@firm_license", SqlDbType.NVarChar).Value = firm_license;
            cmd.Parameters.AddWithValue("@firm_wp_link", SqlDbType.NVarChar).Value = firm_wp_link;
            cmd.Parameters.AddWithValue("@firm_fb_link", SqlDbType.NVarChar).Value = firm_fb_link;
            cmd.Parameters.AddWithValue("@firm_tw_link", SqlDbType.NVarChar).Value = firm_tw_link;
            cmd.Parameters.AddWithValue("@firm_insta_link", SqlDbType.NVarChar).Value = firm_insta_link;
            cmd.Parameters.AddWithValue("@firm_yt_link", SqlDbType.NVarChar).Value = firm_yt_link;
            cmd.Parameters.AddWithValue("@firm_linkedin_link", SqlDbType.NVarChar).Value = firm_linkedin_link;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }


    public int Update_Firm_Logo(string firm_logo)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_firm_details Set firm_logo=@firm_logo";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@chemist_photo", SqlDbType.NVarChar).Value = firm_logo;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (SqlException ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_State(string txt_state)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Insert into ecommerce_state(state_name) values (@state_name)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@state_name", SqlDbType.NVarChar).Value = txt_state;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }


    // Manage City

    public int Add_City(string state_id, string district_name)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Insert into ecommerce_city(state_id,district_name) values (@state_id,@district_name)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@state_id", SqlDbType.NVarChar).Value = state_id;

            cmd.Parameters.AddWithValue("@district_name", SqlDbType.NVarChar).Value = district_name;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_City(string state_id, string district_name, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_city Set state_id=@state_id,district_name=@district_name Where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@state_id", SqlDbType.NVarChar).Value = state_id;
            cmd.Parameters.AddWithValue("@district_name", SqlDbType.NVarChar).Value = district_name;
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_City_Name(string district_name, string city_name)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_city Set district_name=@district_name Where district_name=@city_name";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@district_name", SqlDbType.NVarChar).Value = district_name;
            cmd.Parameters.AddWithValue("@city_name", SqlDbType.NVarChar).Value = city_name;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }


    // Free Shipping

    public int Add_Free_Shipping(string free_delievry)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_free_delievry(free_delievry) values (@free_delievry)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@free_delievry", free_delievry);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Free_Shipping(string free_delievry)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_free_delievry Set free_delievry=@free_delievry";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@free_delievry", free_delievry);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Offer_Banner(string banner_path, string banner_link, string banner_status)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_banner(banner_path,banner_link,banner_status) values (@banner_path,@banner_link,@banner_status)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@banner_path", SqlDbType.NVarChar).Value = banner_path;
            cmd.Parameters.AddWithValue("@banner_link", SqlDbType.NVarChar).Value = banner_link;
            cmd.Parameters.AddWithValue("@banner_status", SqlDbType.NVarChar).Value = banner_status;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Shipping Charge

    public int Add_Shipping_Charge(string shipping_charge)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_shipping(shipping_charge) values (@shipping_charge)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@shipping_charge", shipping_charge);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Shipping_Charge(string shipping_charge)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_shipping Set shipping_charge=@shipping_charge";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@shipping_charge", shipping_charge);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Minimum Order

    public int Add_Minimum_Order(string minimum_order)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_minimum_order(minimum_order) values (@minimum_order)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@minimum_order", minimum_order);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Minimum_Order(string minimum_order)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_minimum_order Set minimum_order=@minimum_order";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@minimum_order", minimum_order);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // GST

    public int Add_GST(string gst_percentage)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Insert into ecommerce_gst(gst_value) values (@gst_value)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@gst_value", gst_percentage);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Update_GST(string gst_percentage,string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_gst Set  gst_value=@gst_value Where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@gst_value", gst_percentage);
            cmd.Parameters.AddWithValue("@id", id);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

   
    public int Add_Slider(string slider_photo,string slider_link,string slider_mode)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_slider(slider_photo,slider_link,slider_mode) values (@slider_photo,@slider_link,@slider_mode)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@slider_photo", SqlDbType.NVarChar).Value = slider_photo;
            cmd.Parameters.AddWithValue("@slider_link", SqlDbType.NVarChar).Value = slider_link;
            cmd.Parameters.AddWithValue("@slider_mode", SqlDbType.NVarChar).Value = slider_mode;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

 
    public int Update_Product_postion_no(string product_id, string product_postion_no)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_product Set product_postion_no=@product_postion_no  where product_id=@product_id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@product_postion_no", product_postion_no);
            cmd.Parameters.AddWithValue("@product_id", product_id);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // About

    public int Add_about(string about_information)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_about(about_information) values (@about_information)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@about_information", SqlDbType.NVarChar).Value = about_information;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_about(string about_information)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_about Set about_information=@about_information";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@about_information", SqlDbType.NVarChar).Value = about_information;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Terms & Conditions

    public int Add_Terms_Condition(string terms_condition_information)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into term_condition(info) values (@info)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@info", SqlDbType.NVarChar).Value = terms_condition_information;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Terms_Condition(string terms_condition_information)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update term_condition Set  info=@info";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@info", SqlDbType.NVarChar).Value = terms_condition_information;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Privacy Policy

    public int Add_privacy_policy(string privacy_information)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into privacy(info) values (@info)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@info", SqlDbType.NVarChar).Value = privacy_information;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_privacy_policy(string privacy_information)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update privacy Set  info=@info";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@info", SqlDbType.NVarChar).Value = privacy_information;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Cancel Policy

    public int Add_Return_Policy(string return_information)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_return_privacy(return_information) values (@return_information)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@return_information", SqlDbType.NVarChar).Value = return_information;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Return_policy(string return_information)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_return_privacy Set  return_information=@return_information";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@return_information", SqlDbType.NVarChar).Value = return_information;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Faq

    public int Add_Faq(string faq_question, string faq_description)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_faq(faq_question,faq_description) values (@faq_question,@faq_description)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@faq_question", SqlDbType.NVarChar).Value = faq_question;
            cmd.Parameters.AddWithValue("@faq_description", SqlDbType.NVarChar).Value = faq_description;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Faq(string faq_question, string faq_description, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_faq Set faq_question=@faq_question,faq_description=@faq_description where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@faq_question", SqlDbType.NVarChar).Value = faq_question;
            cmd.Parameters.AddWithValue("@faq_description", SqlDbType.NVarChar).Value = faq_description;

            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Unit

    public int Add_Unit(string unit_name)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_unit(unit_name) values (@unit_name)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@unit_name", SqlDbType.NVarChar).Value = unit_name;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Unit(string unit_name, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_unit Set unit_name=@unit_name where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@unit_name", SqlDbType.NVarChar).Value = unit_name;
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;


            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }


  
    // Category > Sub Category > Verticle

    public int Add_Verticle(string category_id, string sub_category_id,string verticle_name,string verticle_status,string display_order,string verticle_title)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_verticle(category_id,sub_category_id,verticle_name,verticle_status,display_order,verticle_title) values (@category_id,@sub_category_id,@verticle_name,@verticle_status,@display_order,@verticle_title)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@category_id", SqlDbType.NVarChar).Value = category_id;
            cmd.Parameters.AddWithValue("@sub_category_id", SqlDbType.NVarChar).Value = sub_category_id;
            cmd.Parameters.AddWithValue("@verticle_name", SqlDbType.NVarChar).Value = verticle_name;
            cmd.Parameters.AddWithValue("@verticle_status", SqlDbType.NVarChar).Value = verticle_status;
            cmd.Parameters.AddWithValue("@display_order", SqlDbType.NVarChar).Value = display_order;
            cmd.Parameters.AddWithValue("@verticle_title", SqlDbType.NVarChar).Value = verticle_title;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Verticle(string category_id, string sub_category_id, string verticle_name, string verticle_status,string verticle_title, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_verticle Set category_id=@category_id,sub_category_id=@sub_category_id,verticle_name=@verticle_name,verticle_status=@verticle_status,verticle_title=@verticle_title where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@category_id", SqlDbType.NVarChar).Value = category_id;
            cmd.Parameters.AddWithValue("@sub_category_id", SqlDbType.NVarChar).Value = sub_category_id;
            cmd.Parameters.AddWithValue("@verticle_name", SqlDbType.NVarChar).Value = verticle_name;
            cmd.Parameters.AddWithValue("@verticle_status", SqlDbType.NVarChar).Value = verticle_status;
            cmd.Parameters.AddWithValue("@verticle_title", SqlDbType.NVarChar).Value = verticle_title;

            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Verticle_Status(string verticle_status, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_verticle Set verticle_status=@verticle_status where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@verticle_status", SqlDbType.NVarChar).Value = verticle_status;
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }


    // Brand

    public int Add_Brand(string brand_name,string display_order)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_brand(brand_name,display_order) values (@brand_name,@display_order)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@brand_name", SqlDbType.NVarChar).Value = brand_name;
            cmd.Parameters.AddWithValue("@display_order", SqlDbType.NVarChar).Value = display_order;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Brand(string brand_name, string display_order,string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_brand Set  brand_name=@brand_name,display_order=@display_order  where id=@id ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@brand_name", SqlDbType.NVarChar).Value = brand_name;
            cmd.Parameters.AddWithValue("@display_order", SqlDbType.NVarChar).Value = display_order;

            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

   
    public int Edit_Category(string main_category_id, string category_name, string category_status,string category_orderno,string category_title, string category_id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update ecommerce_category set main_category_id=@main_category_id,category_name=@category_name,category_status=@category_status,category_orderno=@category_orderno,category_title=@category_title where category_id=@category_id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@main_category_id", SqlDbType.NVarChar).Value = main_category_id;
            cmd.Parameters.AddWithValue("@category_name", SqlDbType.NVarChar).Value = category_name;
            cmd.Parameters.AddWithValue("@category_status", SqlDbType.NVarChar).Value = category_status;
            cmd.Parameters.AddWithValue("@category_orderno", SqlDbType.NVarChar).Value = category_orderno;
            cmd.Parameters.AddWithValue("@category_title", SqlDbType.NVarChar).Value = category_title;

            cmd.Parameters.AddWithValue("@category_id", SqlDbType.NVarChar).Value = category_id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Product_Main_Category_name(string product_parent_category_name, string product_parent_category_id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_product Set  product_parent_category_name=@product_parent_category_name  where product_parent_category_id=@product_parent_category_id ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@product_parent_category_name", SqlDbType.NVarChar).Value = product_parent_category_name;
            cmd.Parameters.AddWithValue("@product_parent_category_id", SqlDbType.NVarChar).Value = product_parent_category_id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Product_Sub_Category_name(string product_sub_category_name, string product_sub_category_id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_product Set product_sub_category_name=@product_sub_category_name  where product_sub_category_id=@product_sub_category_id ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@product_sub_category_name", SqlDbType.NVarChar).Value = product_sub_category_name;
            cmd.Parameters.AddWithValue("@product_sub_category_id", SqlDbType.NVarChar).Value = product_sub_category_id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Product_vertical_name(string verticle_name, string verticle_id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_product Set verticle_name=@verticle_name  where verticle_id=@verticle_id ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@verticle_name", SqlDbType.NVarChar).Value = verticle_name;
            cmd.Parameters.AddWithValue("@verticle_id", SqlDbType.NVarChar).Value = verticle_id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }



    // Coupon 
    public int Add_Coupon(string coupan_code, string coupan_value, string coupan_expiry_date, string coupan_description, string coupan_min_order, string coupan_max_discount)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_coupan(coupan_code,coupan_value,coupan_expiry_date,coupan_description,coupan_min_order,coupan_max_discount) values (@coupan_code,@coupan_value,@coupan_expiry_date,@coupan_description,@coupan_min_order,@coupan_max_discount)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@coupan_code", SqlDbType.NVarChar).Value = coupan_code;
            cmd.Parameters.AddWithValue("@coupan_value", SqlDbType.NVarChar).Value = coupan_value;
            cmd.Parameters.AddWithValue("@coupan_expiry_date", SqlDbType.NVarChar).Value = coupan_expiry_date;
            cmd.Parameters.AddWithValue("@coupan_description", SqlDbType.NVarChar).Value = coupan_description;
            cmd.Parameters.AddWithValue("@coupan_min_order", SqlDbType.NVarChar).Value = coupan_min_order;
            cmd.Parameters.AddWithValue("@coupan_max_discount", SqlDbType.NVarChar).Value = coupan_max_discount;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Coupon(string coupan_code, string coupan_value, string coupan_expiry_date, string coupan_description, string coupan_min_order, string coupan_max_discount, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_coupan Set  coupan_code=@coupan_code,coupan_value=@coupan_value,coupan_expiry_date=@coupan_expiry_date,coupan_description=@coupan_description,coupan_min_order=@coupan_min_order,coupan_max_discount=@coupan_max_discount where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@coupan_code", SqlDbType.NVarChar).Value = coupan_code;
            cmd.Parameters.AddWithValue("@coupan_value", SqlDbType.NVarChar).Value = coupan_value;
            cmd.Parameters.AddWithValue("@coupan_expiry_date", SqlDbType.NVarChar).Value = coupan_expiry_date;
            cmd.Parameters.AddWithValue("@coupan_description", SqlDbType.NVarChar).Value = coupan_description;

            cmd.Parameters.AddWithValue("@coupan_min_order", SqlDbType.NVarChar).Value = coupan_min_order;
            cmd.Parameters.AddWithValue("@coupan_max_discount", SqlDbType.NVarChar).Value = coupan_max_discount;

            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }
    // Payment Mode

    public int Update_Payment_Mode_Status(string mode_status, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_payment_mode Set mode_status=@mode_status where id=@id ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@mode_status", mode_status);
            cmd.Parameters.AddWithValue("@id", id);

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Update_Payment_Api(string api_key, string secret_key,string mode_status, string payment_mode)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_payment_mode Set api_key=@api_key,secret_key=@secret_key,mode_status=@mode_status where payment_mode=@payment_mode ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@api_key", SqlDbType.NVarChar).Value= api_key;
            cmd.Parameters.AddWithValue("@secret_key", SqlDbType.NVarChar).Value = secret_key;
            cmd.Parameters.AddWithValue("@mode_status", SqlDbType.NVarChar).Value = mode_status;
            cmd.Parameters.AddWithValue("@payment_mode", SqlDbType.NVarChar).Value = payment_mode;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // SMS

    public int Add_SMS_Api(string sms_firm, string sms_user_name, string sms_hash, string sms_sender)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_sms(sms_firm,sms_user_name,sms_hash,sms_sender) values (@sms_firm,@sms_user_name,@sms_hash,@sms_sender)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@sms_firm", SqlDbType.NVarChar).Value = sms_firm;
            cmd.Parameters.AddWithValue("@sms_user_name", SqlDbType.NVarChar).Value = sms_user_name;
            cmd.Parameters.AddWithValue("@sms_hash", SqlDbType.NVarChar).Value = sms_hash;
            cmd.Parameters.AddWithValue("@sms_sender", SqlDbType.NVarChar).Value = sms_sender;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Update_SMS_Api(string sms_user_name, string sms_hash, string sms_sender)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_sms Set sms_user_name=@sms_user_name,sms_hash=@sms_hash,sms_sender=@sms_sender ";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@sms_user_name", SqlDbType.NVarChar).Value = sms_user_name;
            cmd.Parameters.AddWithValue("@sms_hash", SqlDbType.NVarChar).Value = sms_hash;
            cmd.Parameters.AddWithValue("@sms_sender", SqlDbType.NVarChar).Value = sms_sender;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Firm Social

    public int Add_Social_Firm(string firm_fb_link, string firm_tw_link, string firm_insta_link,string firm_yt_link,string firm_linkedin_link)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_firm_details(firm_fb_link,firm_tw_link,firm_insta_link,firm_yt_link,firm_linkedin_link) values (@firm_fb_link,@firm_tw_link,@firm_insta_link,@firm_yt_link,@firm_linkedin_link)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@firm_fb_link", SqlDbType.NVarChar).Value = firm_fb_link;
            cmd.Parameters.AddWithValue("@firm_tw_link", SqlDbType.NVarChar).Value = firm_tw_link;
            cmd.Parameters.AddWithValue("@firm_insta_link", SqlDbType.NVarChar).Value = firm_insta_link;
            cmd.Parameters.AddWithValue("@firm_yt_link", SqlDbType.NVarChar).Value = firm_yt_link;
            cmd.Parameters.AddWithValue("@firm_linkedin_link", SqlDbType.NVarChar).Value = firm_linkedin_link;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Update_Social_Firm(string firm_fb_link, string firm_tw_link, string firm_insta_link, string firm_yt_link, string firm_linkedin_link)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_firm_details Set  firm_fb_link=@firm_fb_link,firm_tw_link=@firm_tw_link,firm_insta_link=@firm_insta_link,firm_yt_link=@firm_yt_link,firm_linkedin_link=@firm_linkedin_link";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@firm_fb_link", SqlDbType.NVarChar).Value = firm_fb_link;
            cmd.Parameters.AddWithValue("@firm_tw_link", SqlDbType.NVarChar).Value = firm_tw_link;
            cmd.Parameters.AddWithValue("@firm_insta_link", SqlDbType.NVarChar).Value = firm_insta_link;
            cmd.Parameters.AddWithValue("@firm_yt_link", SqlDbType.NVarChar).Value = firm_yt_link;
            cmd.Parameters.AddWithValue("@firm_linkedin_link", SqlDbType.NVarChar).Value = firm_linkedin_link;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Google Integration

    public int Add_Google_inetration(string integration_title, string integration_path,string tracking_code)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_integration(integration_title,integration_path,tracking_code) values (@integration_title,@integration_path,@tracking_code)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@integration_title", SqlDbType.NVarChar).Value = integration_title;
            cmd.Parameters.AddWithValue("@integration_path", SqlDbType.NVarChar).Value = integration_path;
            cmd.Parameters.AddWithValue("@tracking_code", SqlDbType.NVarChar).Value = tracking_code;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Update_Google_inetration(string tracking_code, string integration_title)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_integration Set tracking_code=@tracking_code where integration_title=@integration_title";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@tracking_code", SqlDbType.NVarChar).Value = tracking_code;
            cmd.Parameters.AddWithValue("@integration_title", SqlDbType.NVarChar).Value = integration_title;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Update_Slider_Link(string slider_link, string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update ecommerce_slider Set slider_link=@slider_link where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@slider_link", SqlDbType.NVarChar).Value = slider_link;
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // Pincode

    public int Add_Pincode(string state_name,string city_name,string pincode,string area)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into ecommerce_pincode(state_name,city_name,pincode,area) values (@state_name,@city_name,@pincode,@area)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@state_name", SqlDbType.NVarChar).Value = state_name;
            cmd.Parameters.AddWithValue("@city_name", SqlDbType.NVarChar).Value = city_name;
            cmd.Parameters.AddWithValue("@pincode", SqlDbType.NVarChar).Value = pincode;
            cmd.Parameters.AddWithValue("@area", SqlDbType.NVarChar).Value = area;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    // medicine_salt_composition

    public int Add_Salt_Composition(string salt_composition_name)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into medicine_salt_composition(salt_composition_name) values (@salt_composition_name)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@salt_composition_name", SqlDbType.NVarChar).Value = salt_composition_name;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Edit_Salt_Composition(string salt_composition_name,string id)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Update medicine_salt_composition Set salt_composition_name=@salt_composition_name Where id=@id";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@salt_composition_name", SqlDbType.NVarChar).Value = salt_composition_name;
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Holiday(string festival_name, string festival_date)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into holidays(festival_name,festival_date) values (@festival_name,@festival_date)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@festival_name", SqlDbType.NVarChar).Value = festival_name;
            cmd.Parameters.AddWithValue("@festival_date", SqlDbType.NVarChar).Value = festival_date;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

    public int Add_Year(string year)
    {
        con.Close();
        con.Open();
        int RowsAffected = 0;
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into financial_year(year) values (@year)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@year", SqlDbType.NVarChar).Value = year;

            RowsAffected = cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return (RowsAffected);
    }

}