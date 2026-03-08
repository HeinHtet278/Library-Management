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
    public partial class ViewBook : UserControl
    {
        public ViewBook()
        {
            InitializeComponent();
        }

        private void ViewBook_Load(object sender, EventArgs e)
        {
            LoadAllBooks();
        }
        private void LoadAllBooks()
        {
            try
            {
                using MySqlConnection conn = Dbconnection.GetConnection();
                conn.Open();

                // Updated SQL query to match your schema
                string sql = @"
                    SELECT 
                        bookId, title, author, publisherDate, category, quantity, shelf, imagePath, createDate, user_id
                    FROM books
                    ORDER BY bookId DESC;";

                using MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVB.DataSource = dt;
                dgvVB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Optional: hide ImagePath column
                if (dgvVB.Columns["imagePath"] != null)
                    dgvVB.Columns["imagePath"].Visible = false;

                // Optional: hide user_id column
                if (dgvVB.Columns["user_id"] != null)
                    dgvVB.Columns["user_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Load Books Error");
            }
        }


        private void btnVB_Click(object sender, EventArgs e)
        {
            string keyword = txtSBBookName.Text.Trim();

            try
            {
                using MySqlConnection conn = Dbconnection.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT 
                        b.bookId, b.title, b.author, b.publisherDate, b.category, b.quantity, b.shelf, 
                        b.imagePath, b.createDate, b.user_id,
                        CASE
                            WHEN li.Status IS NULL THEN 'AVAILABLE'
                            WHEN li.Status = 'ISSUED' THEN 'ISSUED'
                            WHEN li.Status = 'RETURNED' THEN 'RETURNED'
                            ELSE 'AVAILABLE'
                        END AS BookStatus
                    FROM books b
                    LEFT JOIN (
                        SELECT bi.bookId, bi.Status
                        FROM book_issues bi
                        INNER JOIN (
                            SELECT bookId, MAX(issueId) AS MaxIssueId
                            FROM book_issues
                            GROUP BY bookId
                        ) x ON x.bookId = bi.bookId AND x.MaxIssueId = bi.issueId
                    ) li ON li.bookId = b.bookId
                    WHERE (@keyword = '' OR b.title LIKE CONCAT('%', @keyword, '%'))
                    ORDER BY b.bookId DESC;";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@keyword", keyword);

                using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVB.DataSource = dt;
                dgvVB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dt.Rows.Count == 0)
                    MessageBox.Show("No book found.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Search Error");
            }
        }
    }
}
