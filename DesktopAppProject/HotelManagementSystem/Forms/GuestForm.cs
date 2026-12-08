using HotelManagementSystem.Booking;
using HotelManagementSystem.Guest;
using HotelManagementSystem.Room;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HotelManagementSystem.Forms
{
    public partial class GuestForm : Form
    {
        GuestService guestService = new GuestService();
        BookingService bookingService = new BookingService();
        RoomService roomService = new RoomService();

        List<int> roomNumbers = new List<int>();
        List<int> nightsList = new List<int>();

        public GuestForm()
        {
            InitializeComponent();
        }

        private void GuestForm_Load(object sender, EventArgs e)
        {
            cmbRoomType.SelectedIndex = 0;
        }

        private void LoadRooms()
        {
            cmbRoomNumber.Items.Clear();
            lblRate.Text = "";

            List<RoomModel> rooms = roomService.GetAllRooms();

            foreach (RoomModel room in rooms)
            {
                if (room.roomType == cmbRoomType.Text && !bookingService.isRoomBooked(room.roomNumber) && !roomNumbers.Contains(room.roomNumber))
                {
                    cmbRoomNumber.Items.Add(room.roomNumber);
                }
            }

            if (cmbRoomNumber.Items.Count > 0)
            {
                cmbRoomNumber.SelectedIndex = 0;
            }
        }

        private void cmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void cmbRoomNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRoomNumber.SelectedItem == null)
            {
                lblRate.Text = "";
                return;
            }

            int roomNumber = Convert.ToInt32(cmbRoomNumber.SelectedItem);
            RoomModel room = roomService.SearchRoom(roomNumber);

            if (room != null)
            {
                lblRate.Text = "Rate per night: Rs. " + room.roomRate;
            }
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            if (cmbRoomNumber.SelectedItem == null)
            {
                MessageBox.Show("No available rooms of this type.");
                return;
            }

            int nights;

            if (!int.TryParse(txtNights.Text, out nights) || nights <= 0)
            {
                MessageBox.Show("Enter a valid number of nights.");
                return;
            }

            int roomNumber = Convert.ToInt32(cmbRoomNumber.SelectedItem);

            roomNumbers.Add(roomNumber);
            nightsList.Add(nights);
            lstRooms.Items.Add("Room " + roomNumber + " (" + cmbRoomType.Text + ") - " + nights + " nights");

            txtNights.Clear();
            LoadRooms();
        }

        private void btnRemoveRoom_Click(object sender, EventArgs e)
        {
            int index = lstRooms.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Select a room from the list first.");
                return;
            }

            roomNumbers.RemoveAt(index);
            nightsList.RemoveAt(index);
            lstRooms.Items.RemoveAt(index);

            LoadRooms();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string id = txtGuestId.Text.Trim();
            string name = txtGuestName.Text.Trim();
            string contact = txtContactNo.Text.Trim();

            if (id == "" || name == "" || contact == "")
            {
                MessageBox.Show("Please fill all guest details.");
                return;
            }

            int number;

            if (!int.TryParse(id, out number))
            {
                MessageBox.Show("Guest ID must be a number.");
                return;
            }

            if (guestService.SearchGuest(id) != null)
            {
                MessageBox.Show("This Guest ID already exists!");
                return;
            }

            if (roomNumbers.Count == 0)
            {
                MessageBox.Show("Please add at least one room.");
                return;
            }

            GuestModel guest = new GuestModel(id, name, contact);
            guestService.AddGuest(guest);

            int booked = 0;

            for (int i = 0; i < roomNumbers.Count; i++)
            {
                BookingModel booking = new BookingModel(id, roomNumbers[i], nightsList[i]);

                if (bookingService.Booking(booking))
                {
                    booked++;
                }
            }

            if (booked == roomNumbers.Count)
            {
                MessageBox.Show("Guest registered and room booked successfully.");
            }
            else
            {
                MessageBox.Show("Guest registered but only " + booked + " of " + roomNumbers.Count + " rooms were booked.");
            }

            ClearForm();
        }

        private void ClearForm()
        {
            txtGuestId.Clear();
            txtGuestName.Clear();
            txtContactNo.Clear();
            txtNights.Clear();

            roomNumbers.Clear();
            nightsList.Clear();
            lstRooms.Items.Clear();

            LoadRooms();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
