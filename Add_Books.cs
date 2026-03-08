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
using static Guna.UI2.Native.WinApi;
using Library_Management.Repository;

namespace Library_Management
{
    public partial class Add_Books : UserControl
    {
        private readonly BookRepository _repo = new BookRepository();

        private int selectedBookId = 0;
        private string selectedImagePath = null; // chosen from dialog
        private string savedImagePath = null;

        public Add_Books()
        {
            InitializeComponent();
            dgvAB.CellContentClick += dgvAB_CellContentClick;
        }

        private void Add_Books_Load(object sender, EventArgs e)
        {
            SetupCategoryCombo();
            LoadBooksToGrid();
            AddGridButtons();
            ClearFields();
        }
        private void SetupCategoryCombo()
        {
            if (cbABcategory.Items.Count == 0)
            {
                cbABcategory.Items.Add("Programming");
                cbABcategory.Items.Add("Database");
                cbABcategory.Items.Add("Networking");
                cbABcategory.Items.Add("Business");
                cbABcategory.Items.Add("Other");
            }
            cbABcategory.SelectedIndex = -1;
        }

        private void LoadBooksToGrid()
        {
            DataTable dt = _repo.GetAllBooks();
            dgvAB.DataSource = dt;
            dgvAB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvAB.Columns["imagePath"] != null) dgvAB.Columns["imagePath"].Visible = false;
            if (dgvAB.Columns["user_id"] != null) dgvAB.Columns["user_id"].Visible = false;
        }

        private void AddGridButtons()
        {
            if (dgvAB.Columns["colEdit"] == null)
            {
                var colEdit = new DataGridViewButtonColumn
                {
                    Name = "colEdit",
                    HeaderText = "Edit",
                    Text = "Edit",
                    UseColumnTextForButtonValue = true
                };
                dgvAB.Columns.Add(colEdit);
            }

            if (dgvAB.Columns["colDelete"] == null)
            {
                var colDelete = new DataGridViewButtonColumn
                {
                    Name = "colDelete",
                    HeaderText = "Delete",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true
                };
                dgvAB.Columns.Add(colDelete);
            }
        }

        private void btnABadd_Click(object sender, EventArgs e)
        {
            Book book = BuildBookFromInputs(isUpdate: false);
            if (book == null) return;

            try
            {
                _repo.AddBook(book);
                MessageBox.Show("Book added!");
                LoadBooksToGrid();
                AddGridButtons();
                ClearFields();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                if (ex.Number == 1062) MessageBox.Show("This Title + Author already exists!");
                else MessageBox.Show(ex.Message, "MySQL Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Add Error");
            }
        }

        private void btnABclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            selectedBookId = 0;
            selectedImagePath = null;

            txtABbooktitle.Clear();
            txtABauthor.Clear();
            dtpABPublisher.Text = "";
            cbABcategory.SelectedIndex = -1;
            txtABquantity.Clear();
            txtABshelf.Clear();
            pbABImage.Image = null;

