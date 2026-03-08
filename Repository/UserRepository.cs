using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library_Management.dbconnection;
using Library_Management.Class;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Generators;
using System.Security.Cryptography;

namespace Library_Management.Repository
{
    public class UserRepository
    {
        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Convert the password string into byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convert byte array back to string
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));  // Convert byte to hexadecimal
                }
                return builder.ToString();
            }
        }

        // Validate the current password
        public bool ValidateCurrentPassword(string currentPassword)
        {
            int userId = Session.UserId;

            if (userId <= 0)
            {
                MessageBox.Show("User is not logged in.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string query = "SELECT password FROM users WHERE userId = @userId LIMIT 1";

            using (MySqlConnection conn = Dbconnection.GetConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string storedHashPassword = result.ToString(); // This is the hashed password from the database

                        // Verify the entered password by hashing it and comparing it with the stored hash
                        string hashedEnteredPassword = HashPassword(currentPassword);
                        if (hashedEnteredPassword == storedHashPassword)
                        {
                            return true; // Password matches
                        }
                        else
                        {
                            MessageBox.Show("Current password is incorrect.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
            }
            return false; // Password does not match
        }

        // Method to update the password
        public bool UpdatePassword(string newPassword)
        {
            int userId = Session.UserId;

            if (userId <= 0)
            {
                MessageBox.Show("User is not logged in.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Hash the new password
            string hashedPassword = HashPassword(newPassword);

            string query = "UPDATE users SET password = @password WHERE userId = @userId";

            using (MySqlConnection conn = Dbconnection.GetConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@password", hashedPassword);
                    cmd.Parameters.AddWithValue("@userId", userId);

                    int result = cmd.ExecuteNonQuery();

                    return result > 0; // If rows affected, password update was successful
                }
            }
        }

    }
}
