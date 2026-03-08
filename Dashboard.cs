using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Library_Management.dbconnection;

namespace Library_Management
{
    public partial class Dashboard : UserControl
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardCounts();
        }
        public void LoadDashboardCounts()
        {
            try
            {
                using MySqlConnection conn = Dbconnection.GetConnection();
                conn.Open();

                // 1) Available Books = SUM(Quantity) from 'books' table
                using (MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM books;", conn))
                {
                    lblDashboardAB.Text = cmd.ExecuteScalar().ToString();
                }

                // 2) Issued Books = count of 'ISSUED' status from 'book_issues' table
                using (MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM book_issues WHERE status='ISSUED';", conn))
                {
                    lblDashboardIB.Text = cmd.ExecuteScalar().ToString();  // Count the issued books
                }

                // 3) Returned Books = count of 'RETURNED' status from 'book_issues' table
                using (MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM book_issues WHERE status='RETURNED';", conn))
                {
                    lblDashboardRB.Text = cmd.ExecuteScalar().ToString();  // Count the returned books
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Dashboard Error");
            }
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