            btnABUpdate.Enabled = false;
            btnABadd.Enabled = true;
        }

        private void dgvAB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvAB.Rows[e.RowIndex];
            string colName = dgvAB.Columns[e.ColumnIndex].Name;

            int bookId = Convert.ToInt32(row.Cells["bookId"].Value);

            if (colName == "colEdit")
            {
                selectedBookId = bookId;

                txtABbooktitle.Text = row.Cells["title"].Value?.ToString();
                txtABauthor.Text = row.Cells["author"].Value?.ToString();

                if (row.Cells["publisherDate"].Value != DBNull.Value && row.Cells["publisherDate"].Value != null)
                    dtpABPublisher.Value = Convert.ToDateTime(row.Cells["publisherDate"].Value);
                else
                    dtpABPublisher.Value = DateTime.Now;

                cbABcategory.Text = row.Cells["category"].Value?.ToString();
                txtABquantity.Text = row.Cells["quantity"].Value?.ToString();
                txtABshelf.Text = row.Cells["shelf"].Value?.ToString();

                savedImagePath = row.Cells["imagePath"].Value?.ToString();
                selectedImagePath = savedImagePath;

                if (!string.IsNullOrWhiteSpace(savedImagePath) && File.Exists(savedImagePath))
                    pbABImage.ImageLocation = savedImagePath;
                else
                {
                    pbABImage.Image = null;
                    pbABImage.ImageLocation = null;
                }

                btnABadd.Enabled = false;
                btnABUpdate.Enabled = true;
                return;
            }

            if (colName == "colDelete")
            {
                DialogResult r = MessageBox.Show("Delete this book?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (r == DialogResult.No) return;

                try
                {
                    _repo.DeleteBook(bookId);
                    MessageBox.Show("Book deleted!");
                    LoadBooksToGrid();
                    AddGridButtons();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Delete Error");
                }
            }
        }
        

        private void btnABUploadImage_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                pbABImage.ImageLocation = selectedImagePath;
            }
        }

        private string SaveImageToLocalFolder(string originalPath)
        {
            if (string.IsNullOrWhiteSpace(originalPath) || !File.Exists(originalPath))
                return null;

            string folder = Path.Combine(Application.StartupPath, "BookImages");
            Directory.CreateDirectory(folder);

            string newFile = Guid.NewGuid().ToString() + Path.GetExtension(originalPath);
            string newPath = Path.Combine(folder, newFile);

            File.Copy(originalPath, newPath, true);
            return newPath;
        }

        private Book BuildBookFromInputs(bool isUpdate)
        {
            string title = txtABbooktitle.Text.Trim();
            string author = txtABauthor.Text.Trim();
            DateTime? publisherDate = dtpABPublisher.Value.Date;
            string category = cbABcategory.Text.Trim();
            string shelf = txtABshelf.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Book Title is required!");
                txtABbooktitle.Focus();
                return null;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Author is required!");
                txtABauthor.Focus();
                return null;
            }

            if (!int.TryParse(txtABquantity.Text.Trim(), out int qty) || qty < 0)
            {
                MessageBox.Show("Quantity must be 0 or more.");
                txtABquantity.Focus();
                return null;
            }

            // IMAGE REQUIRED:
            // - Add: must upload
            // - Update: can keep old (savedImagePath) OR upload new
            string finalImagePath = null;

            if (!string.IsNullOrWhiteSpace(selectedImagePath))
            {
                // if chosen is already in BookImages, keep it, else copy
                string bookImagesFolder = Path.Combine(Application.StartupPath, "BookImages");
                if (selectedImagePath.StartsWith(bookImagesFolder, StringComparison.OrdinalIgnoreCase))
                    finalImagePath = selectedImagePath;
                else
                    finalImagePath = SaveImageToLocalFolder(selectedImagePath);
            }

            if (string.IsNullOrWhiteSpace(finalImagePath) && isUpdate && !string.IsNullOrWhiteSpace(savedImagePath))
                finalImagePath = savedImagePath;

            if (string.IsNullOrWhiteSpace(finalImagePath))
            {
                MessageBox.Show("Image is required. Please upload book image!");
                return null;
            }

            if (Session.UserId <= 0)
            {
                MessageBox.Show("Session user not found. Please login again.");
                // Optionally, redirect to login page
                fmlogin loginForm = new fmlogin();
                loginForm.Show();
                this.Hide();
            }

            Book book = new Book(title, author, publisherDate, category, qty, shelf, finalImagePath, Session.UserId);

            if (isUpdate)
                book.BookId = selectedBookId;

            return book;
        }



        private void btnABUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookId == 0)
            {
                MessageBox.Show("Please click Edit in the table first.");
                return;
            }

            Book book = BuildBookFromInputs(isUpdate: true);
            if (book == null) return;

            try
            {
                _repo.UpdateBook(book);
                MessageBox.Show("Book updated!");
                LoadBooksToGrid();
                AddGridButtons();
                ClearFields();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                if (ex.Number == 1062) MessageBox.Show("This Title + Author already exists!");
                else MessageBox.Show(ex.Message, "MySQL Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Update Error");
            }
        }

    }

}
