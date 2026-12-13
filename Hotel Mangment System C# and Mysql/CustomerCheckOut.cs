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
    public partial class CustomerCheckOut : Form
    {

        string connectionString = "server=localhost;database=hotel;username=root;password=;";
        private MySqlConnection conn;
        public CustomerCheckOut()
        {
            InitializeComponent();
            txtSearchName.TextChanged += new EventHandler(guna2TextBox1_TextChanged);
            LoadCheckoutData(); // Load all data into DataGridView initially
        }

        private void ClearFields()
        {
            txtCustomerName.Clear();
            txtRoomNumber.Clear();
            dtpCheckoutDate.Value = DateTime.Now;
        }


        private void LoadCheckoutData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM CustomerCheckOutTbl";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgvCheckoutRecords.DataSource = table; // Assuming you have a DataGridView named dgvCheckoutRecords
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text; // TextBox for customer name
            int roomNumber;
            DateTime checkoutDate = dtpCheckoutDate.Value; // DateTimePicker for checkout date

            // Ensure valid room number and data input
            if (!string.IsNullOrEmpty(customerName) && int.TryParse(txtRoomNumber.Text, out roomNumber) && roomNumber > 0)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "INSERT INTO CustomerCheckOutTbl (CustomerName, RoomNumber, CheckOutDate) VALUES (@CustomerName, @RoomNumber, @CheckOutDate)";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@CustomerName", customerName);
                        cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
                        cmd.Parameters.AddWithValue("@CheckOutDate", checkoutDate);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Customer checked out successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    LoadCheckoutData();
                    ClearFields();
                }
            }
            else
            {
                MessageBox.Show("Please fill in all the details.");
            }
        }


        private void SearchCustomerByName(string name)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM CustomerCheckOutTbl WHERE CustomerName LIKE @CustomerName";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerName", "%" + name + "%");

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvCheckoutRecords.DataSource = table; // Assuming your DataGridView is named dgvCheckoutRecords
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            string searchName = txtSearchName.Text; // TextBox where user enters the name to search
            SearchCustomerByName(searchName);
        }
    }
}
