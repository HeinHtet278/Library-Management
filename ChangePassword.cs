using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library_Management.dbconnection;
using MySql.Data.MySqlClient;
using Library_Management.Class;
using Library_Management.Repository;

namespace Library_Management
{
    public partial class ChangePassword : UserControl
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private bool currentPasswordVisible = false;
        private bool newPasswordVisible = false;
        private bool confirmPasswordVisible = false;


        public ChangePassword()
        {
            InitializeComponent();
        }

        // Clear the fields
        private void ClearFields()
        {
            txtCPCurrentPassword.Clear();
            txtCPNewPassword.Clear();
            txtCPConfirmPassword.Clear();
        }

        private void cpCPCurrentPassword_Click(object sender, EventArgs e)
        {
            if (txtCPCurrentPassword.UseSystemPasswordChar)
            {
                txtCPCurrentPassword.UseSystemPasswordChar = false; // Show password
            }
            else
            {
                txtCPCurrentPassword.UseSystemPasswordChar = true; // Hide password
            }
        }

        private void cpCPNewPassword_Click(object sender, EventArgs e)
        {
            if (txtCPNewPassword.UseSystemPasswordChar)
            {
                txtCPNewPassword.UseSystemPasswordChar = false; // Show password
            }
            else
            {
                txtCPNewPassword.UseSystemPasswordChar = true; // Hide password
            }
        }

        private void cpCPConfirmPassword_Click(object sender, EventArgs e)
        {
            if (txtCPConfirmPassword.UseSystemPasswordChar)
            {
                txtCPConfirmPassword.UseSystemPasswordChar = false; // Show password
            }
            else
            {
                txtCPConfirmPassword.UseSystemPasswordChar = true; // Hide password
            }
        }

        private void btnCPChange_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCPCurrentPassword.Text.Trim();
            string newPassword = txtCPNewPassword.Text.Trim();
            string confirmPassword = txtCPConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("All fields must be filled.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New password and confirm password do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate current password
            if (!_userRepo.ValidateCurrentPassword(currentPassword))
            {
                MessageBox.Show("Current password is incorrect.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Update password
            if (_userRepo.UpdatePassword(newPassword))
            {
                MessageBox.Show("Password updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("An error occurred while updating the password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
