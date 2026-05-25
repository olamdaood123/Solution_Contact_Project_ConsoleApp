using System;
using System.Data;
using System.Data.SqlClient;


namespace ContactsDataAccessLayer
{
    public class clsContactDataAccess
    {
        public static bool FindContactByID(int ID,ref string FirstName,ref string LastName,ref string Email,
            ref string Phone,ref string Address,ref DateTime DateOfBirth,ref int CountryID,ref string ImagePath)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Contacts WHERE ContactID = @contactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    Address = (string)reader["Address"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    CountryID = (int)reader["CountryID"];
                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                    else { ImagePath = ""; }
                    }
                else { IsFound = false; }
                reader.Close();                
            }
            catch (Exception) { IsFound = false; }
        

            finally { connection.Close(); }
           
            return IsFound;
        }
   
        public static int AddNewContact(string firstName,string LastName,string Email,string Phone,string Address,DateTime DateOfBirth
            ,int CountryID,string ImagePath)
        {
            int ContactID = -1;
            SqlConnection connection= new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string query = "INSERT INTO Contacts (FirstName,LastName,Email,Phone,Address,DateOfBirth,CountryID,ImagePath) " +
                "VALUES (@FirstName,@LastName,@Email,@Phone,@Address,@DateOfBirth,@CountryID,@ImagePath); " +
                "SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            try
            {
                connection.Open();
                Object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(),out int IntResult))
                {
                    ContactID = IntResult;
                }
                else { ContactID = -1; }
            }
            catch (Exception ) { ContactID = -1; }
            finally { connection.Close(); }
            return ContactID;
        }
       
        public static bool UpdateContactByID(int ID, string firstName, string LastName, string Email,
            string Phone, string Address, DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            int rowsAffected = 0;
            SqlConnection connection= new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string query = "UPDATE Contacts" +
                " SET FirstName = @FirstName" +
                ",LastName = @LastName" +
                ",Email = @Email" +
                ",Phone = @Phone" +
                ",Address = @Address," +
                "DateOfBirth = @DateOfBirth" +
                ",CountryID = @CountryID" +
                ",ImagePath = @ImagePath" +
                " WHERE ContactID = @ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", ID);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0) { return true; }
                else { return false; }
            }
            catch (Exception ) { return false; }
            finally { connection.Close(); }
            

        }
   
        public static bool IsExist(int ID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM Contacts WHERE ContactID = @contactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID",ID);
            try
            {
                connection.Open();
                SqlDataReader reader= command.ExecuteReader();
                if(reader.HasRows)
                {
                    IsFound = true;
                }
                else
                {
                    IsFound= false;
                }
                reader.Close();
            }
            catch (Exception ) { IsFound = false; }
            finally { connection.Close(); }
            return IsFound;

        }
        public static bool DeleteContactByID(int ID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string query = "DELETE FROM Contacts WHERE ContactID = @contactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", ID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0) { return true; }///////////
                else { return false; }
            }
            catch (Exception ) { return false; }
            finally { connection.Close(); }
        }
   
        public static DataTable ListContact()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Contacts";
            SqlCommand cmd = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader= cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
   
                reader.Close();
            }
            catch (Exception ) { }
            finally { connection.Close(); }
            return dt;
        }
    }

}
