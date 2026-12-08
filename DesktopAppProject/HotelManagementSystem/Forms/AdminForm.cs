using HotelManagementSystem.Booking;
using HotelManagementSystem.Guest;
using HotelManagementSystem.Room;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace HotelManagementSystem.Forms
{
    public partial class AdminForm : Form
    {
        GuestService guestService = new GuestService();
        BookingService bookingService = new BookingService();
        RoomService roomService = new RoomService();

        public AdminForm()
        {
            InitializeComponent();
        }

        private void ShowGuests(List<GuestModel> guests)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Guest ID");
            table.Columns.Add("Guest Name");
            table.Columns.Add("Contact No");

            foreach (GuestModel guest in guests)
            {
                table.Rows.Add(guest.GuestId, guest.GuestName, guest.ContactNo);
            }

            dgvData.DataSource = table;
        }

        private void btnShowGuests_Click(object sender, EventArgs e)
        {
            ShowGuests(guestService.GetAllGuests());
        }

        private void btnSortGuests_Click(object sender, EventArgs e)
        {
            try
            {
                ShowGuests(guestService.SortGuestsById());
            }
            catch (FormatException)
            {
                MessageBox.Show("Guest ID must be a number to sort.");
            }
        }

        private void btnShowBookings_Click(object sender, EventArgs e)
        {
            List<BookingModel> bookings = bookingService.GetAllBookings();

            DataTable table = new DataTable();
            table.Columns.Add("Guest ID");
            table.Columns.Add("Room No");
            table.Columns.Add("Nights");

            foreach (BookingModel booking in bookings)
            {
                table.Rows.Add(booking.guestId, booking.roomNumber, booking.Nights);
            }

            dgvData.DataSource = table;
        }

        private void btnRoomAvailability_Click(object sender, EventArgs e)
        {
            List<RoomModel> rooms = roomService.GetAllRooms();

            DataTable table = new DataTable();
            table.Columns.Add("Room No");
            table.Columns.Add("Room Type");
            table.Columns.Add("Status");

            foreach (RoomModel room in rooms)
            {
                string status;

                if (bookingService.isRoomBooked(room.roomNumber))
                {
                    status = "Booked";
                }
                else
                {
                    status = "Available";
                }

                table.Rows.Add(room.roomNumber, room.roomType, status);
            }

            dgvData.DataSource = table;
        }

        private void btnRevenue_Click(object sender, EventArgs e)
        {
            double revenue = bookingService.CalculateRevenue();
            MessageBox.Show("Total Revenue: " + revenue);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtGuestId.Text.Trim();

            GuestModel guest = guestService.SearchGuest(id);

            if (guest != null)
            {
                txtGuestName.Text = guest.GuestName;
                txtContactNo.Text = guest.ContactNo;

                List<GuestModel> found = new List<GuestModel>();
                found.Add(guest);
                ShowGuests(found);
            }
            else
            {
                txtGuestName.Clear();
                txtContactNo.Clear();
                MessageBox.Show("Guest not found.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string id = txtGuestId.Text.Trim();

            GuestModel existingGuest = guestService.SearchGuest(id);

            if (existingGuest == null)
            {
                MessageBox.Show("Guest not found.");
                return;
            }

            string name = txtGuestName.Text.Trim();
            string contact = txtContactNo.Text.Trim();

            if (name == "" || contact == "")
            {
                MessageBox.Show("Please enter new name and contact number.");
                return;
            }

            GuestModel updatedGuest = new GuestModel(id, name, contact);
            guestService.UpdateGuest(updatedGuest);

            MessageBox.Show("Guest updated.");
            ShowGuests(guestService.GetAllGuests());
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            string id = txtGuestId.Text.Trim();

            DialogResult result = MessageBox.Show("Check-out guest " + id + "?", "Check-out", MessageBoxButtons.YesNo);

            if (result == DialogResult.No)
            {
                return;
            }

            if (bookingService.Checkout(id))
            {
                MessageBox.Show("Guest checked-out Successfully!");

                txtGuestId.Clear();
                txtGuestName.Clear();
                txtContactNo.Clear();
                ShowGuests(guestService.GetAllGuests());
            }
            else
            {
                MessageBox.Show("Guest not found.");
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
