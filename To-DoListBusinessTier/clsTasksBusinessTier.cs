using System;
using System.Data;
using LibraryDataAccess;

namespace To_DoListBusinessTier
{
    public class clsTasksBusinessTier
    {

        public struct stTask
        {
            public int TaskID;
            public int UserID;
            public string Title;
            public string Description;
            public string Priority;
            public string Status;
            public DateTime DueDate;
            public bool IsSubTask;
        }

        public static int AddTask(stTask task)
        {
            return clsTasksDataTierAccess.AddTaskRecordToDB(task.UserID, task.Title, task.Description,
                                                            task.Priority, task.Status, task.DueDate, task.IsSubTask);
        }

        public static bool UpdateTaskStatus(int TaskID, string Status)
        {
            if (!clsTasksDataTierAccess.IsTaskExistsInDB(TaskID))
                return false;

            return clsTasksDataTierAccess.UpdateTaskStatusInDBUsingID(TaskID, Status);
        }

        public static bool DeleteTask(int TaskID)
        {
            if (!clsTasksDataTierAccess.IsTaskExistsInDB(TaskID) )
                return false;

            return clsTasksDataTierAccess.DeleteTaskRecordFromDBUsingID(TaskID);
        }

        public static DataTable GetAllTasksForUser(int UserID)
        {
            return clsTasksDataTierAccess.GetAllUserTasksFromDB(UserID);
        }

        public static DataTable GetAllTasksForUserWithStates(string Status ,int UserID)
        {
            return clsTasksDataTierAccess.GetAllUserTasksFromDBWithStates(Status, UserID);
        }

        public static bool ClearAllTasks()
        {
            return clsTasksDataTierAccess.ClearAllTasksAndAttachments();
        }

        public static int NumberOfUserTasks(int UserID)
        {
            return clsTasksDataTierAccess.GetUserTaskCount(UserID);
        }

        public static int NumberOfUserTasksByStatus(int UserID , string Status)
        {
            return clsTasksDataTierAccess.GetUserTaskCountWithStatus(UserID , Status);
        }

        public static DataTable GetDatabaseAfterSearching(string search , int UserId)
        {
            return clsTasksDataTierAccess.GetTableWithSearchInDB(search , UserId);
        }
    }
}

