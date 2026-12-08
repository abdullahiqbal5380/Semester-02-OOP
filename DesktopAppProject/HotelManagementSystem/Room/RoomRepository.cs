using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.Room
{
    public class RoomRepository
    {
        private string dbcon = @"Server=WALEED\SQLEXPRESS;Database=HotelManagementDB;Integrated Security=True;TrustServerCertificate=True;";
        public List<RoomModel> LoadData()
        {
            List<RoomModel> rooms = new List<RoomModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    string query = "Select * from Room";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        int roomno = Convert.ToInt32(reader["roomNumber"]);
                        string roomtype = reader["roomType"].ToString();
                        double roomrate = Convert.ToDouble(reader["roomRate"]);
                        RoomModel room = new RoomModel(roomno, roomtype, roomrate);
                        rooms.Add(room);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            return rooms;
        }
        public bool saveData(RoomModel room)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    string query = "Insert into Room (roomNumber,roomType,roomRate)" +
                        "Values(@roomNo,@roomtype,@roomRate)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@roomNo", room.roomNumber);
                    cmd.Parameters.AddWithValue("@roomtype", room.roomType);
                    cmd.Parameters.AddWithValue("@roomRate", room.roomRate);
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
        public bool SaveAllRooms(List<RoomModel> rooms)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    string query = "Insert into Room (roomNumber,roomType,roomRate)" +
                        "Values(@roomNo,@roomtype,@roomRate)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    foreach (RoomModel room in rooms)
                    {
                        cmd.Parameters.AddWithValue("@roomNo", room.roomNumber);
                        cmd.Parameters.AddWithValue("@roomtype", room.roomType);
                        cmd.Parameters.AddWithValue("@roomRate", room.roomRate);
                    }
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
        public RoomModel SearchRoom(int no)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    string query = "Select * from Room where roomNumber = @r";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@r", no);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        int roomno = Convert.ToInt32(reader["roomNumber"]);
                        string roomtype = reader["roomType"].ToString();
                        double roomrate = Convert.ToDouble(reader["roomRate"]);
                        RoomModel room = new RoomModel(roomno, roomtype, roomrate);
                        return room;
                    }
                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return null;
        }
    }
}
