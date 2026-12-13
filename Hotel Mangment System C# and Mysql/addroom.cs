using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Mangment_System_C__and_Mysql
{
    public partial class addroom : Form
    {

        private MySqlConnection conn;
        // MySQL connection string
        string connectionString = "server=localhost;database=hotel;username=root;password=;";
        public addroom()
        {
            InitializeComponent();
            LoadRoomData(); // Now call LoadRoomData
           
            
        }



        private void LoadRoomData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM rooms";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    guna2DataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO rooms (RoomNumber, RoomType, BedType, Price) VALUES (@RoomNumber, @RoomType, @BedType, @Price)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);
                    cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@BedType", cmbBedType.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Room added successfully.");
                    LoadRoomData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void ClearFields()
        {
            txtRoomNumber.Clear();
            cmbRoomType.SelectedIndex = -1;
            cmbBedType.SelectedIndex = -1;
            txtPrice.Clear();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM rooms WHERE RoomNumber=@RoomNumber";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Room deleted successfully.");
                    LoadRoomData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];
                txtRoomNumber.Text = row.Cells["RoomNumber"].Value.ToString();
                cmbRoomType.Text = row.Cells["RoomType"].Value.ToString();
                cmbBedType.Text = row.Cells["BedType"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Please select a room to update.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE rooms SET RoomType=@RoomType, BedType=@BedType, Price=@Price WHERE RoomNumber=@RoomNumber";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);
                    cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@BedType", cmbBedType.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Room updated successfully.");
                    ClearFields();
                    LoadRoomData(); // Refresh DataGridView after update
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
