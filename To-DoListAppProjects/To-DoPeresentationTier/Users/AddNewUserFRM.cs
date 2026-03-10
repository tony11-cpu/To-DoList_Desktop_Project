using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using To_DoListBusinessTier;

namespace To_DoPeresentationTier
{
    public partial class AddNewUserFRM : Form
    {
        public AddNewUserFRM()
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

            if (string.IsNullOrEmpty(tbPassword.Text) || tbPassword.Text.Length < 8 || !tbPassword.Text.All(char.IsLetterOrDigit))
            { PasswordErrorProv.SetError(tbPassword, "Make Sure To Enter Valid Password \n It Must Be More Than 8 Characters"); IsInputeEmpty = false; }
            else
                PasswordErrorProv.SetError(tbPassword, "");

            return IsInputeEmpty;
        }

        private void btnAddUserToTheSYS_Click(object sender, EventArgs e)
        {
            if (!_CheckForInputes())
                return;

            clsUsersBusinessTier.stUser NewUser = GetUserData();

            if(clsUsersBusinessTier.AddUser(NewUser))
            {
                MessageBox.Show("User Add Successfully To The System", "Added Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error While Adding New User", "Error While Adding", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private clsUsersBusinessTier.stUser GetUserData()
        {
            clsUsersBusinessTier.stUser NewUserDate = new clsUsersBusinessTier.stUser();

            NewUserDate.Username = tbUsername.Text.Trim();
            NewUserDate.UserPassword = tbPassword.Text.Trim();
            NewUserDate.Email = (string.IsNullOrWhiteSpace(tbEmail.Text))? string.Empty : tbEmail.Text.Trim();
            NewUserDate.CreateAt = dtpUserCreateAt.Value;

            return NewUserDate;
        }

    }
}
