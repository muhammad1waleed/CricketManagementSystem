namespace CricketManagementSystem
{
    partial class Team_Management_System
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
            this.dgv_Teams = new System.Windows.Forms.DataGridView();
            this.team_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Players = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Teams)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Teams
            // 
            this.dgv_Teams.AllowUserToAddRows = false;
            this.dgv_Teams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Teams.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.team_name,
            this.Column1,
            this.Column5,
            this.Players,
            this.Column3,
            this.Column4});
            this.dgv_Teams.Location = new System.Drawing.Point(12, 96);
            this.dgv_Teams.Name = "dgv_Teams";
            this.dgv_Teams.RowHeadersWidth = 62;
            this.dgv_Teams.RowTemplate.Height = 28;
            this.dgv_Teams.Size = new System.Drawing.Size(952, 348);
            this.dgv_Teams.TabIndex = 26;
            this.dgv_Teams.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Teams_CellContentClick);
            // 
            // team_name
            // 
            this.team_name.DataPropertyName = "team_name";
            this.team_name.HeaderText = "Team Name";
            this.team_name.MinimumWidth = 8;
            this.team_name.Name = "team_name";
            this.team_name.Width = 150;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "captain";
            this.Column1.HeaderText = "Captain";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.Width = 150;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "status";
            this.Column5.HeaderText = "Status";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.Width = 150;
            // 
            // Players
            // 
            this.Players.HeaderText = "Players";
            this.Players.MinimumWidth = 8;
            this.Players.Name = "Players";
            this.Players.Text = "Players";
            this.Players.UseColumnTextForButtonValue = true;
            this.Players.Width = 150;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Edit";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.Text = "Edit";
            this.Column3.UseColumnTextForButtonValue = true;
            this.Column3.Width = 150;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Delete";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.Text = "Delete ";
            this.Column4.UseColumnTextForButtonValue = true;
            this.Column4.Width = 150;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(806, 27);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(158, 42);
            this.button2.TabIndex = 27;
            this.button2.Text = "Add Team";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnAddTeam_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(25, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(179, 54);
            this.button1.TabIndex = 28;
            this.button1.Text = "BACK";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Team_Management_System
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(976, 499);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dgv_Teams);
            this.Name = "Team_Management_System";
            this.Text = "Team_Management_System";
            this.Load += new System.EventHandler(this.Team_Management_System_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Teams)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Teams;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridViewTextBoxColumn team_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewButtonColumn Players;
        private System.Windows.Forms.DataGridViewButtonColumn Column3;
        private System.Windows.Forms.DataGridViewButtonColumn Column4;
        private System.Windows.Forms.Button button1;
    }
}