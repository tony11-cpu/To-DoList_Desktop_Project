using System;
using System.Data;
using System.Data.SqlClient;
using To_DoListDataTier;

namespace LibraryDataAccess
{
    public class clsUsersDataTireAccess
    {
        public static bool AddUserRecordToDB(string Username, string Email, string UserPassword , DateTime CreateAt)
        {
            int NumberOfRecordsAff = default;

            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"Insert Into Users (Username, Email ,UserPassword, CreatedAt)
                             Values (@Username , @Email ,@UserPassword , @CreatedAt);";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@UserPassword", UserPassword);

            if (string.IsNullOrEmpty(Email))
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Email", Email);

            cmd.Parameters.AddWithValue("@CreatedAt", CreateAt);

            try
            {
                connection.Open();
                NumberOfRecordsAff = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally
            {
                connection.Close();
            }

            return (NumberOfRecordsAff > 0);
        }


        public static bool IsUserExitsInDB(int UserID)
        {
            bool IsRecordFound = false;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);
            string Query = @"Select Found=1 From Users Where UserID = @ID";

            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@ID", UserID);

            try
            {
                connection.Open();
                IsRecordFound = cmd.ExecuteReader().HasRows;
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return IsRecordFound;
        }


        public static bool GetUserByUsernameAndPasswordFromDB(string Username, string Password, ref int ID,
                                                          ref string Email, ref DateTime CreateAt)
        {
            bool IsUserExsists = false;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"Select * From Users
                             where Username = @username and UserPassword = @password;";

            SqlCommand cmd = new SqlCommand(@Query, connection);
            cmd.Parameters.AddWithValue("@username", Username);
            cmd.Parameters.AddWithValue("@password", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsUserExsists = true;

                    ID = (int)reader["UserID"];
                    CreateAt = (DateTime)reader["CreatedAt"];
                    Email = (reader["Email"] == DBNull.Value) ? "Not Found" : (string)reader["Email"];
                }

                reader.Close();
            }
            catch (Exception ex) { }
            finally
            {
                connection.Close();
            }

            return IsUserExsists;
        }
    }
}
