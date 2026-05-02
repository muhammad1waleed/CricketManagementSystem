namespace CricketManagementSystem
{
    partial class TournamentMatches
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbTournament = new System.Windows.Forms.ComboBox();
            this.txtWinnerTeam = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvMatches = new System.Windows.Forms.DataGridView();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnGenerateMatches = new System.Windows.Forms.Button();
            this.btnSetWinner = new System.Windows.Forms.Button();
            this.btnShowWinner = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatches)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbTournament
            // 
            this.cmbTournament.DisplayMember = "tournament_name";
            this.cmbTournament.FormattingEnabled = true;
            this.cmbTournament.Location = new System.Drawing.Point(120, 20);
            this.cmbTournament.Name = "cmbTournament";
            this.cmbTournament.Size = new System.Drawing.Size(200, 28);
            this.cmbTournament.TabIndex = 0;
            this.cmbTournament.ValueMember = "tournament_id";
            this.cmbTournament.SelectionChangeCommitted += new System.EventHandler(this.cmbTournament_SelectionChangeCommitted);
            // 
            // txtWinnerTeam
            // 
            this.txtWinnerTeam.Location = new System.Drawing.Point(120, 57);
            this.txtWinnerTeam.Name = "txtWinnerTeam";
            this.txtWinnerTeam.Size = new System.Drawing.Size(200, 26);
            this.txtWinnerTeam.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tournament:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Winner Team:";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(570, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(200, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Tournament Reports";
            // 
            // dgvMatches
            // 
            this.dgvMatches.ColumnHeadersHeight = 34;
            this.dgvMatches.Location = new System.Drawing.Point(12, 100);
            this.dgvMatches.Name = "dgvMatches";
            this.dgvMatches.ReadOnly = true;
            this.dgvMatches.RowHeadersWidth = 62;
            this.dgvMatches.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMatches.Size = new System.Drawing.Size(540, 320);
            this.dgvMatches.TabIndex = 4;
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.ColumnHeadersHeight = 34;
            this.dgvReport.Location = new System.Drawing.Point(570, 130);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersWidth = 62;
            this.dgvReport.Size = new System.Drawing.Size(400, 290);
            this.dgvReport.TabIndex = 5;
            // 
            // btnGenerateMatches
            // 
            this.btnGenerateMatches.Location = new System.Drawing.Point(340, 18);
            this.btnGenerateMatches.Name = "btnGenerateMatches";
            this.btnGenerateMatches.Size = new System.Drawing.Size(130, 30);
            this.btnGenerateMatches.TabIndex = 6;
            this.btnGenerateMatches.Text = "Generate Matches";
            this.btnGenerateMatches.Click += new System.EventHandler(this.btnGenerateMatches_Click);
            // 
            // btnSetWinner
            // 
            this.btnSetWinner.Location = new System.Drawing.Point(340, 55);
            this.btnSetWinner.Name = "btnSetWinner";
            this.btnSetWinner.Size = new System.Drawing.Size(90, 30);
            this.btnSetWinner.TabIndex = 7;
            this.btnSetWinner.Text = "Set Winner";
            this.btnSetWinner.Click += new System.EventHandler(this.btnSetWinner_Click);
            // 
            // btnShowWinner
            // 
            this.btnShowWinner.Location = new System.Drawing.Point(445, 55);
            this.btnShowWinner.Name = "btnShowWinner";
            this.btnShowWinner.Size = new System.Drawing.Size(100, 30);
            this.btnShowWinner.TabIndex = 8;
            this.btnShowWinner.Text = "Show Winner";
            this.btnShowWinner.Click += new System.EventHandler(this.btnShowWinner_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(791, 20);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(179, 54);
            this.button2.TabIndex = 21;
            this.button2.Text = "BACK";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // TournamentMatches
            // 
            this.ClientSize = new System.Drawing.Size(990, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.cmbTournament);
            this.Controls.Add(this.txtWinnerTeam);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvMatches);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.btnGenerateMatches);
            this.Controls.Add(this.btnSetWinner);
            this.Controls.Add(this.btnShowWinner);
            this.Name = "TournamentMatches";
            this.Text = "Tournament Matches";
            this.Load += new System.EventHandler(this.TournamentMatches_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatches)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ComboBox cmbTournament;
        private System.Windows.Forms.TextBox txtWinnerTeam;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvMatches;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnGenerateMatches;
        private System.Windows.Forms.Button btnSetWinner;
        private System.Windows.Forms.Button btnShowWinner;
        private System.Windows.Forms.Button button2;
    }
}