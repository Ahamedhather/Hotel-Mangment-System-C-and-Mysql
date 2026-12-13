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
    public partial class Registeration : Form
    {
        // MySQL connection string
        string connectionString = "server=localhost;database=hotel;username=root;password=;";
        public Registeration()
        {
            InitializeComponent();
            LoadDataIntoGrid();


        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO guests (name, national_id, nationality, address, mobile_number, " +
                                   "gender, bed, room_type, room_number, price, check_in, date_of_birth) " +
                                   "VALUES (@name, @national_id, @nationality, @address, @mobile_number, @gender, " +
                                   "@bed, @room_type, @room_number, @price, @check_in, @date_of_birth)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@national_id", txtNationalID.Text);
                        cmd.Parameters.AddWithValue("@nationality", txtNationality.Text);
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@mobile_number", txtMobileNumber.Text);
                        cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@bed", cmbBed.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@room_type", cmbRoomType.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@room_number", cmbRoomNumber.Text);
                        cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                        cmd.Parameters.AddWithValue("@check_in", dtpCheckIn.Value);
                        cmd.Parameters.AddWithValue("@date_of_birth", dtpDOB.Value);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Room allocated successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            ClearFields();
            LoadDataIntoGrid();
        }


        private void LoadDataIntoGrid()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM guests";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dvgregi.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE guests SET name = @name, national_id = @national_id, nationality = @nationality, " +
                                   "address = @address, mobile_number = @mobile_number, gender = @gender, " +
                                   "bed = @bed, room_type = @room_type, room_number = @room_number, price = @price, " +
                                   "check_in = @check_in, date_of_birth = @date_of_birth WHERE national_id = @national_id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@national_id", txtNationalID.Text);
                        cmd.Parameters.AddWithValue("@nationality", txtNationality.Text);
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@mobile_number", txtMobileNumber.Text);
                        cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@bed", cmbBed.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@room_type", cmbRoomType.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@room_number", cmbRoomNumber.Text);
                        cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                        cmd.Parameters.AddWithValue("@check_in", dtpCheckIn.Value);
                        cmd.Parameters.AddWithValue("@date_of_birth", dtpDOB.Value);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record updated successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            ClearFields();
            LoadDataIntoGrid();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM guests WHERE national_id = @national_id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@national_id", txtNationalID.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record deleted successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            ClearFields();

            LoadDataIntoGrid();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }


        private void BindParameters(MySqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@nationalID", txtNationalID.Text);
            cmd.Parameters.AddWithValue("@nationality", txtNationality.Text);
            cmd.Parameters.AddWithValue("@address", txtAddress.Text);
            cmd.Parameters.AddWithValue("@mobile", txtMobileNumber.Text);
            cmd.Parameters.AddWithValue("@price", txtPrice.Text);
            cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem?.ToString());
            cmd.Parameters.AddWithValue("@bed", cmbBed.SelectedItem?.ToString());
            cmd.Parameters.AddWithValue("@roomType", cmbRoomType.SelectedItem?.ToString());
            cmd.Parameters.AddWithValue("@roomNumber", cmbRoomNumber.Text);
            cmd.Parameters.AddWithValue("@checkIn", dtpCheckIn.Value);
            cmd.Parameters.AddWithValue("@dob", dtpDOB.Value);
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtNationalID.Clear();
            txtNationality.Clear();
            txtAddress.Clear();
            txtMobileNumber.Clear();
            txtPrice.Clear();
            cmbGender.SelectedIndex = -1;
            cmbBed.SelectedIndex = -1;
            cmbRoomType.SelectedIndex = -1;
            cmbRoomNumber.Clear();
            dtpCheckIn.Value = DateTime.Now;
            dtpDOB.Value = DateTime.Now;
        }
        private void dvgregi_CellClick(object sender, DataGridViewCellEventArgs e)
        {// Ensure the user clicks on a valid row
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgregi.Rows[e.RowIndex];

                // Populate form fields with selected row data
                txtName.Text = row.Cells["name"].Value.ToString();
                txtNationalID.Text = row.Cells["national_id"].Value.ToString();
                txtNationality.Text = row.Cells["nationality"].Value.ToString();
                txtAddress.Text = row.Cells["address"].Value.ToString();
                txtMobileNumber.Text = row.Cells["mobile_number"].Value.ToString();
                cmbGender.SelectedItem = row.Cells["gender"].Value.ToString();
                cmbBed.SelectedItem = row.Cells["bed"].Value?.ToString() ?? "";
                cmbRoomType.SelectedItem = row.Cells["room_type"].Value?.ToString() ?? "";
                cmbRoomNumber.Text = row.Cells["room_number"].Value.ToString();
                txtPrice.Text = row.Cells["price"].Value.ToString();
                dtpCheckIn.Value = Convert.ToDateTime(row.Cells["check_in"].Value);
                dtpDOB.Value = Convert.ToDateTime(row.Cells["date_of_birth"].Value);
            }

        }

        private void Registeration_Load(object sender, EventArgs e)
        {
            LoadDataIntoGrid();
        }

        private void LoadRoomTypes()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT room_type FROM rooms"; // Assuming 'rooms' table has room types
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbRoomType.Items.Add(reader.GetString("room_type"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room types: " + ex.Message);
            }
        }

      
        private void cmbRoomNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
