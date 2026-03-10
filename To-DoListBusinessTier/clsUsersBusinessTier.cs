using System;
using System.Data;
using LibraryDataAccess;

namespace To_DoListBusinessTier
{
    public class clsUsersBusinessTier
    { 
        public struct stUser
        {
            public int UsersID;
            public string Username;
            public string Email;
            public string UserPassword;
            public DateTime CreateAt;
        }

        public static bool AddUser(stUser user)
        {
            return clsUsersDataTireAccess.AddUserRecordToDB(user.Username, user.Email, user.UserPassword, user.CreateAt);
        }

        public static bool IsUserExsits(int UserId)
        {
            return clsUsersDataTireAccess.IsUserExitsInDB(UserId);
        }

        public static stUser GetUser(string UserName , string Password)
        {
            stUser user = new stUser();

            bool IsUserExsits = clsUsersDataTireAccess.GetUserByUsernameAndPasswordFromDB(UserName, Password, ref user.UsersID, 
                ref user.Email, ref user.CreateAt);

            return user;
        }
    }
}
