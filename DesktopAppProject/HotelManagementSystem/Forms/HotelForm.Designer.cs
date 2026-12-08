namespace HotelManagementSystem.Forms
{
    partial class HotelForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpAdmin = new GroupBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnAdminLogin = new Button();
            btnGuest = new Button();
            btnExit = new Button();
            grpAdmin.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(376, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HOTEL MANAGEMENT SYSTEM";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpAdmin
            // 
            grpAdmin.Controls.Add(lblUsername);
            grpAdmin.Controls.Add(txtUsername);
            grpAdmin.Controls.Add(lblPassword);
            grpAdmin.Controls.Add(txtPassword);
            grpAdmin.Controls.Add(btnAdminLogin);
            grpAdmin.Location = new Point(30, 70);
            grpAdmin.Name = "grpAdmin";
            grpAdmin.Size = new Size(340, 170);
            grpAdmin.TabIndex = 1;
            grpAdmin.TabStop = false;
            grpAdmin.Text = "Admin Login";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(20, 35);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(110, 32);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(200, 23);
            txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(20, 72);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(110, 69);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(200, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnAdminLogin
            // 
            btnAdminLogin.Location = new Point(110, 115);
            btnAdminLogin.Name = "btnAdminLogin";
            btnAdminLogin.Size = new Size(200, 32);
            btnAdminLogin.TabIndex = 4;
            btnAdminLogin.Text = "Login";
            btnAdminLogin.UseVisualStyleBackColor = true;
            btnAdminLogin.Click += btnAdminLogin_Click;
            // 
            // btnGuest
            // 
            btnGuest.Location = new Point(30, 265);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(340, 40);
            btnGuest.TabIndex = 2;
            btnGuest.Text = "Guest (Register and Book Rooms)";
            btnGuest.UseVisualStyleBackColor = true;
            btnGuest.Click += btnGuest_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(30, 320);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(340, 40);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // HotelForm
            // 
            AcceptButton = btnAdminLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 390);
            Controls.Add(btnExit);
            Controls.Add(btnGuest);
            Controls.Add(grpAdmin);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "HotelForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Management System";
            grpAdmin.ResumeLayout(false);
            grpAdmin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpAdmin;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnAdminLogin;
        private Button btnGuest;
        private Button btnExit;
    }
}
