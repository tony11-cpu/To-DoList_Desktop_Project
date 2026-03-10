using System;
using System.Data;
using System.Data.SqlClient;
using To_DoListDataTier;

namespace LibraryDataAccess
{
    public class clsTasksDataTierAccess
    {
        public static int AddTaskRecordToDB(int UserID, string Title, string Description,
                                             string Priority, string Status, DateTime DueDate, bool IsSubTask)
        {
            int TaskRecordID = default;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"INSERT INTO Tasks (UserID, Title, Description, Priority, Status, DueDate, IsSubTask)
                             VALUES (@UserID, @Title, @Description, @Priority, @Status, @DueDate, @IsSubTask);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@UserID", UserID);
            cmd.Parameters.AddWithValue("@Title", Title);

            if (string.IsNullOrEmpty(Description))
                cmd.Parameters.AddWithValue("@Description", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Description", Description);

            if (string.IsNullOrEmpty(Priority))
                cmd.Parameters.AddWithValue("@Priority", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Priority", Priority);


            cmd.Parameters.AddWithValue("@Status", Status);
            cmd.Parameters.AddWithValue("@DueDate", DueDate);
            cmd.Parameters.AddWithValue("@IsSubTask", IsSubTask);

            try
            {
                connection.Open();
                object RecordID = cmd.ExecuteScalar();
                int.TryParse(RecordID.ToString(), out TaskRecordID);
            }
            catch (Exception ex)
            {
                // You may log the exception here
            }
            finally
            {
                connection.Close();
            }

            return TaskRecordID;
        }

        public static bool UpdateTaskStatusInDBUsingID(int TaskID, string Status)
        {
            int NumberOfRecordsAff = default;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"UPDATE Tasks
                             SET Status = @Status
                             WHERE TaskID = @TaskID;";

            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@Status", Status);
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


        public static bool DeleteTaskRecordFromDBUsingID(int TaskID)
        {
            if(!clsAttachmentsDataTierAccess.DeleteAttachmentRecordFromDBUsingTaskID(TaskID))
                return false;

            int NumberOfRecordsAff = default;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"DELETE FROM Tasks WHERE TaskID = @TaskID;";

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


        public static DataTable GetAllUserTasksFromDB(int UserId)
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"SELECT Tasks.TaskID, Tasks.Title, Tasks.Description, Tasks.Priority, 
                             Tasks.Status, Tasks.DueDate, Tasks.IsSubTask, Attachments.FilePath, Attachments.Note
                             FROM Users INNER JOIN Tasks 
                             ON Users.UserID = dbo.Tasks.UserID
                             LEFT JOIN dbo.Attachments ON dbo.Tasks.TaskID = dbo.Attachments.TaskID
                             WHERE 
                             dbo.Users.UserID = @UserId;";
   
            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                table.Load(reader);

                reader.Close();
            }
            catch (Exception ex)
            {
                // You may log exception here
            }
            finally
            {
                connection.Close();
            }

            return table;
        }


        public static DataTable GetAllUserTasksFromDBWithStates(string states , int UserID)
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"SELECT Tasks.TaskID, Tasks.Title, Tasks.Description, Tasks.Priority, 
                             Tasks.Status, Tasks.DueDate, Tasks.IsSubTask, Attachments.FilePath, Attachments.Note
                             FROM Users INNER JOIN Tasks 
                             ON Users.UserID = dbo.Tasks.UserID
                             LEFT JOIN dbo.Attachments ON dbo.Tasks.TaskID = dbo.Attachments.TaskID
                             WHERE Tasks.Status = @states and Tasks.UserID = @ID;";

            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@states", states);
            cmd.Parameters.AddWithValue("@ID", UserID);


            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                table.Load(reader);

                reader.Close();
            }
            catch (Exception ex)
            {
                // You may log exception here
            }
            finally
            {
                connection.Close();
            }

            return table;
        }

        public static bool IsTaskExistsInDB(int TaskID)
        {
            bool IsRecordFound = false;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"SELECT 1 FROM Tasks WHERE TaskID = @TaskID;";
            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@TaskID", TaskID);

            try
            {
                connection.Open();
                IsRecordFound = cmd.ExecuteReader().HasRows;
            }
            catch (Exception ex)
            {
                // You may log exception here
            }
            finally
            {
                connection.Close();
            }

            return IsRecordFound;
        }

        public static bool ClearAllTasksAndAttachments()
        {
            int NumberOfRecordsAff = 0;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"DELETE FROM Attachments;
                             DELETE FROM Tasks;
                             DBCC CHECKIDENT ('Attachments', RESEED, 0);
                             DBCC CHECKIDENT ('Tasks', RESEED, 0);";

            SqlCommand cmd = new SqlCommand(Query, connection);

            try
            {
                connection.Open();
                NumberOfRecordsAff = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Log or handle exception
            }
            finally
            {
                connection.Close();
            }

            return (NumberOfRecordsAff >= 0);
        }

        public static int GetUserTaskCount(int UserId)
        {
            int TaskCount = 0;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"SELECT COUNT(*) FROM Tasks WHERE UserID = @UserID;";

            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@UserID", UserId);

            try
            {
                connection.Open();
                object Result = cmd.ExecuteScalar();

                if (Result != null && Result != DBNull.Value)
                    TaskCount = Convert.ToInt32(Result);
            }
            catch (Exception ex)
            {
                // You may log the exception here
            }
            finally
            {
                connection.Close();
            }

            return TaskCount;
        }

        public static int GetUserTaskCountWithStatus(int UserId , string Status)
        {
            int TaskCount = 0;
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"SELECT COUNT(*) FROM Tasks WHERE UserID = @UserID and Status = @Status;";

            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@UserID", UserId);
            cmd.Parameters.AddWithValue("@Status", Status);

            try
            {
                connection.Open();
                object Result = cmd.ExecuteScalar();

                if (Result != null && Result != DBNull.Value)
                    TaskCount = Convert.ToInt32(Result);
            }
            catch (Exception ex)
            {
                // You may log the exception here
            }
            finally
            {
                connection.Close();
            }

            return TaskCount;
        }

        public static DataTable GetTableWithSearchInDB(string Search , int UserID)
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsGeneralDataAccess.ConnectionString);

            string Query = @"SELECT Tasks.TaskID, Tasks.Title, Tasks.Description, Tasks.Priority, 
                             Tasks.Status, Tasks.DueDate, Tasks.IsSubTask, Attachments.FilePath, Attachments.Note
                             FROM Users INNER JOIN Tasks 
                             ON Users.UserID = dbo.Tasks.UserID
                             LEFT JOIN dbo.Attachments ON dbo.Tasks.TaskID = dbo.Attachments.TaskID
                             WHERE Title like '%' + @Search + '%' and Tasks.UserID = @ID;";

            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@Search", Search);
            cmd.Parameters.AddWithValue("@ID", UserID);


            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                table.Load(reader);

                reader.Close();
            }
            catch (Exception ex)
            {
                // You may log exception here
            }
            finally
            {
                connection.Close();
            }

            return table;
        }
    }
}
