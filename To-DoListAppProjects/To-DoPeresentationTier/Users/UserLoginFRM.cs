using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using To_DoListBusinessTier;

namespace To_DoPeresentationTier
{
    public partial class UserLoginFRM : Form
    {
        public UserLoginFRM()
        {
            InitializeComponent();
        }

        private bool _CheckForInputes()
        {
            bool IsInputeEmpty = true;

            if (string.IsNullOrWhiteSpace(tbUsername.Text) || !tbUsername.Text.All(char.IsLetterOrDigit))
            { UsernameErrorProv.SetError(tbUsername, "Make Sure To Enter Valid Username"); IsInputeEmpty = false; }
            else
                UsernameErrorProv.SetError(tbUsername, "");

            if (string.IsNullOrEmpty(tbPassowrd.Text) ||  !tbPassowrd.Text.All(char.IsLetterOrDigit))
            { PasswordErrorProv.SetError(tbPassowrd, "Make Sure To Enter Valid Password"); IsInputeEmpty = false; }
            else
                PasswordErrorProv.SetError(tbPassowrd, "");

            return IsInputeEmpty;
        }


        private void btnLoginUserToSYS_Click(object sender, EventArgs e)
        {
            if(!_CheckForInputes())
                return;

            clsUsersBusinessTier.stUser LoginUser = clsUsersBusinessTier.GetUser(tbUsername.Text.Trim() , tbPassowrd.Text.Trim());

            if(clsUsersBusinessTier.IsUserExsits(LoginUser.UsersID))
            {
                this.Hide();
                ToDoMainFRM toDoFRM = new ToDoMainFRM(LoginUser);
                toDoFRM.ShowDialog();
                this.Show();
            }
            else
                MessageBox.Show("User Not Found , Please Try To Enter Valid User!", "Error While Loging In!", MessageBoxButtons.OK, MessageBoxIcon.Error);  
            
            tbPassowrd.Text = string.Empty;
            tbUsername.Text = string.Empty;
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            tbPassowrd.PasswordChar = (tbPassowrd.PasswordChar != default) ? default : '*';
        }

        private void lblAddNewUserAccLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            AddNewUserFRM addNewUser = new AddNewUserFRM();
            addNewUser.ShowDialog();
            this.Show();
        }
    }
}
