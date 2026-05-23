namespace UserNamespace
{
    partial class Form1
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





        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpLogin = new System.Windows.Forms.GroupBox();
            this.lblTitleLogin = new System.Windows.Forms.Label();
            this.lblUserKey = new System.Windows.Forms.Label();
            this.lblUserPass = new System.Windows.Forms.Label();
            this.txtLoginId = new System.Windows.Forms.TextBox();
            this.txtLoginPass = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.lblTitleActions = new System.Windows.Forms.Label();
            this.lblNewName = new System.Windows.Forms.Label();
            this.lblNewId = new System.Windows.Forms.Label();
            this.lblNewPass = new System.Windows.Forms.Label();
            this.txtNewName = new System.Windows.Forms.TextBox();
            this.txtNewId = new System.Windows.Forms.TextBox();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.btnUpdateName = new System.Windows.Forms.Button();
            this.btnUpdateId = new System.Windows.Forms.Button();
            this.btnUpdatePassword = new System.Windows.Forms.Button();
            this.lblAdminInfo = new System.Windows.Forms.Label();
            this.grpLogin.SuspendLayout();
            this.grpActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpLogin
            // 
            this.grpLogin.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grpLogin.Controls.Add(this.lblTitleLogin);
            this.grpLogin.Controls.Add(this.lblUserKey);
            this.grpLogin.Controls.Add(this.lblUserPass);
            this.grpLogin.Controls.Add(this.txtLoginId);
            this.grpLogin.Controls.Add(this.txtLoginPass);
            this.grpLogin.Controls.Add(this.btnLogin);
            this.grpLogin.Location = new System.Drawing.Point(15, 15);
            this.grpLogin.Name = "grpLogin";
            this.grpLogin.Size = new System.Drawing.Size(370, 180);
            this.grpLogin.TabIndex = 0;
            this.grpLogin.TabStop = false;
            // 
            // lblTitleLogin
            // 
            this.lblTitleLogin.AutoSize = true;
            this.lblTitleLogin.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblTitleLogin.Location = new System.Drawing.Point(120, 15);
            this.lblTitleLogin.Name = "lblTitleLogin";
            this.lblTitleLogin.Size = new System.Drawing.Size(71, 25);
            this.lblTitleLogin.TabIndex = 0;
            this.lblTitleLogin.Text = "LOGIN";
            // 
            // lblUserKey
            // 
            this.lblUserKey.AutoSize = true;
            this.lblUserKey.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserKey.Location = new System.Drawing.Point(20, 58);
            this.lblUserKey.Name = "lblUserKey";
            this.lblUserKey.Size = new System.Drawing.Size(73, 17);
            this.lblUserKey.TabIndex = 1;
            this.lblUserKey.Text = "Account ID:";
            // 
            // lblUserPass
            // 
            this.lblUserPass.AutoSize = true;
            this.lblUserPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserPass.Location = new System.Drawing.Point(20, 98);
            this.lblUserPass.Name = "lblUserPass";
            this.lblUserPass.Size = new System.Drawing.Size(67, 17);
            this.lblUserPass.TabIndex = 2;
            this.lblUserPass.Text = "Password:";
            // 
            // txtLoginId
            // 
            this.txtLoginId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoginId.Location = new System.Drawing.Point(105, 55);
            this.txtLoginId.Name = "txtLoginId";
            this.txtLoginId.Size = new System.Drawing.Size(240, 25);
            this.txtLoginId.TabIndex = 3;
            this.txtLoginId.Text = "Admin123";
            // 
            // txtLoginPass
            // 
            this.txtLoginPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoginPass.Location = new System.Drawing.Point(105, 95);
            this.txtLoginPass.Name = "txtLoginPass";
            this.txtLoginPass.PasswordChar = '●';
            this.txtLoginPass.Size = new System.Drawing.Size(240, 25);
            this.txtLoginPass.TabIndex = 4;
            this.txtLoginPass.Text = "password123";
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(140, 135);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(120, 30);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Verify Identity";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // grpActions
            // 
            this.grpActions.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grpActions.Controls.Add(this.lblTitleActions);
            this.grpActions.Controls.Add(this.lblNewName);
            this.grpActions.Controls.Add(this.lblNewId);
            this.grpActions.Controls.Add(this.lblNewPass);
            this.grpActions.Controls.Add(this.txtNewName);
            this.grpActions.Controls.Add(this.txtNewId);
            this.grpActions.Controls.Add(this.txtNewPassword);
            this.grpActions.Controls.Add(this.btnUpdateName);
            this.grpActions.Controls.Add(this.btnUpdateId);
            this.grpActions.Controls.Add(this.btnUpdatePassword);
            this.grpActions.Controls.Add(this.lblAdminInfo);
            this.grpActions.Location = new System.Drawing.Point(391, 15);
            this.grpActions.Name = "grpActions";
            this.grpActions.Size = new System.Drawing.Size(389, 273);
            this.grpActions.TabIndex = 1;
            this.grpActions.TabStop = false;
            // 
            // lblTitleActions
            // 
            this.lblTitleActions.AutoSize = true;
            this.lblTitleActions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleActions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblTitleActions.Location = new System.Drawing.Point(162, 0);
            this.lblTitleActions.Name = "lblTitleActions";
            this.lblTitleActions.Size = new System.Drawing.Size(61, 21);
            this.lblTitleActions.TabIndex = 0;
            this.lblTitleActions.Text = "Admin";
            // 
            // lblNewName
            // 
            this.lblNewName.AutoSize = true;
            this.lblNewName.Location = new System.Drawing.Point(15, 38);
            this.lblNewName.Name = "lblNewName";
            this.lblNewName.Size = new System.Drawing.Size(63, 13);
            this.lblNewName.TabIndex = 1;
            this.lblNewName.Text = "New Name:";
            // 
            // lblNewId
            // 
            this.lblNewId.Location = new System.Drawing.Point(15, 73);
            this.lblNewId.Name = "lblNewId";
            this.lblNewId.Size = new System.Drawing.Size(63, 13);
            this.lblNewId.TabIndex = 2;
            this.lblNewId.Text = "New ID:";
            // 
            // lblNewPass
            // 
            this.lblNewPass.Location = new System.Drawing.Point(15, 108);
            this.lblNewPass.Name = "lblNewPass";
            this.lblNewPass.Size = new System.Drawing.Size(63, 13);
            this.lblNewPass.TabIndex = 3;
            this.lblNewPass.Text = "New Pass:";
            // 
            // txtNewName
            // 
            this.txtNewName.Location = new System.Drawing.Point(85, 35);
            this.txtNewName.Name = "txtNewName";
            this.txtNewName.Size = new System.Drawing.Size(150, 20);
            this.txtNewName.TabIndex = 4;
            // 
            // txtNewId
            // 
            this.txtNewId.Location = new System.Drawing.Point(85, 70);
            this.txtNewId.Name = "txtNewId";
            this.txtNewId.Size = new System.Drawing.Size(150, 20);
            this.txtNewId.TabIndex = 5;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Location = new System.Drawing.Point(85, 105);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '●';
            this.txtNewPassword.Size = new System.Drawing.Size(150, 20);
            this.txtNewPassword.TabIndex = 6;
            // 
            // btnUpdateName
            // 
            this.btnUpdateName.Location = new System.Drawing.Point(250, 33);
            this.btnUpdateName.Name = "btnUpdateName";
            this.btnUpdateName.Size = new System.Drawing.Size(105, 25);
            this.btnUpdateName.TabIndex = 7;
            this.btnUpdateName.Text = "Save Name";
            this.btnUpdateName.UseVisualStyleBackColor = true;
            this.btnUpdateName.Click += new System.EventHandler(this.btnUpdateName_Click);
            // 
            // btnUpdateId
            // 
            this.btnUpdateId.Location = new System.Drawing.Point(250, 68);
            this.btnUpdateId.Name = "btnUpdateId";
            this.btnUpdateId.Size = new System.Drawing.Size(105, 25);
            this.btnUpdateId.TabIndex = 8;
            this.btnUpdateId.Text = "Apply New ID";
            this.btnUpdateId.UseVisualStyleBackColor = true;
            this.btnUpdateId.Click += new System.EventHandler(this.btnUpdateId_Click);
            // 
            // btnUpdatePassword
            // 
            this.btnUpdatePassword.Location = new System.Drawing.Point(250, 103);
            this.btnUpdatePassword.Name = "btnUpdatePassword";
            this.btnUpdatePassword.Size = new System.Drawing.Size(105, 25);
            this.btnUpdatePassword.TabIndex = 9;
            this.btnUpdatePassword.Text = "Modify Pass";
            this.btnUpdatePassword.UseVisualStyleBackColor = true;
            this.btnUpdatePassword.Click += new System.EventHandler(this.btnUpdatePassword_Click);
            // 
            // lblAdminInfo
            // 
            this.lblAdminInfo.BackColor = System.Drawing.Color.Gainsboro;
            this.lblAdminInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAdminInfo.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminInfo.Location = new System.Drawing.Point(20, 145);
            this.lblAdminInfo.Name = "lblAdminInfo";
            this.lblAdminInfo.Size = new System.Drawing.Size(330, 95);
            this.lblAdminInfo.TabIndex = 10;
            this.lblAdminInfo.Text = "Dashboard statistics idle.";
            this.lblAdminInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(848, 316);
            this.Controls.Add(this.grpActions);
            this.Controls.Add(this.grpLogin);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LOGIN";
            this.grpLogin.ResumeLayout(false);
            this.grpLogin.PerformLayout();
            this.grpActions.ResumeLayout(false);
            this.grpActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpLogin;
        private System.Windows.Forms.Label lblTitleLogin;
        private System.Windows.Forms.Label lblUserKey;
        private System.Windows.Forms.Label lblUserPass;
        private System.Windows.Forms.TextBox txtLoginId;
        private System.Windows.Forms.TextBox txtLoginPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.GroupBox grpActions;
        private System.Windows.Forms.Label lblTitleActions;
        private System.Windows.Forms.Label lblNewName;
        private System.Windows.Forms.Label lblNewId;
        private System.Windows.Forms.Label lblNewPass;
        private System.Windows.Forms.TextBox txtNewName;
        private System.Windows.Forms.TextBox txtNewId;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Button btnUpdateName;
        private System.Windows.Forms.Button btnUpdateId;
        private System.Windows.Forms.Button btnUpdatePassword;
        private System.Windows.Forms.Label lblAdminInfo;
        #endregion
    }
}


