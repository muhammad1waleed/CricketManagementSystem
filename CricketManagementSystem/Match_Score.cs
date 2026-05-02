using System;
using System.Data;
using System.Windows.Forms;

namespace CricketManagementSystem
{
    public partial class Match_Score : Form
    {
        private int _teamAId = 0;
        private int _teamBId = 0;

        public Match_Score()
        {
            InitializeComponent();
        }
        private void Match_Score_Load(object sender, EventArgs e)
        {
            LoadMatches();
            LoadReport();

            rdoTeamA.CheckedChanged += (s, ev) => UpdateWinnerLabel();
            rdoTeamB.CheckedChanged += (s, ev) => UpdateWinnerLabel();
        }
        private void LoadMatches()
        {
            DBAccess db = new DBAccess();
            DataTable dt = db.GetScheduledMatches();

            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "match_title";
            comboBox1.ValueMember = "match_id";
            comboBox1.SelectedIndex = -1;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 ||
                comboBox1.SelectedValue == null ||
                comboBox1.SelectedValue is DataRowView)
                return;

            int matchId = Convert.ToInt32(comboBox1.SelectedValue);

            DBAccess db = new DBAccess();
            DataTable dt = db.GetMatchDetails(matchId);

            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];

            _teamAId = Convert.ToInt32(row["team_a"]);
            _teamBId = Convert.ToInt32(row["team_b"]);

            lblTeamA.Text = "Team A:  " + row["TeamA"].ToString();
            lblTeamB.Text = "Team B:  " + row["TeamB"].ToString();

            rdoTeamA.Text = row["TeamA"].ToString() + " Wins";
            rdoTeamB.Text = row["TeamB"].ToString() + " Wins";

            textBox1.Clear();
            textBox2.Clear();
            rdoTeamA.Checked = false;
            rdoTeamB.Checked = false;
            lblWinner.Text = "Winner: (Select above)";
        }

        private void UpdateWinnerLabel()
        {
            if (rdoTeamA.Checked)
                lblWinner.Text = "Winner:  " + lblTeamA.Text.Replace("Team A:  ", "");
            else if (rdoTeamB.Checked)
                lblWinner.Text = "Winner:  " + lblTeamB.Text.Replace("Team B:  ", "");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Pehle match select karo!");
                return;
            }

            if (!rdoTeamA.Checked && !rdoTeamB.Checked)
            {
                MessageBox.Show("Winner select karo — Team A ya Team B!");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Donon teams ke scores likho!");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int scoreA) ||
                !int.TryParse(textBox2.Text, out int scoreB))
            {
                MessageBox.Show("Score sirf number mein likho!");
                return;
            }

            int matchId = Convert.ToInt32(comboBox1.SelectedValue);
            int winnerTeamId = rdoTeamA.Checked ? _teamAId : _teamBId;
            string winnerName = rdoTeamA.Checked
                ? lblTeamA.Text.Replace("Team A:  ", "")
                : lblTeamB.Text.Replace("Team B:  ", "");

            try
            {
                DBAccess db = new DBAccess();
                db.SaveMatchResult(matchId, scoreA, scoreB, winnerTeamId);

                MessageBox.Show("Match result save ho gaya!\nWinner: " + winnerName);

                LoadMatches();
                LoadReport();
                comboBox1.SelectedIndex = -1;
                lblTeamA.Text = "Team A";
                lblTeamB.Text = "Team B";
                rdoTeamA.Text = "Mark as Winner";
                rdoTeamB.Text = "Mark as Winner";
                textBox1.Clear();
                textBox2.Clear();
                rdoTeamA.Checked = false;
                rdoTeamB.Checked = false;
                lblWinner.Text = "Winner: (Select above)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadReport()
        {
            DBAccess db = new DBAccess();
            dgvReport.DataSource = db.GetMatchReport();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Management_System system = new Management_System();
            this.Hide();
            system.Show();
        }
    }
}