using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management
{
    public partial class CustomRegisterMessageBox : Form
    {
        public CustomRegisterMessageBox(string message)
        {
            InitializeComponent();
            lblRegisterMessage.Text = message;
        }

        private void btnRegisterMessageBox_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public static void Show(string message)
        {
            CustomRegisterMessageBox box = new CustomRegisterMessageBox(message);
            box.ShowDialog();
        }
    }
}
