using System;
using System.Data;
using System.Windows.Forms;

namespace CricketManagementSystem
{
    public partial class Team_Players : Form
    {
        private string teamName;
        private bool isLoading = false;

        public Team_Players(string teamName)
        {
            InitializeComponent();
            this.teamName = teamName;
        }

        private void Team_Players_Load(object sender, EventArgs e)
        {
            isLoading = true;

            DBAccess db = new DBAccess();

            
            cmbx_Teamnames.DataSource = db.GetTeams();
            cmbx_Teamnames.DisplayMember = "team_name";
            cmbx_Teamnames.ValueMember = "team_name";

            
            cmbx_Teamnames.SelectedValue = teamName;

            
            dgvTeamPlayers.AutoGenerateColumns = false;
            dgvTeamPlayers.DataSource = db.GetTeamPlayers(teamName);

            LoadFreePlayers();

            isLoading = false;
        }

        private void dgvTeamPlayers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvTeamPlayers.Columns[e.ColumnIndex].Name == "Delete")
            {
                DataRowView row = (DataRowView)dgvTeamPlayers.Rows[e.RowIndex].DataBoundItem;

                int playerId = Convert.ToInt32(row["player_id"]);
                bool isCaptain = Convert.ToBoolean(row["isCaptain"]);

                if (isCaptain)
                {
                    MessageBox.Show("Captain ko remove nahi kar sakte!");
                    return;
                }

                if (MessageBox.Show("Remove this player?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DBAccess db = new DBAccess();

                    db.OpenConnection();
                    db.RemovePlayer(teamName, playerId);
                    db.CloseConnection();

                    dgvTeamPlayers.DataSource = db.GetTeamPlayers(teamName);
                    LoadFreePlayers();
                }
            }
        }

        private void cmbx_Teamnames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (cmbx_Teamnames.SelectedValue == null) return;

            teamName = cmbx_Teamnames.SelectedValue.ToString();

            DBAccess db = new DBAccess();

            dgvTeamPlayers.DataSource = db.GetTeamPlayers(teamName);
        }

        private void LoadFreePlayers()
        {
            DBAccess db = new DBAccess();

            dgvPlayers.AutoGenerateColumns = false;
            db.OpenConnection();
            dgvPlayers.DataSource = db.GetFreePlayers();
            db.CloseConnection();
        }

        private void dgvPlayers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPlayers.Columns[e.ColumnIndex].Name == "Add")
            {
                DataRowView row = (DataRowView)dgvPlayers.Rows[e.RowIndex].DataBoundItem;
                int playerId = Convert.ToInt32(row["player_id"]);

                DialogResult result = MessageBox.Show(
                    "Add this player to team?",
                    "Confirm",
                    MessageBoxButtons.YesNo
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        DBAccess db = new DBAccess();

                        db.OpenConnection();
                        db.AddPlayerToTeam(teamName, playerId);
                        db.CloseConnection();

                        dgvTeamPlayers.DataSource = db.GetTeamPlayers(teamName);
                        LoadFreePlayers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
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