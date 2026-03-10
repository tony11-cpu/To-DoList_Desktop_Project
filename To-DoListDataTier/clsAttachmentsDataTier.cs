using System;
using System.Data;
using System.Data.SqlClient;
using To_DoListDataTier;

namespace LibraryDataAccess
{
    public class clsAttachmentsDataTierAccess
    {
        public static bool AddAttachmentRecordToDB(int TaskID, string FilePath, string Note)
        {
            int NumberOfRecordsAff = default;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"INSERT INTO Attachments (TaskID, FilePath, Note)
                             VALUES (@TaskID, @FilePath, @Note);";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@TaskID", TaskID);
            
            if(string.IsNullOrEmpty(Note))
                cmd.Parameters.AddWithValue("@Note", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Note", Note);

            if(string.IsNullOrEmpty(FilePath))
                cmd.Parameters.AddWithValue("@FilePath", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@FilePath", FilePath);

            try
            {
                connection.Open();
                NumberOfRecordsAff = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // You may log the exception here
            }
            finally
            {
                connection.Close();
            }

            return (NumberOfRecordsAff > 0);
        }

        internal static bool DeleteAttachmentRecordFromDBUsingTaskID(int TaskID)
        {
            int NumberOfRecordsAff = default;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"DELETE FROM Attachments WHERE TaskID = @TaskID;";
            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@TaskID", TaskID);

            try
            {
                connection.Open();
                NumberOfRecordsAff = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // You may log exception here
            }
            finally
            {
                connection.Close();
            }

            return (NumberOfRecordsAff > 0);
        }
    }
}

