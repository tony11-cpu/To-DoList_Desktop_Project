using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using To_DoListBusinessTier;

namespace To_DoPeresentationTier
{
    public partial class AddNewTaskFRM : Form
    {
        public AddNewTaskFRM()
        {
            InitializeComponent();
        }

        private bool _CheckForInputes()
        {
            bool IsInputeEmpty = true;

            if (string.IsNullOrEmpty(tbUserId.Text) || !tbUserId.Text.All(char.IsDigit))
            { UserIdErrorProv.SetError(tbUserId, "Make Sure To Enter Valid User Id"); IsInputeEmpty = false; }
            else
                UserIdErrorProv.SetError(tbUserId, "");

            if (string.IsNullOrEmpty(cbSubTask.Text))
            { IsSubTaskErrorProv.SetError(cbSubTask, "Is It Sub Task?"); IsInputeEmpty = false; }
            else
                IsSubTaskErrorProv.SetError(cbSubTask, "");

            if (string.IsNullOrEmpty(cbPriority.Text))
            { PriorityErrorProv.SetError(cbPriority, "Make Sure To Enter Priority"); IsInputeEmpty = false; }
            else
                PriorityErrorProv.SetError(cbPriority, "");

            if (string.IsNullOrWhiteSpace(tbTitle.Text))
            { TitleErrorProv.SetError(tbTitle, "Make Sure To Enter Title"); IsInputeEmpty = false; }
            else
                TitleErrorProv.SetError(tbTitle, "");

            return IsInputeEmpty;
        }

        private clsTasksBusinessTier.stTask FillNewTask()
        {
            clsTasksBusinessTier.stTask NewTask = new clsTasksBusinessTier.stTask();

            NewTask.Title = tbTitle.Text.Trim();
            NewTask.DueDate = dtpDueDate.Value;
            NewTask.UserID = Convert.ToInt32(tbUserId.Text);
            NewTask.Priority = cbPriority.Text.Trim();
            NewTask.Status = "Pending";
            NewTask.IsSubTask = Convert.ToBoolean(cbSubTask.Text.Trim());
            NewTask.Description = tbDescription.Text.Trim();

            return NewTask;
        }

        private clsAttachmentBusinessTier.stAttachment FillNewAttachment(int TaskID)
        {
            clsAttachmentBusinessTier.stAttachment newAtt = new clsAttachmentBusinessTier.stAttachment();

            newAtt.FilePath = string.IsNullOrEmpty(filePathAddedToTask)? string.Empty : filePathAddedToTask;
            newAtt.TaskID = TaskID;
            newAtt.Note = string.IsNullOrEmpty(tbNote.Text)? string.Empty : tbNote.Text.Trim();

            return newAtt;
        }

        private void btnAddNewTaskToSYS_Click(object sender, EventArgs e)
        {
            if (!_CheckForInputes())
                return;

            clsTasksBusinessTier.stTask NewTask = FillNewTask();
            int TaskID = clsTasksBusinessTier.AddTask(NewTask);

            if (TaskID > 0)
            {
                clsAttachmentBusinessTier.stAttachment NewAttachment = FillNewAttachment(TaskID);

                if (clsAttachmentBusinessTier.AddAttachment(NewAttachment))
                {
                    MessageBox.Show("Task Added Successfully.", "Task Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Task Can Not Be Add.", "Adding Task Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("Task Can Not Be Add.", "Adding Task Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


        private string filePathAddedToTask = string.Empty;

        private void btnAddFilePath_Click(object sender, EventArgs e)
        {
            openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Title = "Select a file to open";
            openFileDialog1.Filter = "All Files (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filePathAddedToTask = openFileDialog1.FileName;
                MessageBox.Show($"File Was Choosen: {filePathAddedToTask}", string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
