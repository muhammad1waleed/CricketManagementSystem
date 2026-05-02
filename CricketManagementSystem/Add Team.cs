using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CricketManagementSystem
{
    public partial class Add_Team : Form
    {
        public Add_Team()
        {
            InitializeComponent();
        }

        private void btnAddTeam_Click(object sender, EventArgs e)
        {
            string teamName = txtTeamName.Text;
            string status = cmbx_Status.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            DBAccess db = new DBAccess();
            db.OpenConnection();

            int result = db.AddTeam(teamName, status);

            db.CloseConnection();

            if (result == 1)
            {
                MessageBox.Show("Team Added Successfully");
                txtTeamName.Clear();
                cmbx_Status.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Team already exists");
            }
        }

        private void Add_Team_Load(object sender, EventArgs e)
        {
            cmbx_Status.Items.Add("Active");
            cmbx_Status.Items.Add("In-active");
            cmbx_Status.Items.Add("Suspended");
            cmbx_Status.Items.Add("Completed");
           
            cmbx_Status.SelectedIndex = 0; 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Management_System system = new Management_System();
            this.Hide();
            system.Show();
        }
    }
}
