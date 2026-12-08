using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.Guest
{
    public class GuestRepository
    {
        private string dbcon = @"Server=WALEED\SQLEXPRESS;Database=HotelManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        public List<GuestModel> LoadData()
        {
            List<GuestModel> guests = new List<GuestModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    string query = "Select * from Guest";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string guestId = Convert.ToString(reader["GuestId"]);
                        string name = Convert.ToString(reader["GuestName"]);
                        string contact = reader["ContactNo"].ToString();
                        GuestModel g = new GuestModel(guestId, name, contact);
                        guests.Add(g);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return guests;
        }
        public bool SaveData(GuestModel g)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    string query = "Insert into Guest(GuestId,GuestName,ContactNo)" +
                        "values(@id,@name,@no)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", g.GuestId);
                    cmd.Parameters.AddWithValue("@name", g.GuestName);
                    cmd.Parameters.AddWithValue("@no", g.ContactNo);
                    con.Open();
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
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

        public bool UpdateData(GuestModel g)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    SqlCommand cmd = new SqlCommand(
                        "Update Guest set GuestName=@name, ContactNo=@no where GuestId=@id", con);
                    cmd.Parameters.AddWithValue("@id", g.GuestId);
                    cmd.Parameters.AddWithValue("@name", g.GuestName);
                    cmd.Parameters.AddWithValue("@no", g.ContactNo);
                    con.Open();
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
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

        public bool DeleteData(string id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(dbcon))
                {
                    SqlCommand cmd = new SqlCommand("Delete from Guest where GuestId=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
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
    }
}
