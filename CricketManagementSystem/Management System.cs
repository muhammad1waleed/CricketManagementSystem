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
    public partial class Management_System : Form
    {
        public Management_System()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Match_Scheduling match_Scheduling = new Match_Scheduling();
            this.Hide();
            match_Scheduling.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Player_Management_System pms = new Player_Management_System();
            this.Hide();
            pms.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Team_Management_System team = new Team_Management_System();
            this.Hide();
            team.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Match_Score match_Score = new Match_Score();
            this.Hide();
            match_Score.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            TournamentMatches manage_Tournaments = new TournamentMatches();
            this.Hide();
            manage_Tournaments.Show();
        }

        private void Management_System_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}
