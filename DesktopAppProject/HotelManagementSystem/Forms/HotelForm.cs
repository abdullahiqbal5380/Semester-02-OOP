using System;
using System.Windows.Forms;

namespace HotelManagementSystem.Forms
{
    public partial class HotelForm : Form
    {
        int attempts = 0;

        public HotelForm()
        {
            InitializeComponent();
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "admin123")
            {
                MessageBox.Show("Login successful!");

                attempts = 0;
                txtUsername.Clear();
                txtPassword.Clear();

                AdminForm adminForm = new AdminForm();
                this.Hide();
                adminForm.ShowDialog();
                this.Show();
            }
            else
            {
                attempts++;

                if (attempts >= 3)
                {
                    MessageBox.Show("Maximum attempts reached.");
                    attempts = 0;
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                }

                txtPassword.Clear();
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            GuestForm guestForm = new GuestForm();
            guestForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thank you for visiting!");
            this.Close();
        }
    }
}
