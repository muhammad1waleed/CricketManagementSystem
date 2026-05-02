namespace CricketManagementSystem
{
    partial class Match_Scheduling
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbTeamA = new System.Windows.Forms.ComboBox();
            this.txtVenue = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpMatchDate = new System.Windows.Forms.DateTimePicker();
            this.cmbTeamB = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvMatches = new System.Windows.Forms.DataGridView();
            this.match_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TeamA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TeamB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.venue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.match_datetime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatches)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(372, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(322, 48);
            this.label1.TabIndex = 2;
            this.label1.Text = "Match Scheduling";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(23, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 28);
            this.label2.TabIndex = 10;
            this.label2.Text = "Team A";
            // 
            // cmbTeamA
            // 
            this.cmbTeamA.DisplayMember = "team_name";
            this.cmbTeamA.FormattingEnabled = true;
            this.cmbTeamA.Location = new System.Drawing.Point(139, 100);
            this.cmbTeamA.Name = "cmbTeamA";
            this.cmbTeamA.Size = new System.Drawing.Size(190, 28);
            this.cmbTeamA.TabIndex = 12;
            this.cmbTeamA.ValueMember = "team_id";
            // 
            // txtVenue
            // 
            this.txtVenue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVenue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVenue.Location = new System.Drawing.Point(139, 158);
            this.txtVenue.Name = "txtVenue";
            this.txtVenue.Size = new System.Drawing.Size(190, 23);
            this.txtVenue.TabIndex = 15;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(23, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 28);
            this.label3.TabIndex = 14;
            this.label3.Text = "Venue";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(375, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 28);
            this.label5.TabIndex = 16;
            this.label5.Text = "Match Date";
            // 
            // dtpMatchDate
            // 
            this.dtpMatchDate.Location = new System.Drawing.Point(512, 160);
            this.dtpMatchDate.Name = "dtpMatchDate";
            this.dtpMatchDate.Size = new System.Drawing.Size(200, 26);
            this.dtpMatchDate.TabIndex = 17;
            // 
            // cmbTeamB
            // 
            this.cmbTeamB.DisplayMember = "team_name";
            this.cmbTeamB.FormattingEnabled = true;
            this.cmbTeamB.Location = new System.Drawing.Point(512, 100);
            this.cmbTeamB.Name = "cmbTeamB";
            this.cmbTeamB.Size = new System.Drawing.Size(200, 28);
            this.cmbTeamB.TabIndex = 19;
            this.cmbTeamB.ValueMember = "team_id";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(375, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 28);
            this.label4.TabIndex = 18;
            this.label4.Text = "Team B";
            // 
            // dgvMatches
            // 
            this.dgvMatches.AllowUserToAddRows = false;
            this.dgvMatches.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatches.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.match_id,
            this.TeamA,
            this.TeamB,
            this.venue,
            this.match_datetime,
            this.status,
            this.Column5,
            this.Column6});
            this.dgvMatches.Location = new System.Drawing.Point(28, 209);
            this.dgvMatches.Name = "dgvMatches";
            this.dgvMatches.RowHeadersWidth = 62;
            this.dgvMatches.RowTemplate.Height = 28;
            this.dgvMatches.Size = new System.Drawing.Size(964, 312);
            this.dgvMatches.TabIndex = 20;
            this.dgvMatches.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMatches_CellContentClick);
            // 
            // match_id
            // 
            this.match_id.DataPropertyName = "match_id";
            this.match_id.HeaderText = "Match ID";
            this.match_id.MinimumWidth = 8;
            this.match_id.Name = "match_id";
            this.match_id.Width = 150;
            // 
            // TeamA
            // 
            this.TeamA.DataPropertyName = "team_a";
            this.TeamA.HeaderText = "Team A";
            this.TeamA.MinimumWidth = 8;
            this.TeamA.Name = "TeamA";
            this.TeamA.Width = 150;
            // 
            // TeamB
            // 
            this.TeamB.DataPropertyName = "team_b";
            this.TeamB.HeaderText = "Team B";
            this.TeamB.MinimumWidth = 8;
            this.TeamB.Name = "TeamB";
            this.TeamB.Width = 150;
            // 
            // venue
            // 
            this.venue.DataPropertyName = "venue";
            this.venue.HeaderText = "Venue";
            this.venue.MinimumWidth = 8;
            this.venue.Name = "venue";
            this.venue.Width = 150;
            // 
            // match_datetime
            // 
            this.match_datetime.DataPropertyName = "match_datetime";
            this.match_datetime.HeaderText = "DateTime";
            this.match_datetime.MinimumWidth = 8;
            this.match_datetime.Name = "match_datetime";
            this.match_datetime.Width = 150;
            // 
            // status
            // 
            this.status.DataPropertyName = "status";
            this.status.HeaderText = "Status";
            this.status.MinimumWidth = 8;
            this.status.Name = "status";
            this.status.Width = 150;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Edit";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.Text = "Edit";
            this.Column5.UseColumnTextForButtonValue = true;
            this.Column5.Width = 150;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Delete";
            this.Column6.MinimumWidth = 8;
            this.Column6.Name = "Column6";
            this.Column6.Text = "Delete";
            this.Column6.UseColumnTextForButtonValue = true;
            this.Column6.Width = 150;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(744, 89);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(248, 42);
            this.button1.TabIndex = 21;
            this.button1.Text = "Schedule Match";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(744, 151);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(248, 42);
            this.button2.TabIndex = 22;
            this.button2.Text = "Update Match Schedule";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(28, 12);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(179, 54);
            this.button3.TabIndex = 23;
            this.button3.Text = "BACK";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Match_Scheduling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 533);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgvMatches);
            this.Controls.Add(this.cmbTeamB);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpMatchDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtVenue);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbTeamA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Match_Scheduling";
            this.Text = "Match_Scheduling";
            this.Load += new System.EventHandler(this.Match_Scheduling_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatches)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTeamA;
        private System.Windows.Forms.TextBox txtVenue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpMatchDate;
        private System.Windows.Forms.ComboBox cmbTeamB;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvMatches;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridViewTextBoxColumn match_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn TeamA;
        private System.Windows.Forms.DataGridViewTextBoxColumn TeamB;
        private System.Windows.Forms.DataGridViewTextBoxColumn venue;
        private System.Windows.Forms.DataGridViewTextBoxColumn match_datetime;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.DataGridViewButtonColumn Column5;
        private System.Windows.Forms.DataGridViewButtonColumn Column6;
        private System.Windows.Forms.Button button3;
    }
}