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
    public partial class Manage_Tournaments : Form
    {
        public Manage_Tournaments()
        {
            InitializeComponent();
        }

        private void Manage_Tournaments_Load(object sender, EventArgs e)
        {
            LoadTournaments();
        }

        private void LoadTournaments()
        {
            DBAccess db = new DBAccess();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = db.GetTournaments();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Management_System system = new Management_System();
            system.Show();
        }
    }
}
