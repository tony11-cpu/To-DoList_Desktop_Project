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
    public partial class ToDoMainFRM : Form
    {
        private clsUsersBusinessTier.stUser LogedInUser = new clsUsersBusinessTier.stUser();

        public ToDoMainFRM(clsUsersBusinessTier.stUser User)
        {
            InitializeComponent();
            LogedInUser = User;
        }

        private void _RefreshTasksView()
        {
            dgvTasks.DataSource = clsTasksBusinessTier.GetAllTasksForUser(LogedInUser.UsersID);
            tbNumberOfTasks.Text = clsTasksBusinessTier.NumberOfUserTasks(LogedInUser.UsersID).ToString();
        }

        private void _RefreshCompletedTasksView()
        {
            dgvTasks.DataSource = clsTasksBusinessTier.GetAllTasksForUserWithStates("Completed", LogedInUser.UsersID);
            tbNumberOfTasks.Text = clsTasksBusinessTier.NumberOfUserTasksByStatus(LogedInUser.UsersID , "Completed").ToString();
        }

        private void _RefreshPendingTasksView()
        {
            dgvTasks.DataSource = clsTasksBusinessTier.GetAllTasksForUserWithStates("Pending", LogedInUser.UsersID);
            tbNumberOfTasks.Text = clsTasksBusinessTier.NumberOfUserTasksByStatus(LogedInUser.UsersID, "Pending").ToString();
        }

        private void ToDoMainFRM_Load(object sender, EventArgs e)
        {
            _RefreshTasksView();
            tbUserIdInSystem.Text = LogedInUser.UsersID.ToString();
        }

        private void btnDeleteAllTasks_Click(object sender, EventArgs e)
        {
            if(Convert.ToInt32(tbNumberOfTasks.Text) == 0)
            {
                MessageBox.Show("No Tasks To Clear.", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsTasksBusinessTier.ClearAllTasks())
            {
                MessageBox.Show("All Tasks Has Been Cleared.", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshTasksView();
            }
            else
            {
                MessageBox.Show("Error While Clearing Task", "Error While Clearing", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnAddTasks_Click(object sender, EventArgs e)
        {
            AddNewTaskFRM addNewTask = new AddNewTaskFRM();
            addNewTask.ShowDialog();

            _RefreshTasksView();
        }

        private void btnAllTasksView_MouseEnter(object sender, EventArgs e)
        {
            _RefreshTasksView();
        }

        private void btnAllCompletedTasksView_MouseEnter(object sender, EventArgs e)
        {
            _RefreshCompletedTasksView();
        }

        private void btnAllPendingTasksView_MouseEnter(object sender, EventArgs e)
        {
            _RefreshPendingTasksView();
        }

        private bool _IsNoTasksInSYS()
        {
            if (Convert.ToInt32(tbNumberOfTasks.Text) == 0)
            {
                MessageBox.Show("No Tasks In The System!", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }

            return false;
        }

        private void completeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_IsNoTasksInSYS())
                return;

            if (clsTasksBusinessTier.UpdateTaskStatus((int)dgvTasks.CurrentRow.Cells[0].Value , "Completed"))
            {
                MessageBox.Show("Task Completed Successfully.", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshCompletedTasksView();
            }
            else
            {
                MessageBox.Show("Task Cant Be Updated.", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void unCompleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_IsNoTasksInSYS())
                return;

            if (clsTasksBusinessTier.UpdateTaskStatus((int)dgvTasks.CurrentRow.Cells[0].Value, "Pending"))
            {
                MessageBox.Show("Task Completed Successfully.", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshPendingTasksView();
            }
            else
            {
                MessageBox.Show("Task Cant Be Updated.", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(_IsNoTasksInSYS())
                return;

            if (clsTasksBusinessTier.DeleteTask((int)dgvTasks.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("Task Deleted Successfully!" , string.Empty , MessageBoxButtons.OK , MessageBoxIcon.Information);
                _RefreshTasksView();
            }
            else
            {
                MessageBox.Show("Task Cant Be Deleted!", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        { 
            dgvTasks.DataSource = clsTasksBusinessTier.GetDatabaseAfterSearching(tbSearch.Text.Trim() , Convert.ToInt32(tbUserIdInSystem.Text));
        }
    }
}
