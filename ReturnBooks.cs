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
using Library_Management.Repository;
using Library_Management.Class;

namespace Library_Management
{
    public partial class ReturnBooks : UserControl
    {
        private readonly BookIssueRepository _repo = new BookIssueRepository();
        private int selectedIssueId = 0;
        public ReturnBooks()
        {
            InitializeComponent();
            dgvRB.CellContentClick += dgvRB_CellContentClick;
        }

        private void ReturnBooks_Load(object sender, EventArgs e)
        {
            LoadBookIssuesToGrid();
            ClearFields();
        }
        private void LoadBookIssuesToGrid()
        {
            DataTable dt = _repo.GetAllBookIssues();
            dgvRB.DataSource = dt;
            dgvRB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (!dgvRB.Columns.Contains("colEdit"))
            {
                DataGridViewButtonColumn colEdit = new DataGridViewButtonColumn
                {
                    Name = "colEdit",
                    HeaderText = "Edit",
                    Text = "Edit",
                    UseColumnTextForButtonValue = true
                };
                dgvRB.Columns.Add(colEdit);
            }


            // Optionally hide sensitive columns like issueImagePath, status, etc.
            if (dgvRB.Columns["issueImagePath"] != null)
                dgvRB.Columns["issueImagePath"].Visible = false;
        }

        private void dgvRB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;  // Ensure a valid row index is selected

            DataGridViewRow row = dgvRB.Rows[e.RowIndex];  // Access the selected row
            string colName = dgvRB.Columns[e.ColumnIndex].Name;  // Get the column name

            int issueId = Convert.ToInt32(row.Cells["issueId"].Value);  // Get the issueId from the selected row

            if (colName == "colEdit")  // If the "Edit" button is clicked
            {
                selectedIssueId = issueId;

                // Fill textboxes with data from the selected row
                txtRBIssueId.Text = row.Cells["issueId"].Value?.ToString();
                txtRBName.Text = row.Cells["fullname"].Value?.ToString();  // Update to "name" instead of "fullName"
                txtRBContact.Text = row.Cells["contact"].Value?.ToString();
                txtRBEmail.Text = row.Cells["email"].Value?.ToString();
                txtRBBookTitle.Text = row.Cells["title"].Value?.ToString();
                txtRBAuthor.Text = row.Cells["author"].Value?.ToString();
                txtRBBookIssued.Text = row.Cells["status"].Value?.ToString();
                dtpIBReturnDate.Value = row.Cells["returnDate"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["returnDate"].Value) : DateTime.Now;

                btnRBReturn.Enabled = false;
                btnRBUpdate.Enabled = true;
                return;
            }
        }

        private void btnRBReturn_Click(object sender, EventArgs e)
        {
            BookIssue bookIssue = BuildBookIssueFromInputs(isUpdate: true);
            if (bookIssue == null) return;

            try
            {
                // Update the book issue as returned
                _repo.UpdateBookIssue(bookIssue);
                MessageBox.Show("Book returned successfully!");
                LoadBookIssuesToGrid();
                ClearFields();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                MessageBox.Show(ex.Message, "MySQL Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Return Error");
            }
        }

        private void btnRBClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            selectedIssueId = 0;

            txtRBIssueId.Clear();
            txtRBName.Clear();
            txtRBContact.Clear();
            txtRBEmail.Clear();
            txtRBBookTitle.Clear();
            txtRBAuthor.Clear();
            txtRBBookIssued.Clear();  // Clear the "Book Issued" field

            btnRBUpdate.Enabled = false;
            btnRBReturn.Enabled = true;


        }


        private BookIssue BuildBookIssueFromInputs(bool isUpdate)
        {
            // Ensure valid memberId from txtRBName (member's name) and txtRBEmail (email)
            int memberId = GetMemberIdFromNameOrEmail(txtRBName.Text.Trim(), txtRBEmail.Text.Trim());
            if (memberId <= 0)
            {
                MessageBox.Show("Member not found. Please check the name or email.");
                return null;
            }

            // Convert bookId from txtRBBookTitle
            int bookId = GetBookIdFromTitle(txtRBBookTitle.Text.Trim());
            if (bookId <= 0)
            {
                MessageBox.Show("Please enter a valid Book Title.");
                return null;
            }

            // Set the return date to today's date when the book is being returned
            DateTime returnDate = DateTime.Now;

            string contact = txtRBContact.Text.Trim();
            string status = "RETURNED"; // Status is always "RETURNED" for the return process
            string issueImagePath = null;

            // Ensure valid session
            if (Session.UserId <= 0)
            {
                MessageBox.Show("Session user not found. Please login again.");
                return null;
            }

            // Create and return BookIssue object
            BookIssue bookIssue = new BookIssue(memberId, bookId, DateTime.Now, DateTime.Now, contact, status)
            {
                ReturnDate = returnDate
            };
            if (isUpdate) bookIssue.IssueId = selectedIssueId;

            return bookIssue;
        }

        private int GetBookIdFromTitle(string title)
        {
            // Get bookId from the database based on the title
            using (MySqlConnection conn = Dbconnection.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT bookId FROM books WHERE title = @title LIMIT 1;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", title);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            return Convert.ToInt32(result);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error fetching book ID");
                }
            }
            return -1;  // Return -1 if no book found
        }

        private int GetMemberIdFromNameOrEmail(string name, string email)
        {
            // Get memberId from members table
            using (MySqlConnection conn = Dbconnection.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT memberId FROM members WHERE fullName = @name OR email = @email LIMIT 1;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@email", email);

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            return Convert.ToInt32(result);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error fetching member ID");
                }
            }
            return -1;  // Return -1 if no member found
        }

        private void btnRBUpdate_Click(object sender, EventArgs e)
        {
            if (selectedIssueId == 0)
            {
                MessageBox.Show("Please click Edit in the table first.");
                return;
            }

            BookIssue bookIssue = BuildBookIssueFromInputs(isUpdate: true);
            if (bookIssue == null) return;

            try
            {
                _repo.UpdateBookIssue(bookIssue);
                MessageBox.Show("Book issue updated!");
                LoadBookIssuesToGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Update Error");
            }
        }

        private void btnRBDelete_Click(object sender, EventArgs e)
        {
            if (selectedIssueId == 0)
            {
                MessageBox.Show("Please click Edit in the table first.");
                return;
            }

            try
            {
                _repo.DeleteBookIssue(selectedIssueId);  // Delete the selected book issue record
                MessageBox.Show("Book issue deleted!");
                LoadBookIssuesToGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Delete Error");
            }
        }
    }
}
