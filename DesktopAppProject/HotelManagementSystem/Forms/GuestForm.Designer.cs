namespace HotelManagementSystem.Forms
{
    partial class GuestForm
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
            grpGuest = new GroupBox();
            lblGuestId = new Label();
            txtGuestId = new TextBox();
            lblGuestName = new Label();
            txtGuestName = new TextBox();
            lblContactNo = new Label();
            txtContactNo = new TextBox();
            grpRooms = new GroupBox();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblRoomNumber = new Label();
            cmbRoomNumber = new ComboBox();
            lblRate = new Label();
            lblNights = new Label();
            txtNights = new TextBox();
            btnAddRoom = new Button();
            lstRooms = new ListBox();
            btnRemoveRoom = new Button();
            btnRegister = new Button();
            btnClose = new Button();
            grpGuest.SuspendLayout();
            grpRooms.SuspendLayout();
            SuspendLayout();
            // 
            // grpGuest
            // 
            grpGuest.Controls.Add(lblGuestId);
            grpGuest.Controls.Add(txtGuestId);
            grpGuest.Controls.Add(lblGuestName);
            grpGuest.Controls.Add(txtGuestName);
            grpGuest.Controls.Add(lblContactNo);
            grpGuest.Controls.Add(txtContactNo);
            grpGuest.Location = new Point(15, 15);
            grpGuest.Name = "grpGuest";
            grpGuest.Size = new Size(575, 135);
            grpGuest.TabIndex = 0;
            grpGuest.TabStop = false;
            grpGuest.Text = "Guest Details";
            // 
            // lblGuestId
            // 
            lblGuestId.AutoSize = true;
            lblGuestId.Location = new Point(20, 35);
            lblGuestId.Name = "lblGuestId";
            lblGuestId.Size = new Size(57, 15);
            lblGuestId.TabIndex = 0;
            lblGuestId.Text = "Guest ID:";
            // 
            // txtGuestId
            // 
            txtGuestId.Location = new Point(130, 32);
            txtGuestId.Name = "txtGuestId";
            txtGuestId.Size = new Size(200, 23);
            txtGuestId.TabIndex = 1;
            // 
            // lblGuestName
            // 
            lblGuestName.AutoSize = true;
            lblGuestName.Location = new Point(20, 67);
            lblGuestName.Name = "lblGuestName";
            lblGuestName.Size = new Size(74, 15);
            lblGuestName.TabIndex = 2;
            lblGuestName.Text = "Guest Name:";
            // 
            // txtGuestName
            // 
            txtGuestName.Location = new Point(130, 64);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(250, 23);
            txtGuestName.TabIndex = 3;
            // 
            // lblContactNo
            // 
            lblContactNo.AutoSize = true;
            lblContactNo.Location = new Point(20, 99);
            lblContactNo.Name = "lblContactNo";
            lblContactNo.Size = new Size(68, 15);
            lblContactNo.TabIndex = 4;
            lblContactNo.Text = "Contact No:";
            // 
            // txtContactNo
            // 
            txtContactNo.Location = new Point(130, 96);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(250, 23);
            txtContactNo.TabIndex = 5;
            // 
            // grpRooms
            // 
            grpRooms.Controls.Add(lblRoomType);
            grpRooms.Controls.Add(cmbRoomType);
            grpRooms.Controls.Add(lblRoomNumber);
            grpRooms.Controls.Add(cmbRoomNumber);
            grpRooms.Controls.Add(lblRate);
            grpRooms.Controls.Add(lblNights);
            grpRooms.Controls.Add(txtNights);
            grpRooms.Controls.Add(btnAddRoom);
            grpRooms.Controls.Add(lstRooms);
            grpRooms.Controls.Add(btnRemoveRoom);
            grpRooms.Location = new Point(15, 160);
            grpRooms.Name = "grpRooms";
            grpRooms.Size = new Size(575, 270);
            grpRooms.TabIndex = 1;
            grpRooms.TabStop = false;
            grpRooms.Text = "Book Rooms";
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Location = new Point(20, 35);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(68, 15);
            lblRoomType.TabIndex = 0;
            lblRoomType.Text = "Room Type:";
            // 
            // cmbRoomType
            // 
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Items.AddRange(new object[] { "Single", "Double", "Suite" });
            cmbRoomType.Location = new Point(130, 32);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(150, 23);
            cmbRoomType.TabIndex = 1;
            cmbRoomType.SelectedIndexChanged += cmbRoomType_SelectedIndexChanged;
            // 
            // lblRoomNumber
            // 
            lblRoomNumber.AutoSize = true;
            lblRoomNumber.Location = new Point(20, 67);
            lblRoomNumber.Name = "lblRoomNumber";
            lblRoomNumber.Size = new Size(54, 15);
            lblRoomNumber.TabIndex = 2;
            lblRoomNumber.Text = "Room No:";
            // 
            // cmbRoomNumber
            // 
            cmbRoomNumber.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomNumber.FormattingEnabled = true;
            cmbRoomNumber.Location = new Point(130, 64);
            cmbRoomNumber.Name = "cmbRoomNumber";
            cmbRoomNumber.Size = new Size(150, 23);
            cmbRoomNumber.TabIndex = 3;
            cmbRoomNumber.SelectedIndexChanged += cmbRoomNumber_SelectedIndexChanged;
            // 
            // lblRate
            // 
            lblRate.AutoSize = true;
            lblRate.Location = new Point(300, 67);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(0, 15);
            lblRate.TabIndex = 4;
            // 
            // lblNights
            // 
            lblNights.AutoSize = true;
            lblNights.Location = new Point(20, 99);
            lblNights.Name = "lblNights";
            lblNights.Size = new Size(44, 15);
            lblNights.TabIndex = 5;
            lblNights.Text = "Nights:";
            // 
            // txtNights
            // 
            txtNights.Location = new Point(130, 96);
            txtNights.Name = "txtNights";
            txtNights.Size = new Size(80, 23);
            txtNights.TabIndex = 6;
            // 
            // btnAddRoom
            // 
            btnAddRoom.Location = new Point(230, 94);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(100, 27);
            btnAddRoom.TabIndex = 7;
            btnAddRoom.Text = "Add Room";
            btnAddRoom.UseVisualStyleBackColor = true;
            btnAddRoom.Click += btnAddRoom_Click;
            // 
            // lstRooms
            // 
            lstRooms.FormattingEnabled = true;
            lstRooms.ItemHeight = 15;
            lstRooms.Location = new Point(20, 135);
            lstRooms.Name = "lstRooms";
            lstRooms.Size = new Size(430, 124);
            lstRooms.TabIndex = 8;
            // 
            // btnRemoveRoom
            // 
            btnRemoveRoom.Location = new Point(465, 135);
            btnRemoveRoom.Name = "btnRemoveRoom";
            btnRemoveRoom.Size = new Size(90, 30);
            btnRemoveRoom.TabIndex = 9;
            btnRemoveRoom.Text = "Remove";
            btnRemoveRoom.UseVisualStyleBackColor = true;
            btnRemoveRoom.Click += btnRemoveRoom_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(330, 445);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(150, 38);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Register Guest";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(500, 445);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(90, 38);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // GuestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(605, 500);
            Controls.Add(btnClose);
            Controls.Add(btnRegister);
            Controls.Add(grpRooms);
            Controls.Add(grpGuest);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GuestForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register Guest";
            Load += GuestForm_Load;
            grpGuest.ResumeLayout(false);
            grpGuest.PerformLayout();
            grpRooms.ResumeLayout(false);
            grpRooms.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpGuest;
        private Label lblGuestId;
        private TextBox txtGuestId;
        private Label lblGuestName;
        private TextBox txtGuestName;
        private Label lblContactNo;
        private TextBox txtContactNo;
        private GroupBox grpRooms;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblRoomNumber;
        private ComboBox cmbRoomNumber;
        private Label lblRate;
        private Label lblNights;
        private TextBox txtNights;
        private Button btnAddRoom;
        private ListBox lstRooms;
        private Button btnRemoveRoom;
        private Button btnRegister;
        private Button btnClose;
    }
}
