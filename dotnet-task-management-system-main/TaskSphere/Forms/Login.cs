using SE_Project.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SE_Project.Forms
{
    public partial class Login : Form
    {
        DBHelper db = new DBHelper();
        public Login()
        {
            InitializeComponent();
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(guna2TextBox1.Text) || string.IsNullOrWhiteSpace(guna2TextBox2.Text))
            {
                MessageBox.Show("Please enter both username and password", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (db.userAuth(guna2TextBox1.Text, guna2TextBox2.Text))
            {
                MessageBox.Show("Login successful! Welcome to WorkTracker.", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                Main main_form = new Main();
                main_form.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                guna2TextBox2.Clear();
                guna2TextBox2.Focus();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SignUp signup = new SignUp();
            signup.Show();
        }

        // Optional: Add enter key support
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                guna2GradientButton1_Click(this, new EventArgs());
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
bool passwordVisible = false;

private void btnEye_Click(object sender, EventArgs e)
{
    if (!passwordVisible)
    {
        guna2TextBox2.PasswordChar = '\0'; // Show password
        btnEye.ForeColor = System.Drawing.Color.FromArgb(0, 118, 212); // Change color to primary blue
        passwordVisible = true;
    }
    else
    {
        guna2TextBox2.PasswordChar = '●'; // Hide password
        btnEye.ForeColor = System.Drawing.Color.Gray;
        passwordVisible = false;
    }
}
    }
}