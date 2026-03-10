namespace To_DoPeresentationTier
{
    partial class ToDoMainFRM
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
            this.btnAllCompletedTasksView = new System.Windows.Forms.Button();
            this.btnAllPendingTasksView = new System.Windows.Forms.Button();
            this.btnAllTasksView = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.tbUserIdInSystem = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbNumberOfTasks = new System.Windows.Forms.TextBox();
            this.btnDeleteAllTasks = new System.Windows.Forms.Button();
            this.btnAddTasks = new System.Windows.Forms.Button();
            this.cmsTask = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.completeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.unCompleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvTasks = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.tbSearch = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.cmsTask.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTasks)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAllCompletedTasksView
            // 
            this.btnAllCompletedTasksView.FlatAppearance.BorderSize = 0;
            this.btnAllCompletedTasksView.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAllCompletedTasksView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAllCompletedTasksView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllCompletedTasksView.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAllCompletedTasksView.Location = new System.Drawing.Point(3, 204);
            this.btnAllCompletedTasksView.Name = "btnAllCompletedTasksView";
            this.btnAllCompletedTasksView.Size = new System.Drawing.Size(441, 195);
            this.btnAllCompletedTasksView.TabIndex = 0;
            this.btnAllCompletedTasksView.Text = "Completed Tasks";
            this.btnAllCompletedTasksView.UseVisualStyleBackColor = true;
            this.btnAllCompletedTasksView.MouseEnter += new System.EventHandler(this.btnAllCompletedTasksView_MouseEnter);
            // 
            // btnAllPendingTasksView
            // 
            this.btnAllPendingTasksView.FlatAppearance.BorderSize = 0;
            this.btnAllPendingTasksView.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAllPendingTasksView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAllPendingTasksView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllPendingTasksView.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAllPendingTasksView.Location = new System.Drawing.Point(3, 405);
            this.btnAllPendingTasksView.Name = "btnAllPendingTasksView";
            this.btnAllPendingTasksView.Size = new System.Drawing.Size(441, 195);
            this.btnAllPendingTasksView.TabIndex = 1;
            this.btnAllPendingTasksView.Text = "Pending Tasks";
            this.btnAllPendingTasksView.UseVisualStyleBackColor = true;
            this.btnAllPendingTasksView.MouseEnter += new System.EventHandler(this.btnAllPendingTasksView_MouseEnter);
            // 
            // btnAllTasksView
            // 
            this.btnAllTasksView.FlatAppearance.BorderSize = 0;
            this.btnAllTasksView.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAllTasksView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAllTasksView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllTasksView.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAllTasksView.Location = new System.Drawing.Point(3, 3);
            this.btnAllTasksView.Name = "btnAllTasksView";
            this.btnAllTasksView.Size = new System.Drawing.Size(441, 195);
            this.btnAllTasksView.TabIndex = 3;
            this.btnAllTasksView.Text = "All Tasks";
            this.btnAllTasksView.UseVisualStyleBackColor = true;
            this.btnAllTasksView.MouseEnter += new System.EventHandler(this.btnAllTasksView_MouseEnter);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.btnAllTasksView);
            this.panel1.Controls.Add(this.btnAllCompletedTasksView);
            this.panel1.Controls.Add(this.btnAllPendingTasksView);
            this.panel1.Location = new System.Drawing.Point(19, 215);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(447, 603);
            this.panel1.TabIndex = 4;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Location = new System.Drawing.Point(9, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(492, 845);
            this.panel2.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Gray;
            this.label1.Font = new System.Drawing.Font("SimSun-ExtG", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(35, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(400, 72);
            this.label1.TabIndex = 9;
            this.label1.Text = "To Do List";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Gray;
            this.panel3.Controls.Add(this.tbUserIdInSystem);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.tbNumberOfTasks);
            this.panel3.Controls.Add(this.btnDeleteAllTasks);
            this.panel3.Controls.Add(this.btnAddTasks);
            this.panel3.Location = new System.Drawing.Point(507, 696);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1183, 151);
            this.panel3.TabIndex = 6;
            // 
            // tbUserIdInSystem
            // 
            this.tbUserIdInSystem.BackColor = System.Drawing.Color.LightGray;
            this.tbUserIdInSystem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbUserIdInSystem.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbUserIdInSystem.Location = new System.Drawing.Point(1044, 89);
            this.tbUserIdInSystem.Name = "tbUserIdInSystem";
            this.tbUserIdInSystem.ReadOnly = true;
            this.tbUserIdInSystem.Size = new System.Drawing.Size(119, 41);
            this.tbUserIdInSystem.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(758, 89);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(266, 36);
            this.label4.TabIndex = 4;
            this.label4.Text = "UserId In System:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(755, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(269, 36);
            this.label2.TabIndex = 2;
            this.label2.Text = "Number Of Tasks:";
            // 
            // tbNumberOfTasks
            // 
            this.tbNumberOfTasks.BackColor = System.Drawing.Color.LightGray;
            this.tbNumberOfTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbNumberOfTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNumberOfTasks.Location = new System.Drawing.Point(1044, 30);
            this.tbNumberOfTasks.Name = "tbNumberOfTasks";
            this.tbNumberOfTasks.ReadOnly = true;
            this.tbNumberOfTasks.Size = new System.Drawing.Size(119, 41);
            this.tbNumberOfTasks.TabIndex = 3;
            // 
            // btnDeleteAllTasks
            // 
            this.btnDeleteAllTasks.BackColor = System.Drawing.Color.LightGray;
            this.btnDeleteAllTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAllTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteAllTasks.Location = new System.Drawing.Point(396, 25);
            this.btnDeleteAllTasks.Name = "btnDeleteAllTasks";
            this.btnDeleteAllTasks.Size = new System.Drawing.Size(346, 105);
            this.btnDeleteAllTasks.TabIndex = 1;
            this.btnDeleteAllTasks.Text = "Delete All Tasks";
            this.btnDeleteAllTasks.UseVisualStyleBackColor = false;
            this.btnDeleteAllTasks.Click += new System.EventHandler(this.btnDeleteAllTasks_Click);
            // 
            // btnAddTasks
            // 
            this.btnAddTasks.BackColor = System.Drawing.Color.LightGray;
            this.btnAddTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTasks.Location = new System.Drawing.Point(21, 25);
            this.btnAddTasks.Name = "btnAddTasks";
            this.btnAddTasks.Size = new System.Drawing.Size(346, 105);
            this.btnAddTasks.TabIndex = 0;
            this.btnAddTasks.Text = "Add Task";
            this.btnAddTasks.UseVisualStyleBackColor = false;
            this.btnAddTasks.Click += new System.EventHandler(this.btnAddTasks_Click);
            // 
            // cmsTask
            // 
            this.cmsTask.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsTask.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.completeToolStripMenuItem,
            this.unCompleteToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.cmsTask.Name = "cmsTask";
            this.cmsTask.Size = new System.Drawing.Size(181, 100);
            // 
            // completeToolStripMenuItem
            // 
            this.completeToolStripMenuItem.Name = "completeToolStripMenuItem";
            this.completeToolStripMenuItem.Size = new System.Drawing.Size(180, 32);
            this.completeToolStripMenuItem.Text = "Complete";
            this.completeToolStripMenuItem.Click += new System.EventHandler(this.completeToolStripMenuItem_Click);
            // 
            // unCompleteToolStripMenuItem
            // 
            this.unCompleteToolStripMenuItem.Name = "unCompleteToolStripMenuItem";
            this.unCompleteToolStripMenuItem.Size = new System.Drawing.Size(180, 32);
            this.unCompleteToolStripMenuItem.Text = "Uncomplete";
            this.unCompleteToolStripMenuItem.Click += new System.EventHandler(this.unCompleteToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(180, 32);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // dgvTasks
            // 
            this.dgvTasks.AllowUserToAddRows = false;
            this.dgvTasks.AllowUserToDeleteRows = false;
            this.dgvTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTasks.ContextMenuStrip = this.cmsTask;
            this.dgvTasks.Location = new System.Drawing.Point(507, 78);
            this.dgvTasks.Name = "dgvTasks";
            this.dgvTasks.ReadOnly = true;
            this.dgvTasks.RowHeadersWidth = 62;
            this.dgvTasks.RowTemplate.Height = 28;
            this.dgvTasks.Size = new System.Drawing.Size(1182, 612);
            this.dgvTasks.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(614, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 37);
            this.label3.TabIndex = 9;
            this.label3.Text = "Search:";
            // 
            // tbSearch
            // 
            this.tbSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSearch.Location = new System.Drawing.Point(747, 20);
            this.tbSearch.Name = "tbSearch";
            this.tbSearch.Size = new System.Drawing.Size(784, 39);
            this.tbSearch.TabIndex = 10;
            this.tbSearch.TextChanged += new System.EventHandler(this.tbSearch_TextChanged);
            // 
            // ToDoMainFRM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(1692, 849);
            this.Controls.Add(this.tbSearch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvTasks);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Name = "ToDoMainFRM";
            this.Text = " To Do List ";
            this.Load += new System.EventHandler(this.ToDoMainFRM_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.cmsTask.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTasks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAllCompletedTasksView;
        private System.Windows.Forms.Button btnAllPendingTasksView;
        private System.Windows.Forms.Button btnAllTasksView;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnAddTasks;
        private System.Windows.Forms.TextBox tbNumberOfTasks;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnDeleteAllTasks;
        private System.Windows.Forms.ContextMenuStrip cmsTask;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.DataGridView dgvTasks;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem completeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem unCompleteToolStripMenuItem;
        private System.Windows.Forms.TextBox tbUserIdInSystem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbSearch;
    }
}