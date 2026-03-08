using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlX.XDevAPI;
using Library_Management.Class;
using MySql.Data.MySqlClient;
using Library_Management.dbconnection;

namespace Library_Management
{
    public partial class fmMainForm : Form
    {
        public fmMainForm()
        {
            InitializeComponent();
        }

        private void lblMainClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void fmMainForm_Load(object sender, EventArgs e)
        {
            MessageBox.Show($"Session UserName: {Class.Session.UserName}");

            lblMainFormUserName.Text = Class.Session.UserName;

            // default page
            OpenUserControl(new Dashboard());
        }
        private void OpenUserControl(UserControl uc)
        {
            panelShow.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelShow.Controls.Add(uc);
            uc.BringToFront();
        }
        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            OpenUserControl(new Dashboard());
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            OpenUserControl(new Add_Books());
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            OpenUserControl(new IssueBook());
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ReturnBooks());
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            // Optional confirmation
            DialogResult result = MessageBox.Show(
        "Are you sure you want to logout?",
        "Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.No)
                return;

            // Clear session
            Class.Session.Clear();

            // Open Login form
            fmlogin login = new fmlogin();
            login.Show();

            // Close main form
            this.Close();
        }

        private void btnMainFormSB_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ViewBook());
        }



        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            OpenUserControl(new ChangePassword());
        }

        private void btnMemberShip_Click(object sender, EventArgs e)
        {
            OpenUserControl(new Membership());
        }

        private void lblMainFormUserName_Click(object sender, EventArgs e)
        {

        }

        private void panelShow_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
