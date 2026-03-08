namespace Library_Management
{
    partial class CustomRegisterMessageBox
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lblRegisterMessage = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnRegisterMessageBox = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // lblRegisterMessage
            // 
            lblRegisterMessage.BackColor = Color.Transparent;
            lblRegisterMessage.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegisterMessage.ForeColor = Color.White;
            lblRegisterMessage.Location = new Point(20, 12);
            lblRegisterMessage.Name = "lblRegisterMessage";
            lblRegisterMessage.Size = new Size(259, 27);
            lblRegisterMessage.TabIndex = 0;
            lblRegisterMessage.Text = "Registration is Successfull";
            // 
            // btnRegisterMessageBox
            // 
            btnRegisterMessageBox.BorderColor = Color.White;
            btnRegisterMessageBox.BorderRadius = 15;
            btnRegisterMessageBox.BorderThickness = 2;
            btnRegisterMessageBox.CustomizableEdges = customizableEdges1;
            btnRegisterMessageBox.DisabledState.BorderColor = Color.DarkGray;
            btnRegisterMessageBox.DisabledState.CustomBorderColor = Color.DarkGray;
            btnRegisterMessageBox.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnRegisterMessageBox.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnRegisterMessageBox.FillColor = Color.Transparent;
            btnRegisterMessageBox.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegisterMessageBox.ForeColor = Color.White;
            btnRegisterMessageBox.Location = new Point(75, 54);
            btnRegisterMessageBox.Name = "btnRegisterMessageBox";
            btnRegisterMessageBox.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnRegisterMessageBox.Size = new Size(143, 43);
            btnRegisterMessageBox.TabIndex = 1;
            btnRegisterMessageBox.Text = "Ok";
            btnRegisterMessageBox.Click += btnRegisterMessageBox_Click;
            // 
            // CustomRegisterMessageBox
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(14, 128, 87);
            ClientSize = new Size(300, 110);
            Controls.Add(btnRegisterMessageBox);
            Controls.Add(lblRegisterMessage);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CustomRegisterMessageBox";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CustomRegisterMessageBox";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lblRegisterMessage;
        private Guna.UI2.WinForms.Guna2Button btnRegisterMessageBox;
    }
}