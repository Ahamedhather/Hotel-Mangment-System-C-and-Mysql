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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        public void loadform(object Form)
        {
            if (this.childpanal.Controls.Count > 0)
                this.childpanal.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.childpanal.Controls.Add(f);
            this.childpanal.Tag = f;
            f.Show();
        }

        private void btnRegisteration_Click(object sender, EventArgs e)
        {
            loadform(new Registeration());
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            loadform(new addroom());
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            loadform(new Employee());
        }

        private void btnCustomerCheckOut_Click(object sender, EventArgs e)
        {
            loadform(new CustomerCheckOut());
        }

        private void guna2PictureBox5_Click(object sender, EventArgs e)
        {
            loadform(new CustomersForm());
        }

        private void btnCustomerDetails_Click(object sender, EventArgs e)
        {
            loadform(new CustomersForm());
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Show the Login form
            login loginForm = new login();
            loginForm.Show();

            // Optional: Close the current form after showing login
            this.Close();
        }
    }
}
