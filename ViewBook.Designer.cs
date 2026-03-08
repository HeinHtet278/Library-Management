namespace Library_Management
{
    partial class ViewBook
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSBBookName = new Guna.UI2.WinForms.Guna2TextBox();
            btnVB = new Guna.UI2.WinForms.Guna2Button();
            guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            dgvVB = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2GradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVB).BeginInit();
            SuspendLayout();
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(252, 40);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(101, 25);
            guna2HtmlLabel2.TabIndex = 1;
            guna2HtmlLabel2.Text = "Book Name";
            // 
            // txtSBBookName
            // 
            txtSBBookName.BorderColor = Color.Black;
            txtSBBookName.BorderRadius = 15;
            txtSBBookName.BorderThickness = 2;
            txtSBBookName.CustomizableEdges = customizableEdges1;
            txtSBBookName.DefaultText = "";
            txtSBBookName.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSBBookName.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSBBookName.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSBBookName.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSBBookName.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSBBookName.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSBBookName.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSBBookName.Location = new Point(360, 36);
            txtSBBookName.Margin = new Padding(4);
            txtSBBookName.Name = "txtSBBookName";
            txtSBBookName.PlaceholderText = "";
            txtSBBookName.SelectedText = "";
            txtSBBookName.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSBBookName.Size = new Size(196, 33);
            txtSBBookName.TabIndex = 2;
            // 
            // btnVB
            // 
            btnVB.BorderRadius = 15;
            btnVB.BorderThickness = 1;
            btnVB.CustomizableEdges = customizableEdges3;
            btnVB.DisabledState.BorderColor = Color.DarkGray;
            btnVB.DisabledState.CustomBorderColor = Color.DarkGray;
            btnVB.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnVB.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnVB.FillColor = Color.FromArgb(14, 128, 87);
            btnVB.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVB.ForeColor = Color.White;
            btnVB.Location = new Point(588, 27);
            btnVB.Name = "btnVB";
            btnVB.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnVB.Size = new Size(154, 52);
            btnVB.TabIndex = 3;
            btnVB.Text = "View";
            btnVB.Click += btnVB_Click;
            // 
            // guna2GradientPanel1
            // 
            guna2GradientPanel1.Controls.Add(dgvVB);
            guna2GradientPanel1.CustomizableEdges = customizableEdges5;
            guna2GradientPanel1.Location = new Point(16, 102);
            guna2GradientPanel1.Name = "guna2GradientPanel1";
            guna2GradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2GradientPanel1.Size = new Size(999, 511);
            guna2GradientPanel1.TabIndex = 4;
            // 
            // dgvVB
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvVB.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvVB.BackgroundColor = Color.Gray;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvVB.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvVB.ColumnHeadersHeight = 4;
            dgvVB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvVB.DefaultCellStyle = dataGridViewCellStyle3;
            dgvVB.GridColor = Color.FromArgb(231, 229, 255);
            dgvVB.Location = new Point(17, 13);
            dgvVB.Name = "dgvVB";
            dgvVB.RowHeadersVisible = false;
            dgvVB.RowHeadersWidth = 51;
            dgvVB.Size = new Size(961, 478);
            dgvVB.TabIndex = 0;
            dgvVB.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvVB.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvVB.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvVB.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvVB.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvVB.ThemeStyle.BackColor = Color.Gray;
            dgvVB.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgvVB.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgvVB.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvVB.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvVB.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvVB.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvVB.ThemeStyle.HeaderStyle.Height = 4;
            dgvVB.ThemeStyle.ReadOnly = false;
            dgvVB.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvVB.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVB.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvVB.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvVB.ThemeStyle.RowsStyle.Height = 29;
            dgvVB.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvVB.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // ViewBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(guna2GradientPanel1);
            Controls.Add(btnVB);
            Controls.Add(txtSBBookName);
            Controls.Add(guna2HtmlLabel2);
            Name = "ViewBook";
            Size = new Size(1030, 633);
            Load += ViewBook_Load;
            guna2GradientPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVB).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2TextBox txtSBBookName;
        private Guna.UI2.WinForms.Guna2Button btnVB;
        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvVB;
    }
}
