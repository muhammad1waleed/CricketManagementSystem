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
    public partial class Player_Management_System : Form
    {
        public Player_Management_System()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void LoadFreePlayers()
        {
            DBAccess db = new DBAccess();            
            db.OpenConnection();
            dataGridView1.DataSource = db.GetPlayers();
            db.CloseConnection();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            RegisterUser user = new RegisterUser();
            this.Hide();
            user.Show();
        }

        private void Player_Management_System_Load(object sender, EventArgs e)
        {
            LoadFreePlayers();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Management_System system = new Management_System();
            this.Hide();
            system.Show();
        }
    }
}

