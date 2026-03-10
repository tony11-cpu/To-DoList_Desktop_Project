namespace To_DoPeresentationTier
{
    partial class UserLoginFRM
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
            this.UsernameErrorProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.PasswordErrorProv = new System.Windows.Forms.ErrorProvider(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.tbUsername = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbPassowrd = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnLoginUserToSYS = new System.Windows.Forms.Button();
            this.btnShowPassword = new System.Windows.Forms.Button();
            this.lblAddNewUserAccLink = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.UsernameErrorProv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PasswordErrorProv)).BeginInit();
            this.SuspendLayout();
            // 
            // UsernameErrorProv
            // 
            this.UsernameErrorProv.ContainerControl = this;
            // 
            // PasswordErrorProv
            // 
            this.PasswordErrorProv.ContainerControl = this;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("SimSun-ExtG", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(75, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(532, 97);
            this.label1.TabIndex = 8;
            this.label1.Text = "User Lgoin";
            // 
            // tbUsername
            // 
            this.tbUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbUsername.Location = new System.Drawing.Point(218, 256);
            this.tbUsername.Name = "tbUsername";
            this.tbUsername.Size = new System.Drawing.Size(281, 35);
            this.tbUsername.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(51, 259);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 32);
            this.label2.TabIndex = 10;
            this.label2.Text = "Username:";
            // 
            // tbPassowrd
            // 
            this.tbPassowrd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPassowrd.Location = new System.Drawing.Point(218, 352);
            this.tbPassowrd.Name = "tbPassowrd";
            this.tbPassowrd.PasswordChar = '*';
            this.tbPassowrd.Size = new System.Drawing.Size(281, 35);
            this.tbPassowrd.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(57, 356);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 32);
            this.label3.TabIndex = 12;
            this.label3.Text = "Password:";
            // 
            // btnLoginUserToSYS
            // 
            this.btnLoginUserToSYS.BackColor = System.Drawing.Color.DimGray;
            this.btnLoginUserToSYS.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnLoginUserToSYS.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnLoginUserToSYS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoginUserToSYS.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoginUserToSYS.ForeColor = System.Drawing.Color.White;
            this.btnLoginUserToSYS.Location = new System.Drawing.Point(168, 499);
            this.btnLoginUserToSYS.Name = "btnLoginUserToSYS";
            this.btnLoginUserToSYS.Size = new System.Drawing.Size(331, 78);
            this.btnLoginUserToSYS.TabIndex = 13;
            this.btnLoginUserToSYS.Text = "Login";
            this.btnLoginUserToSYS.UseVisualStyleBackColor = false;
            this.btnLoginUserToSYS.Click += new System.EventHandler(this.btnLoginUserToSYS_Click);
            // 
            // btnShowPassword
            // 
            this.btnShowPassword.BackColor = System.Drawing.Color.White;
            this.btnShowPassword.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnShowPassword.FlatAppearance.BorderSize = 2;
            this.btnShowPassword.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnShowPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowPassword.Location = new System.Drawing.Point(505, 350);
            this.btnShowPassword.Name = "btnShowPassword";
            this.btnShowPassword.Size = new System.Drawing.Size(82, 38);
            this.btnShowPassword.TabIndex = 14;
            this.btnShowPassword.Text = "Show";
            this.btnShowPassword.UseVisualStyleBackColor = false;
            this.btnShowPassword.Click += new System.EventHandler(this.btnShowPassword_Click);
            // 
            // lblAddNewUserAccLink
            // 
            this.lblAddNewUserAccLink.AutoSize = true;
            this.lblAddNewUserAccLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddNewUserAccLink.LinkColor = System.Drawing.Color.Blue;
            this.lblAddNewUserAccLink.Location = new System.Drawing.Point(199, 592);
            this.lblAddNewUserAccLink.Name = "lblAddNewUserAccLink";
            this.lblAddNewUserAccLink.Size = new System.Drawing.Size(265, 29);
            this.lblAddNewUserAccLink.TabIndex = 15;
            this.lblAddNewUserAccLink.TabStop = true;
            this.lblAddNewUserAccLink.Text = "Don\'t Have An Account?";
            this.lblAddNewUserAccLink.VisitedLinkColor = System.Drawing.Color.Blue;
            this.lblAddNewUserAccLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblAddNewUserAccLink_LinkClicked);
            // 
            // UserLoginFRM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(684, 692);
            this.Controls.Add(this.lblAddNewUserAccLink);
            this.Controls.Add(this.btnShowPassword);
            this.Controls.Add(this.btnLoginUserToSYS);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbPassowrd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbUsername);
            this.Controls.Add(this.label1);
            this.Name = "UserLoginFRM";
            this.Text = "UserLoginFRM";
            ((System.ComponentModel.ISupportInitialize)(this.UsernameErrorProv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PasswordErrorProv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ErrorProvider UsernameErrorProv;
        private System.Windows.Forms.ErrorProvider PasswordErrorProv;
        private System.Windows.Forms.LinkLabel lblAddNewUserAccLink;
        private System.Windows.Forms.Button btnShowPassword;
        private System.Windows.Forms.Button btnLoginUserToSYS;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbPassowrd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbUsername;
        private System.Windows.Forms.Label label1;
    }
}