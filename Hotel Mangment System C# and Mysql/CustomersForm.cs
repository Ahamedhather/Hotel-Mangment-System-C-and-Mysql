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
    public partial class CustomersForm : Form
    {
        string connectionString = "server=localhost;database=hotel;username=root;password=;";
        public CustomersForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("INSERT INTO customers (full_name, national_id, nationality, address, phone_number, gender, email, date_of_birth) VALUES (@FullName, @NationalID, @Nationality, @Address, @PhoneNumber, @Gender, @Email, @DateOfBirth)", conn);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text);
                cmd.Parameters.AddWithValue("@Nationality", txtNationality.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                cmd.Parameters.AddWithValue("@Gender", cbGender.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateOfBirth.Value);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer added successfully!");
                LoadCustomers();
            }

        }
    

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;

            int customerId = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["customer_id"].Value);
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("UPDATE customers SET full_name = @FullName, national_id = @NationalID, nationality = @Nationality, address = @Address, phone_number = @PhoneNumber, gender = @Gender, email = @Email, date_of_birth = @DateOfBirth WHERE customer_id = @CustomerID", conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text);
                cmd.Parameters.AddWithValue("@Nationality", txtNationality.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                cmd.Parameters.AddWithValue("@Gender", cbGender.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateOfBirth.Value);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer updated successfully!");
                LoadCustomers();
            }
        }

        private void LoadCustomers()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT * FROM customers", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvCustomers.DataSource = dt;
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;

            int customerId = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["customer_id"].Value);
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("DELETE FROM customers WHERE customer_id = @CustomerID", conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer deleted successfully!");
                LoadCustomers();
            }
        }

       
    }
}
