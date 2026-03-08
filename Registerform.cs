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
using Library_Management.Class;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.Logging;
using System.Xml.Linq;

namespace Library_Management
{
    public partial class fmRegisterForm : Form
    {
        private bool showPassword = false;
        private bool showConfirmPassword = false;
        public fmRegisterForm()
        {
            InitializeComponent();
        }

        private void linklbSigIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fmlogin login = new fmlogin();
            login.Show();
            this.Hide();
        }

        private void cpRegisterFormclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private bool IsValidPassword(string password)
        {
            // Minimum 8 characters, at least 1 letter, 1 number, 1 special character
            string pattern = @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]{8,}$";
            return Regex.IsMatch(password, pattern);
        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
        private void btnRegisterFormSignUp_Click(object sender, EventArgs e)
        {
            string fullName = txtRegisterFormFullname.Text.Trim();
            string userName = txtRegisterFormUsername.Text.Trim();
            string email = txtRegisterFormEmail.Text.Trim();
            string password = txtRegisterFormPassword.Text;
            string confirmPassword = txtRegisterFormConfrimPassword.Text;

            // FullName Check 
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Full name is required!");
                txtRegisterFormFullname.Focus();
                return;
            }

            // UserName Check
            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("User name is required!");
                txtRegisterFormUsername.Focus();
                return;
            }

            // Email Check
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Email is required!");
                txtRegisterFormEmail.Focus();
                return;
            }

            // Email Format Check
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address!");
                txtRegisterFormEmail.Focus();
                return;
            }

            // Password Check
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password is required!");
                txtRegisterFormPassword.Focus();
                return;
            }

            // Confirm Password Check
            if (string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Confirm password is required!");
                txtRegisterFormConfrimPassword.Focus();
                return;
            }

            // Password Match Check
            if (password != confirmPassword)
            {
                MessageBox.Show("Password and Confirm Password do not match!");
                txtRegisterFormConfrimPassword.Focus();
                return;
            }

            // Password Strength Check
            if (!IsValidPassword(password))
            {
                MessageBox.Show(
                    "Password must be at least 8 characters long\n" +
                    "and include:\n" +
                    "- Letter\n" +
                    "- Number\n" +
                    "- Special Character"
                );
                txtRegisterFormPassword.Focus();
                return;
            }

            // Hash Password
            string hashedPassword = PasswordHelper.HashPassword(password);
            MySqlConnection conn = Dbconnection.GetConnection();

            try
            {
                conn.Open();
                string query = "INSERT INTO users (fullName, userName, email, password) VALUES (@fullName, @userName, @email, @password)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fullName", fullName);
                cmd.Parameters.AddWithValue("@userName", userName);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", hashedPassword);

                cmd.ExecuteNonQuery();
                CustomRegisterMessageBox.Show("Registration Successful!");

                // Clear Fields after successful registration
                txtRegisterFormFullname.Clear();
                txtRegisterFormUsername.Clear();
                txtRegisterFormEmail.Clear();
                txtRegisterFormPassword.Clear();
                txtRegisterFormConfrimPassword.Clear();

                this.Hide();
                fmlogin loginForm = new fmlogin();
                loginForm.Show();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    MessageBox.Show("Email already exists!");
                else
                    MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void fmRegisterForm_Load(object sender, EventArgs e)
        {
            txtRegisterFormPassword.UseSystemPasswordChar = true;
            txtRegisterFormConfrimPassword.UseSystemPasswordChar = true;
        }

        private void cpRegisterFormShowPassword_Click(object sender, EventArgs e)
        {
            showPassword = !showPassword;
            txtRegisterFormPassword.UseSystemPasswordChar = !showPassword;
        }

        private void cpRegisterFormShowPassword1_Click(object sender, EventArgs e)
        {
            showConfirmPassword = !showConfirmPassword;
            txtRegisterFormConfrimPassword.UseSystemPasswordChar = !showConfirmPassword;
        }



        

        private void lblRegisterClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
