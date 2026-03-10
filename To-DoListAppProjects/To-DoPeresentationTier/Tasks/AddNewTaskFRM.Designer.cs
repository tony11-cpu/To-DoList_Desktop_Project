namespace To_DoPeresentationTier
{
    partial class AddNewTaskFRM
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnAddNewTaskToSYS = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbUserId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbPriority = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbTitle = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbDescription = new System.Windows.Forms.TextBox();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tbNote = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnAddFilePath = new System.Windows.Forms.Button();
            this.UserIdErrorProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.IsSubTaskErrorProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.PriorityErrorProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.DueDateErrorProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.TitleErrorProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.cbSubTask = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.UserIdErrorProv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IsSubTaskErrorProv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PriorityErrorProv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DueDateErrorProv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TitleErrorProv)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAddNewTaskToSYS
            // 
            this.btnAddNewTaskToSYS.BackColor = System.Drawing.Color.DimGray;
            this.btnAddNewTaskToSYS.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnAddNewTaskToSYS.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnAddNewTaskToSYS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewTaskToSYS.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewTaskToSYS.ForeColor = System.Drawing.Color.White;
            this.btnAddNewTaskToSYS.Location = new System.Drawing.Point(242, 779);
            this.btnAddNewTaskToSYS.Name = "btnAddNewTaskToSYS";
            this.btnAddNewTaskToSYS.Size = new System.Drawing.Size(331, 94);
            this.btnAddNewTaskToSYS.TabIndex = 18;
            this.btnAddNewTaskToSYS.Text = "Add";
            this.btnAddNewTaskToSYS.UseVisualStyleBackColor = false;
            this.btnAddNewTaskToSYS.Click += new System.EventHandler(this.btnAddNewTaskToSYS_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(51, 289);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 32);
            this.label3.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(63, 195);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 32);
            this.label2.TabIndex = 15;
            this.label2.Text = "User Id:";
            // 
            // tbUserId
            // 
            this.tbUserId.BackColor = System.Drawing.Color.LightGray;
            this.tbUserId.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbUserId.Location = new System.Drawing.Point(188, 192);
            this.tbUserId.Name = "tbUserId";
            this.tbUserId.Size = new System.Drawing.Size(176, 35);
            this.tbUserId.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("SimSun-ExtG", 33F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(177, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(436, 66);
            this.label1.TabIndex = 19;
            this.label1.Text = "Add New Task";
            // 
            // cbPriority
            // 
            this.cbPriority.BackColor = System.Drawing.Color.LightGray;
            this.cbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPriority.FormattingEnabled = true;
            this.cbPriority.Items.AddRange(new object[] {
            "Not Important",
            "Normal",
            "Important"});
            this.cbPriority.Location = new System.Drawing.Point(526, 190);
            this.cbPriority.Name = "cbPriority";
            this.cbPriority.Size = new System.Drawing.Size(280, 37);
            this.cbPriority.TabIndex = 21;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(401, 195);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 32);
            this.label6.TabIndex = 25;
            this.label6.Text = "Priority:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(99, 377);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 32);
            this.label4.TabIndex = 27;
            this.label4.Text = "Title:";
            // 
            // tbTitle
            // 
            this.tbTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tbTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTitle.Location = new System.Drawing.Point(188, 377);
            this.tbTitle.Multiline = true;
            this.tbTitle.Name = "tbTitle";
            this.tbTitle.Size = new System.Drawing.Size(618, 103);
            this.tbTitle.TabIndex = 26;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 502);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(177, 32);
            this.label7.TabIndex = 29;
            this.label7.Text = "Description:";
            // 
            // tbDescription
            // 
            this.tbDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tbDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbDescription.Location = new System.Drawing.Point(188, 502);
            this.tbDescription.Multiline = true;
            this.tbDescription.Name = "tbDescription";
            this.tbDescription.Size = new System.Drawing.Size(618, 103);
            this.tbDescription.TabIndex = 28;
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDueDate.Location = new System.Drawing.Point(188, 311);
            this.dtpDueDate.MaxDate = new System.DateTime(2028, 1, 1, 0, 0, 0, 0);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(617, 44);
            this.dtpDueDate.TabIndex = 35;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(32, 320);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(150, 32);
            this.label8.TabIndex = 34;
            this.label8.Text = "Due Date:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(32, 257);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(150, 32);
            this.label5.TabIndex = 37;
            this.label5.Text = "Sub Task:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(95, 627);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(87, 32);
            this.label9.TabIndex = 39;
            this.label9.Text = "Note:";
            // 
            // tbNote
            // 
            this.tbNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tbNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNote.Location = new System.Drawing.Point(188, 627);
            this.tbNote.Multiline = true;
            this.tbNote.Name = "tbNote";
            this.tbNote.Size = new System.Drawing.Size(618, 103);
            this.tbNote.TabIndex = 38;
            // 
            // btnAddFilePath
            // 
            this.btnAddFilePath.BackColor = System.Drawing.Color.DimGray;
            this.btnAddFilePath.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnAddFilePath.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnAddFilePath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFilePath.ForeColor = System.Drawing.Color.White;
            this.btnAddFilePath.Location = new System.Drawing.Point(397, 243);
            this.btnAddFilePath.Name = "btnAddFilePath";
            this.btnAddFilePath.Size = new System.Drawing.Size(408, 53);
            this.btnAddFilePath.TabIndex = 40;
            this.btnAddFilePath.Text = "Add File Path";
            this.btnAddFilePath.UseVisualStyleBackColor = false;
            this.btnAddFilePath.Click += new System.EventHandler(this.btnAddFilePath_Click);
            // 
            // UserIdErrorProv
            // 
            this.UserIdErrorProv.ContainerControl = this;
            // 
            // IsSubTaskErrorProv
            // 
            this.IsSubTaskErrorProv.ContainerControl = this;
            // 
            // PriorityErrorProv
            // 
            this.PriorityErrorProv.ContainerControl = this;
            // 
            // DueDateErrorProv
            // 
            this.DueDateErrorProv.ContainerControl = this;
            // 
            // TitleErrorProv
            // 
            this.TitleErrorProv.ContainerControl = this;
            // 
            // cbSubTask
            // 
            this.cbSubTask.BackColor = System.Drawing.Color.LightGray;
            this.cbSubTask.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSubTask.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSubTask.FormattingEnabled = true;
            this.cbSubTask.Items.AddRange(new object[] {
            "True",
            "False"});
            this.cbSubTask.Location = new System.Drawing.Point(188, 254);
            this.cbSubTask.Name = "cbSubTask";
            this.cbSubTask.Size = new System.Drawing.Size(176, 37);
            this.cbSubTask.TabIndex = 41;
            // 
            // AddNewTaskFRM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(834, 919);
            this.Controls.Add(this.cbSubTask);
            this.Controls.Add(this.btnAddFilePath);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.tbNote);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dtpDueDate);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tbDescription);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbTitle);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cbPriority);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAddNewTaskToSYS);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbUserId);
            this.Name = "AddNewTaskFRM";
            this.Text = "AddNewTaskFRM";
            ((System.ComponentModel.ISupportInitialize)(this.UserIdErrorProv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IsSubTaskErrorProv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PriorityErrorProv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DueDateErrorProv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TitleErrorProv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnAddNewTaskToSYS;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbUserId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbPriority;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbTitle;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbDescription;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbNote;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnAddFilePath;
        private System.Windows.Forms.ErrorProvider UserIdErrorProv;
        private System.Windows.Forms.ErrorProvider IsSubTaskErrorProv;
        private System.Windows.Forms.ErrorProvider PriorityErrorProv;
        private System.Windows.Forms.ErrorProvider DueDateErrorProv;
        private System.Windows.Forms.ErrorProvider TitleErrorProv;
        private System.Windows.Forms.ComboBox cbSubTask;
    }
}