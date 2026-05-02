using System;
using System.Data;
using System.Windows.Forms;

namespace CricketManagementSystem
{
    public partial class TournamentMatches : Form
    {
        public TournamentMatches()
        {
            InitializeComponent();
        }

        private void TournamentMatches_Load(object sender, EventArgs e)
        {
            LoadTournaments();
            LoadTournamentReport();

         
            txtWinnerTeam.Text = "Type team name...";
            txtWinnerTeam.ForeColor = System.Drawing.Color.Gray;
            txtWinnerTeam.GotFocus += (s, ev) =>
            {
                if (txtWinnerTeam.Text == "Type team name...")
                {
                    txtWinnerTeam.Text = "";
                    txtWinnerTeam.ForeColor = System.Drawing.Color.Black;
                }
            };
            txtWinnerTeam.LostFocus += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtWinnerTeam.Text))
                {
                    txtWinnerTeam.Text = "Type team name...";
                    txtWinnerTeam.ForeColor = System.Drawing.Color.Gray;
                }
            };
        }

        private void LoadTournaments()
        {
            DBAccess db = new DBAccess();
            DataTable dt = db.GetTournaments();
            cmbTournament.DataSource = dt;
            cmbTournament.DisplayMember = "tournament_name";
            cmbTournament.ValueMember = "tournament_id";
            cmbTournament.SelectedIndex = -1;
        }

        private void LoadMatches()
        {
            if (cmbTournament.SelectedIndex == -1) return;
            int tournamentId = Convert.ToInt32(cmbTournament.SelectedValue);
            DBAccess db = new DBAccess();
            dgvMatches.DataSource = db.GetMatchesByTournament(tournamentId);
        }

        private void LoadTournamentReport()
        {
            DBAccess db = new DBAccess();
            dgvReport.DataSource = db.GetTournamentReport();
        }

        private void cmbTournament_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadMatches();
        }

        private void btnGenerateMatches_Click(object sender, EventArgs e)
        {
            if (cmbTournament.SelectedIndex == -1)
            {
                MessageBox.Show("Pehle tournament select karo!");
                return;
            }

            int tournamentId = Convert.ToInt32(cmbTournament.SelectedValue);
            DBAccess db = new DBAccess();
            db.GenerateTournamentMatches(tournamentId);

            MessageBox.Show("Matches Generate Ho Gaye!");
            LoadMatches();
            LoadTournamentReport(); // report bhi refresh
        }

        private void btnSetWinner_Click(object sender, EventArgs e)
        {
            if (dgvMatches.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pehle match select karo grid se!");
                return;
            }

            string teamName = txtWinnerTeam.Text.Trim();
            if (string.IsNullOrEmpty(teamName) || teamName == "Type team name...")
            {
                MessageBox.Show("Team ka naam likho Winner textbox mein!");
                return;
            }

            int matchId = Convert.ToInt32(dgvMatches.SelectedRows[0].Cells["match_id"].Value);

            try
            {
                DBAccess db = new DBAccess();
                db.SetMatchWinnerByName(matchId, teamName);
                MessageBox.Show("Winner Set Ho Gaya!");
                txtWinnerTeam.Clear();
                LoadMatches();
                LoadTournamentReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnShowWinner_Click(object sender, EventArgs e)
        {
            if (cmbTournament.SelectedIndex == -1) return;

            int tournamentId = Convert.ToInt32(cmbTournament.SelectedValue);
            DBAccess db = new DBAccess();
            DataTable dt = db.GetTournamentWinner(tournamentId);

            if (dt.Rows.Count > 0)
                MessageBox.Show("🏆 Tournament Winner: " + dt.Rows[0]["team_name"].ToString()
                                + "\nKul Wins: " + dt.Rows[0]["Wins"].ToString());
            else
                MessageBox.Show("Abhi tak koi winner set nahi hua!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Management_System system = new Management_System();
            this.Hide();
            system.Show();
        }
    }
}