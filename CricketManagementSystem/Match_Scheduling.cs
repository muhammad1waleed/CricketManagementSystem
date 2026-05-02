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
    public partial class Match_Scheduling : Form
    {
        int selectedMatchId = 0;
        public Match_Scheduling()
        {
            InitializeComponent();
        }

        private void Match_Scheduling_Load(object sender, EventArgs e)
        {
            DBAccess db = new DBAccess();
            DataTable dt = db.GetTeams();

            cmbTeamA.DataSource = dt.Copy();
            cmbTeamA.DisplayMember = "team_name";
            cmbTeamA.ValueMember = "team_id";
            cmbTeamA.SelectedIndex = 0;   

            cmbTeamB.DataSource = dt.Copy();
            cmbTeamB.DisplayMember = "team_name";
            cmbTeamB.ValueMember = "team_id";
            cmbTeamB.SelectedIndex = 0;   

            LoadMatchesGrid();

            button2.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string teamAName = cmbTeamA.Text;
            string teamBName = cmbTeamB.Text;

            DBAccess db = new DBAccess();
            db.OpenConnection();

            int teamA = db.GetTeamIdByName(teamAName);
            int teamB = db.GetTeamIdByName(teamBName);
            string venue = txtVenue.Text;
            DateTime matchDate = dtpMatchDate.Value;

            

            try
            {
                
                db.ScheduleMatch(teamA, teamB, venue, matchDate);
                db.CloseConnection();

                MessageBox.Show("Match Scheduled Successfully!");

                LoadMatchesGrid(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadMatchesGrid()
        {
            DBAccess db = new DBAccess();
            db.OpenConnection();
            dgvMatches.AutoGenerateColumns = false;
            dgvMatches.DataSource = db.GetMatches();
            db.CloseConnection();
        }

        private void dgvMatches_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            
            if (dgvMatches.Columns[e.ColumnIndex].HeaderText == "Edit")
            {
                DataGridViewRow row = dgvMatches.Rows[e.RowIndex];

                selectedMatchId = Convert.ToInt32(row.Cells["match_id"].Value);

                cmbTeamA.Text = row.Cells["TeamA"].Value.ToString();
                cmbTeamB.Text = row.Cells["TeamB"].Value.ToString();
                txtVenue.Text = row.Cells["venue"].Value.ToString();
                dtpMatchDate.Value = Convert.ToDateTime(row.Cells["match_datetime"].Value);

                button1.Enabled = false;
                button2.Enabled = true;
            }

            if (dgvMatches.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                int matchId = Convert.ToInt32(dgvMatches.Rows[e.RowIndex].Cells["match_id"].Value);

                DialogResult result = MessageBox.Show("Are you sure to delete?", "Confirm", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    DBAccess db = new DBAccess();
                    db.DeleteMatch(matchId);

                    MessageBox.Show("Deleted Successfully");
                    LoadMatchesGrid();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
        
            if (selectedMatchId == 0)
            {
                MessageBox.Show("Please select a match to edit.");
                return;
            }
            DBAccess db = new DBAccess();
            db.OpenConnection();

            int teamA = db.GetTeamIdByName(cmbTeamA.Text);
            int teamB = db.GetTeamIdByName(cmbTeamB.Text);
                        
            string venue = txtVenue.Text;
            DateTime matchDate = dtpMatchDate.Value;

                        

            db.UpdateMatch(selectedMatchId, teamA, teamB, venue, matchDate);

            db.CloseConnection();
            MessageBox.Show("Updated Successfully");

            LoadMatchesGrid();

            button1.Enabled = true;
            button2.Enabled = false;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Management_System system = new Management_System();
            this.Hide();
            system.Show();
        }
    }
}
