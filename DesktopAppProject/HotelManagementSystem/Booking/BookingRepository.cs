using HotelManagementSystem.Room;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.Booking
{
    public class BookingRepository
    {
        private string dbcon = @"Server=WALEED\SQLEXPRESS;Database=HotelManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        public List<BookingModel> LoadData()
        {
            List<BookingModel> bookings = new List<BookingModel>();
            try
            {

                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    string query = "Select * from Booking";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string id = reader["guestid"].ToString();
                        int roomno = Convert.ToInt32(reader["roomNumber"]);
                        int nights = Convert.ToInt32(reader["Nights"]);
                        BookingModel b = new BookingModel(id, roomno, nights);
                        bookings.Add(b);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return bookings;
        }
        public bool SaveData(BookingModel b)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    string query = "Insert into Booking (guestid,roomNumber,Nights)" +
                        "Values(@id,@rno,@nights)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", b.guestId);
                    cmd.Parameters.AddWithValue("@rno", b.roomNumber);
                    cmd.Parameters.AddWithValue("@nights", b.Nights);
                    con.Open();
                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.Message);
            }
            return false;
        }

        public bool DeleteByGuest(string guestId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    SqlCommand cmd = new SqlCommand("Delete from Booking where guestid=@id", con);
                    cmd.Parameters.AddWithValue("@id", guestId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) 
            { 
                MessageBox.Show(ex.Message); 
            }
            return false;
        }
    }   
}
