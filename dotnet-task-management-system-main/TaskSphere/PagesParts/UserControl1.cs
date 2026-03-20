using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SE_Project.Helpers;
namespace SE_Project.PagesParts
{
    public partial class UserControl1 : UserControl
    {
         DBHelper db = new DBHelper();

        public UserControl1()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                int totalProjects = db.GetTotalRowCount("projects");
                int inProgressProjects = db.GetTotalRowCount("inprogress");
                int completedProjects = db.GetTotalRowCount("completed");

                txtTotal.Text = totalProjects.ToString();
                txtInProgress.Text = inProgressProjects.ToString();
                txtCompleted.Text = completedProjects.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard Error: " + ex.Message);
            }
        }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
