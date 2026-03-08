using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using Library_Management.dbconnection;
using Library_Management.Class;
using MySqlX.XDevAPI;
using System.DirectoryServices.ActiveDirectory;
namespace Library_Management
{
    public partial class fmlogin : Form
    {
        private bool isPasswordVisible = false;

        public fmlogin()
        {
            InitializeComponent();
        }

        private void cpLoginClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cpShowPassword_Click(object sender, EventArgs e)
        {

            isPasswordVisible = !isPasswordVisible;
            txtLoginPassword.UseSystemPasswordChar = !isPasswordVisible;
        }

        private void btnLogin1_Click(object sender, EventArgs e)
        {
            string email = txtLoginEmail.Text.Trim();
            string passwordHash = PasswordHelper.HashPassword(txtLoginPassword.Text);

            using MySqlConnection conn = Dbconnection.GetConnection();

            try
            {
                conn.Open();

                string query = @"SELECT userId, userName, fullName 
                                 FROM users 
                                 WHERE email=@Email AND password=@Password 
                                 LIMIT 1;";

                using MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", passwordHash);

                using MySqlDataReader reader = cmd.ExecuteReader();
                
                if (reader.Read())
                {
                    // Set session variables based on the database schema
                    Class.Session.UserId = Convert.ToInt32(reader["userId"]);
                    Class.Session.UserName = reader["userName"].ToString();
                    Class.Session.FullName = reader["fullName"].ToString();
                    MessageBox.Show($"UserId: {Class.Session.UserId}, UserName: {Class.Session.UserName}, FullName: {Class.Session.FullName}");

                    // Hide login form and show main form
                    this.Hide();  
                    new fmMainForm().Show();
                }
                else
                {
                    MessageBox.Show("Invalid Email or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Login Error");
            }
            finally
            {
                conn.Close();
            }
        }

        private void fmlogin_Load(object sender, EventArgs e)
        {

            txtLoginPassword.UseSystemPasswordChar = true;
        }

        private void linklbSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Open Register Form
            fmRegisterForm register = new fmRegisterForm();
            register.Show();

            // Hide Login Form
            this.Hide();
        }

        private void lblLoginClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
