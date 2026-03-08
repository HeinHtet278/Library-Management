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
using Library_Management.Class;
using Library_Management.Repository;
using MySql.Data.MySqlClient;

namespace Library_Management
{
    public partial class Membership : UserControl
    {
        private int selectedMemberId = 0;
        private readonly MemberRepository repo = new MemberRepository();
        private string selectedImagePath = null;

        public Membership()
        {
            InitializeComponent();
            dgvMembership.CellContentClick += dgvMembership_CellContentClick;
        }

        private void Membership_Load(object sender, EventArgs e)
        {
            LoadMembers();
            AddGridButtons();
            ClearFields();
        }
        private void LoadMembers()
        {
            try
            {
                DataTable dt = repo.GetAll();
                dgvMembership.DataSource = dt;
                dgvMembership.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Make sure the 'memberId' column is visible
                if (dgvMembership.Columns["memberId"] != null)
                {
                    dgvMembership.Columns["memberId"].Visible = true;
                    dgvMembership.Columns["memberId"].HeaderText = "Member ID"; // Optional: set custom header
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Load Members Error");
            }
        }

        private void AddGridButtons()
        {
            if (dgvMembership.Columns["colEdit"] == null)
            {
                var colEdit = new DataGridViewButtonColumn
                {
                    Name = "colEdit",
                    HeaderText = "Edit",
                    Text = "Edit",
                    UseColumnTextForButtonValue = true
                };
                dgvMembership.Columns.Add(colEdit);
            }

            if (dgvMembership.Columns["colDelete"] == null)
            {
                var colDelete = new DataGridViewButtonColumn
                {
                    Name = "colDelete",
                    HeaderText = "Delete",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true
                };
                dgvMembership.Columns.Add(colDelete);
            }
        }

        private void btnMBSSave_Click(object sender, EventArgs e)
        {
            string name = txtMBSName.Text.Trim();
            string email = txtMBSEmail.Text.Trim();
            string contact = txtMBSContact.Text.Trim();
            string address = txtMBSAddress.Text.Trim();
            

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Member Name is required!");
                txtMBSName.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
            {
                MessageBox.Show("Invalid Email format!");
                txtMBSEmail.Focus();
                return;
            }

            try
            {
                Member m = new Member(name, email, contact, address, selectedImagePath);

                if (selectedMemberId == 0)
                {
                    repo.Insert(m);
                    MessageBox.Show("Member saved!");
                }
                else
                {
                    m.MemberId = selectedMemberId;
                    repo.Update(m);
                    MessageBox.Show("Member updated!");
                }

                LoadMembers();
                ClearFields();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    MessageBox.Show("Email already exists!");
                else
                    MessageBox.Show(ex.ToString(), "MySQL Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Save Error");
            }
        }

        private void dgvMembership_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMembership.Rows[e.RowIndex];
            string colName = dgvMembership.Columns[e.ColumnIndex].Name;

            int memberId = Convert.ToInt32(row.Cells["memberId"].Value);

            if (colName == "colEdit")
            {
                selectedMemberId = memberId;

                txtMBSName.Text = row.Cells["fullName"].Value?.ToString();
                txtMBSEmail.Text = row.Cells["email"].Value?.ToString();
                txtMBSContact.Text = row.Cells["contact"].Value?.ToString();
                txtMBSAddress.Text = row.Cells["address"].Value?.ToString();
                selectedImagePath = row.Cells["imagePath"].Value?.ToString();

                // Show the image if available
                if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
                {
                    pbMSImage.ImageLocation = selectedImagePath;
                }
                else
                {
                    pbMSImage.Image = null;
                }

                btnMBSSave.Text = "Update";
                return;
            }

            if (colName == "colDelete")
            {
                var confirm = MessageBox.Show("Delete this member?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.No) return;

                try
                {
                    repo.Delete(memberId);
                    MessageBox.Show("Member deleted!");
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(ex.Message, "Delete Error (Maybe Member has Issue records)");
                }

                LoadMembers();
                ClearFields();
            }
        }
        private void ClearFields()
        {
            selectedMemberId = 0;
            txtMBSName.Clear();
            txtMBSEmail.Clear();
            txtMBSContact.Clear();
            txtMBSAddress.Clear();
            pbMSImage.Image = null;
            btnMBSSave.Text = "Save";
        }

        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private void btnMSUploadImage_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Get the selected image path
                selectedImagePath = ofd.FileName;

                // Save the image to a local folder and get the new path
                string newPath = SaveImageToLocalFolder(selectedImagePath);

                // Set the image in the PictureBox
                pbMSImage.ImageLocation = newPath;
            }
        }
        private string SaveImageToLocalFolder(string originalPath)
        {
            if (string.IsNullOrWhiteSpace(originalPath) || !File.Exists(originalPath))
                return null;

            // Define the folder where the images will be stored
            string folder = Path.Combine(Application.StartupPath, "MemberImages");
            Directory.CreateDirectory(folder);

            // Create a unique file name for the image
            string newFile = Guid.NewGuid().ToString() + Path.GetExtension(originalPath);
            string newPath = Path.Combine(folder, newFile);

            // Copy the image to the new location
            File.Copy(originalPath, newPath, true);
            return newPath;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            try
            {
                DataTable dt = repo.GetMembersByKeyword(keyword);
                dgvMembership.DataSource = dt;
                dgvMembership.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Search Error");
            }
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {

        }
    }
}
