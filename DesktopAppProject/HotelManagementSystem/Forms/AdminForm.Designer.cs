namespace HotelManagementSystem.Forms
{
    partial class AdminForm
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
            pnlButtons = new Panel();
            btnShowGuests = new Button();
            btnSortGuests = new Button();
            btnShowBookings = new Button();
            btnRoomAvailability = new Button();
            btnRevenue = new Button();
            btnLogout = new Button();
            grpGuest = new GroupBox();
            lblGuestId = new Label();
            txtGuestId = new TextBox();
            lblGuestName = new Label();
            txtGuestName = new TextBox();
            lblContactNo = new Label();
            txtContactNo = new TextBox();
            btnSearch = new Button();
            btnUpdate = new Button();
            btnCheckout = new Button();
            dgvData = new DataGridView();
            pnlButtons.SuspendLayout();
            grpGuest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnShowGuests);
            pnlButtons.Controls.Add(btnSortGuests);
            pnlButtons.Controls.Add(btnShowBookings);
            pnlButtons.Controls.Add(btnRoomAvailability);
            pnlButtons.Controls.Add(btnRevenue);
            pnlButtons.Controls.Add(btnLogout);
            pnlButtons.Dock = DockStyle.Left;
            pnlButtons.Location = new Point(0, 0);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(190, 540);
            pnlButtons.TabIndex = 0;
            // 
            // btnShowGuests
            // 
            btnShowGuests.Location = new Point(15, 20);
            btnShowGuests.Name = "btnShowGuests";
            btnShowGuests.Size = new Size(160, 38);
            btnShowGuests.TabIndex = 0;
            btnShowGuests.Text = "Show All Guests";
            btnShowGuests.UseVisualStyleBackColor = true;
            btnShowGuests.Click += btnShowGuests_Click;
            // 
            // btnSortGuests
            // 
            btnSortGuests.Location = new Point(15, 70);
            btnSortGuests.Name = "btnSortGuests";
            btnSortGuests.Size = new Size(160, 38);
            btnSortGuests.TabIndex = 1;
            btnSortGuests.Text = "Sort Guests by ID";
            btnSortGuests.UseVisualStyleBackColor = true;
            btnSortGuests.Click += btnSortGuests_Click;
            // 
            // btnShowBookings
            // 
            btnShowBookings.Location = new Point(15, 120);
            btnShowBookings.Name = "btnShowBookings";
            btnShowBookings.Size = new Size(160, 38);
            btnShowBookings.TabIndex = 2;
            btnShowBookings.Text = "Show All Bookings";
            btnShowBookings.UseVisualStyleBackColor = true;
            btnShowBookings.Click += btnShowBookings_Click;
            // 
            // btnRoomAvailability
            // 
            btnRoomAvailability.Location = new Point(15, 170);
            btnRoomAvailability.Name = "btnRoomAvailability";
            btnRoomAvailability.Size = new Size(160, 38);
            btnRoomAvailability.TabIndex = 3;
            btnRoomAvailability.Text = "Room Availability";
            btnRoomAvailability.UseVisualStyleBackColor = true;
            btnRoomAvailability.Click += btnRoomAvailability_Click;
            // 
            // btnRevenue
            // 
            btnRevenue.Location = new Point(15, 220);
            btnRevenue.Name = "btnRevenue";
            btnRevenue.Size = new Size(160, 38);
            btnRevenue.TabIndex = 4;
            btnRevenue.Text = "Revenue Report";
            btnRevenue.UseVisualStyleBackColor = true;
            btnRevenue.Click += btnRevenue_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(15, 300);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(160, 38);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // grpGuest
            // 
            grpGuest.Controls.Add(lblGuestId);
            grpGuest.Controls.Add(txtGuestId);
            grpGuest.Controls.Add(lblGuestName);
            grpGuest.Controls.Add(txtGuestName);
            grpGuest.Controls.Add(lblContactNo);
            grpGuest.Controls.Add(txtContactNo);
            grpGuest.Controls.Add(btnSearch);
            grpGuest.Controls.Add(btnUpdate);
            grpGuest.Controls.Add(btnCheckout);
            grpGuest.Dock = DockStyle.Top;
            grpGuest.Location = new Point(190, 0);
            grpGuest.Name = "grpGuest";
            grpGuest.Size = new Size(710, 110);
            grpGuest.TabIndex = 1;
            grpGuest.TabStop = false;
            grpGuest.Text = "Guest Record";
            // 
            // lblGuestId
            // 
            lblGuestId.AutoSize = true;
            lblGuestId.Location = new Point(15, 30);
            lblGuestId.Name = "lblGuestId";
            lblGuestId.Size = new Size(57, 15);
            lblGuestId.TabIndex = 0;
            lblGuestId.Text = "Guest ID:";
            // 
            // txtGuestId
            // 
            txtGuestId.Location = new Point(85, 27);
            txtGuestId.Name = "txtGuestId";
            txtGuestId.Size = new Size(110, 23);
            txtGuestId.TabIndex = 1;
            // 
            // lblGuestName
            // 
            lblGuestName.AutoSize = true;
            lblGuestName.Location = new Point(215, 30);
            lblGuestName.Name = "lblGuestName";
            lblGuestName.Size = new Size(42, 15);
            lblGuestName.TabIndex = 2;
            lblGuestName.Text = "Name:";
            // 
            // txtGuestName
            // 
            txtGuestName.Location = new Point(265, 27);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(150, 23);
            txtGuestName.TabIndex = 3;
            // 
            // lblContactNo
            // 
            lblContactNo.AutoSize = true;
            lblContactNo.Location = new Point(435, 30);
            lblContactNo.Name = "lblContactNo";
            lblContactNo.Size = new Size(68, 15);
            lblContactNo.TabIndex = 4;
            lblContactNo.Text = "Contact No:";
            // 
            // txtContactNo
            // 
            txtContactNo.Location = new Point(510, 27);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(130, 23);
            txtContactNo.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(85, 65);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 30);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(205, 65);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 30);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.Location = new Point(325, 65);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(110, 30);
            btnCheckout.TabIndex = 8;
            btnCheckout.Text = "Check-out";
            btnCheckout.UseVisualStyleBackColor = true;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Dock = DockStyle.Fill;
            dgvData.Location = new Point(190, 110);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(710, 430);
            dgvData.TabIndex = 2;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 540);
            Controls.Add(dgvData);
            Controls.Add(grpGuest);
            Controls.Add(pnlButtons);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Menu";
            pnlButtons.ResumeLayout(false);
            grpGuest.ResumeLayout(false);
            grpGuest.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlButtons;
        private Button btnShowGuests;
        private Button btnSortGuests;
        private Button btnShowBookings;
        private Button btnRoomAvailability;
        private Button btnRevenue;
        private Button btnLogout;
        private GroupBox grpGuest;
        private Label lblGuestId;
        private TextBox txtGuestId;
        private Label lblGuestName;
        private TextBox txtGuestName;
        private Label lblContactNo;
        private TextBox txtContactNo;
        private Button btnSearch;
        private Button btnUpdate;
        private Button btnCheckout;
        private DataGridView dgvData;
    }
}
