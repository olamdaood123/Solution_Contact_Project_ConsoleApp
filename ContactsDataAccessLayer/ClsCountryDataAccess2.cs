using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Security.Policy;


namespace ContactsDataAccessLayer
{
    public class ClsCountryDataAccess2
    {
        public static bool FindCountryByID(int ID, ref string CountryName,ref string Code,ref string PhoneCode)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string query = "SELECT CountryName,Code,PhoneCode FROM Countries WHERE CountryID = @CountryID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryID", ID);
            command.Parameters.AddWithValue("@Code", Code);
            command.Parameters.AddWithValue("@PhoneCode", PhoneCode);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    CountryName = (string)reader["CountryName"];
                    if (reader["Code"] != DBNull.Value)
                    {
                        Code = (string)reader["Code"];
                    }
                    else { Code = ""; }
                    if (reader["PhoneCode"]!=DBNull.Value)
                    {
                        PhoneCode = (string)reader["PhoneCode"];
                    }
                    else
                    {
                        PhoneCode = "";
                    }

                    IsFound = true;
                }
                reader.Close();
            }
            catch (Exception)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        public static bool FindCountryByCountryName(string CountryName, ref int CountryID,ref string Code,ref string PhoneCode)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string quere = "select * from Countries where CountryName=@CountryName";
            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    CountryID = (int)reader["CountryID"];
                    if (reader["Code"]!=DBNull.Value)
                    {
                        Code = (string)reader["Code"];
                    }
                    else
                    {
                        Code = "";
                    }
                    if (reader["PhoneCode"]!=DBNull.Value)
                    {
                        PhoneCode = (string)reader["PhoneCode"];
                    }
                    else
                    {
                        PhoneCode = "";
                    }
                    IsFound = true;
                }
                reader.Close();
            }
            catch (Exception)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        public static int AddNewCountry(string CountryName,string Code,string PhoneCode)
        {
            int CountryID = -1;
            SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            
            string query = "INSERT INTO Countries (CountryName , Code , PhoneCode) VALUES (@CountryName ,@Code ,@PhoneCode); SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@Code", Code);
            command.Parameters.AddWithValue("PhoneCode", PhoneCode);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int intresult))
                {
                    CountryID = intresult;
                }
            }
            catch (Exception ) { }
            finally { connection.Close(); }
            return CountryID;
        }
        public static bool UpdateCountryByID(int ID, string CountryName,string Code,string PhoneCode)
        {
            int rowsAffected = 0;
            SqlConnection conn = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string quere = "update Countries set CountryName = @CountryName ,Code=@Code, PhoneCode=@PhoneCode where CountryID=@CountryID";
            SqlCommand command = new SqlCommand(quere, conn);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@CountryID", ID);
            command.Parameters.AddWithValue("@Code", Code);
            command.Parameters.AddWithValue("PhoneCode", PhoneCode);
            try
            {
                conn.Open();
                rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else { return false; }
            }
            catch (Exception ) { return false; }
            finally { conn.Close(); }

        }      
        public static bool IsExist(int ID)
        {
            bool isFound = false;
            SqlConnection conn=new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string quiry = "Select isfount = 1 from Countries where CountryID = @CountryID";
            SqlCommand command=new SqlCommand(quiry, conn);
            command.Parameters.AddWithValue("@CountryID", ID);
            try
            {
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    isFound = true;
                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch(Exception ) {  }
            finally{ conn.Close(); }
            return isFound;
        }
        public static bool DeleteCountry(int ID)
        {
            int rowAfficted = 0;
            SqlConnection conn = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string quiry = "delete from Countries where CountryID=@CountryID";
            SqlCommand command = new SqlCommand(quiry, conn);
            command.Parameters.AddWithValue("@CountryID", ID);
            try
            {
                conn.Open();
                rowAfficted = command.ExecuteNonQuery();
                if (rowAfficted>0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ) {return false; }
            finally { conn.Close(); }
          
        }
        public static DataTable GetAllCountries()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string query = "select * from Countries";
            SqlCommand cmd = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }
            return dt;
        }
    }
}
    

