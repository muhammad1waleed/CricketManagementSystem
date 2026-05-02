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
    public partial class Team_Management_System : Form
    {
        public Team_Management_System()
        {
            InitializeComponent();
        }

        private void Team_Management_System_Load(object sender, EventArgs e)
        {
            DBAccess db = new DBAccess();
            db.OpenConnection();
           
            DataTable dt = db.GetTeamsData();            
            dgv_Teams.DataSource = dt;

            db.CloseConnection();
        
        }

        private void btnAddTeam_Click(object sender, EventArgs e)
        {
            Add_Team team = new Add_Team();
            this.Hide();
            team.Show();
        }

        private void btnCellContent_click(object sender, DataGridViewCellEventArgs e)
        {
            Team_Players tp;
        }

        private void dgv_Teams_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgv_Teams.Columns[e.ColumnIndex].Name == "Players")
            {
                string teamName = Convert.ToString(dgv_Teams.Rows[e.RowIndex].Cells["team_name"].Value);

                Team_Players tp = new Team_Players(teamName);
                this.Hide();
                tp.Show();
                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Management_System system = new Management_System();
            this.Hide();
            system.Show();
        }
    }
}
