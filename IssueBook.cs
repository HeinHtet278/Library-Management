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
using Library_Management.Repository;

namespace Library_Management
{
    public partial class IssueBook : UserControl
    {
        private readonly BookIssueRepository _repo = new BookIssueRepository();
        private int selectedIssueId = 0;
       
        public IssueBook()
        {
            InitializeComponent();
            dgvIB.CellContentClick += dgvIB_CellContentClick;
        }



        private void IssueBook_Load(object sender, EventArgs e)
        {
            cbIBStatus.Items.Clear();
            cbIBStatus.Items.Add("ISSUED");
            cbIBStatus.Items.Add("RETURNED");

            // Set default value to ISSUED
            if (cbIBStatus.SelectedIndex == -1)
            {
                cbIBStatus.SelectedIndex = 0;  // Default to "ISSUED"
            }
            LoadBookIssuesToGrid();
            ClearFields();
        }
        private void LoadBookIssuesToGrid()
        {
            DataTable dt = _repo.GetAllBookIssues();
            dgvIB.DataSource = dt;
            dgvIB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Check if "Edit" column exists; if not, add it
            if (!dgvIB.Columns.Contains("colEdit"))
            {
                DataGridViewButtonColumn colEdit = new DataGridViewButtonColumn
                {
                    Name = "colEdit",
                    HeaderText = "Edit",
                    Text = "Edit",
                    UseColumnTextForButtonValue = true
                };
                dgvIB.Columns.Add(colEdit);
            }
            if (!dgvIB.Columns.Contains("bookId"))
            {
                dgvIB.Columns.Add("bookId", "Book ID");
            }


            // Optional: Hide sensitive columns like image path, status, etc.
            if (dgvIB.Columns["issueImagePath"] != null)
                dgvIB.Columns["issueImagePath"].Visible = false;
        }
        private void btnIBClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void btnIBAdd_Click(object sender, EventArgs e)
        {
            BookIssue bookIssue = BuildBookIssueFromInputs(isUpdate: false);
            if (bookIssue == null) return;

            try
            {
                _repo.AddBookIssue(bookIssue);
                MessageBox.Show("Book issue added!");
                LoadBookIssuesToGrid();
                ClearFields();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                MessageBox.Show(ex.Message, "MySQL Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Add Error");
            }
        }

        private void btnIBUpdate_Click(object sender, EventArgs e)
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
        
        private void btnIBDelete_Click(object sender, EventArgs e)
        {
            if (selectedIssueId == 0)
            {
                MessageBox.Show("Please click Edit in the table first.");
                return;
            }

            try
            {
                _repo.DeleteBookIssue(selectedIssueId);
                MessageBox.Show("Book issue deleted!");
                LoadBookIssuesToGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Delete Error");
            }

        }

        private void dgvIB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;  // Ensure a valid row index is selected

            DataGridViewRow row = dgvIB.Rows[e.RowIndex];  // Access the selected row
            string colName = dgvIB.Columns[e.ColumnIndex].Name;  // Get the column name

            if (colName == "colEdit")  // If the "Edit" button is clicked
            {
                int issueId = Convert.ToInt32(row.Cells["issueId"].Value);  // Get the issueId from the selected row
                selectedIssueId = issueId;

                // Fill textboxes with data from the selected row
                txtIBName.Text = row.Cells["fullName"].Value?.ToString();  // Ensure "fullName" exists in DataGridView
                txtIBContact.Text = row.Cells["contact"].Value?.ToString();
                txtIBEmail.Text = row.Cells["email"].Value?.ToString();
                txtIBBookTitle.Text = row.Cells["title"].Value?.ToString();
                txtIBAuthor.Text = row.Cells["author"].Value?.ToString();
                dtpIBDate.Value = Convert.ToDateTime(row.Cells["issueDate"].Value);
                dtpIBReturnDate.Value = row.Cells["returnDate"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["returnDate"].Value) : DateTime.Now;
                txtIBBookID.Text = row.Cells["bookId"].Value?.ToString();

                btnIBAdd.Enabled = false;
                btnIBUpdate.Enabled = true;
                return;
            }
        }

        private void ClearFields()
        {
            selectedIssueId = 0;

            txtIBName.Clear();
            txtIBContact.Clear();
            txtIBEmail.Clear();
            txtIBBookTitle.Clear();  // Clear the Book Title dropdown
            txtIBAuthor.Clear();
            dtpIBDate.Value = DateTime.Now;
            dtpIBReturnDate.Value = DateTime.Now;

            // Reset the status combo box to default value
            cbIBStatus.SelectedIndex = 0;  // Default to "ISSUED"

            btnIBUpdate.Enabled = false;
            btnIBAdd.Enabled = true;
        }


        private BookIssue BuildBookIssueFromInputs(bool isUpdate)
        {
            // Retrieve the memberId based on the name or email entered in txtIBName and txtIBEmail
            int memberId = GetMemberIdFromNameOrEmail(txtIBName.Text.Trim(), txtIBEmail.Text.Trim());

            if (memberId <= 0)
            {
                MessageBox.Show("Member not found. Please check the name or email.");
                return null;
            }

            // Get the bookId from the txtIBBookTitle (using the book title)
            int bookId = GetBookIdFromTitle(txtIBBookTitle.Text.Trim());

            if (bookId <= 0)
            {
                MessageBox.Show("Please enter a valid Book Title.");
                return null;
            }

            // Ensure valid dates
            DateTime issueDate = dtpIBDate.Value;
            DateTime dueDate = dtpIBReturnDate.Value;

            string contact = txtIBContact.Text.Trim();
            string status = cbIBStatus.SelectedItem?.ToString() ?? "ISSUED"; // Default to "ISSUED" if nothing selected

            // Make sure the session user is valid
            if (Session.UserId <= 0)
            {
                MessageBox.Show("Session user not found. Please login again.");
                return null;
            }

            // Create and return the BookIssue object
            BookIssue bookIssue = new BookIssue(memberId, bookId, issueDate, dueDate, contact, status);
            if (isUpdate) bookIssue.IssueId = selectedIssueId;

            return bookIssue;
        }

        private int GetMemberIdFromNameOrEmail(string name, string email)
        {
            // Query the database to find the memberId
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
        private int GetBookIdFromTitle(string title)
        {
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

       
    }
}
