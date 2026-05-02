namespace CricketManagementSystem
{
    partial class Match_Score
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
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblTeamA = new System.Windows.Forms.Label();
            this.lblTeamB = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.rdoTeamA = new System.Windows.Forms.RadioButton();
            this.rdoTeamB = new System.Windows.Forms.RadioButton();
            this.lblWinner = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.lblReport = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(20, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "Select Match:";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(160, 18);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(340, 34);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // lblTeamA
            // 
            this.lblTeamA.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTeamA.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTeamA.Location = new System.Drawing.Point(20, 80);
            this.lblTeamA.Name = "lblTeamA";
            this.lblTeamA.Size = new System.Drawing.Size(280, 32);
            this.lblTeamA.TabIndex = 1;
            this.lblTeamA.Text = "Team A";
            // 
            // lblTeamB
            // 
            this.lblTeamB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTeamB.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTeamB.Location = new System.Drawing.Point(20, 165);
            this.lblTeamB.Name = "lblTeamB";
            this.lblTeamB.Size = new System.Drawing.Size(280, 32);
            this.lblTeamB.TabIndex = 3;
            this.lblTeamB.Text = "Team B";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "Score:";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(20, 205);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 26);
            this.label3.TabIndex = 4;
            this.label3.Text = "Score:";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.textBox1.Location = new System.Drawing.Point(160, 118);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(120, 32);
            this.textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.textBox2.Location = new System.Drawing.Point(160, 203);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(120, 32);
            this.textBox2.TabIndex = 3;
            // 
            // rdoTeamA
            // 
            this.rdoTeamA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoTeamA.Location = new System.Drawing.Point(300, 118);
            this.rdoTeamA.Name = "rdoTeamA";
            this.rdoTeamA.Size = new System.Drawing.Size(150, 28);
            this.rdoTeamA.TabIndex = 2;
            this.rdoTeamA.Text = "Mark as Winner";
            // 
            // rdoTeamB
            // 
            this.rdoTeamB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoTeamB.Location = new System.Drawing.Point(300, 203);
            this.rdoTeamB.Name = "rdoTeamB";
            this.rdoTeamB.Size = new System.Drawing.Size(150, 28);
            this.rdoTeamB.TabIndex = 4;
            this.rdoTeamB.Text = "Mark as Winner";
            // 
            // lblWinner
            // 
            this.lblWinner.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblWinner.ForeColor = System.Drawing.Color.Crimson;
            this.lblWinner.Location = new System.Drawing.Point(20, 250);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(440, 26);
            this.lblWinner.TabIndex = 5;
            this.lblWinner.Text = "Winner: (Select above)";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkGreen;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(160, 290);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(220, 42);
            this.button1.TabIndex = 5;
            this.button1.Text = "Submit Match Result";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblReport
            // 
            this.lblReport.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReport.Location = new System.Drawing.Point(530, 20);
            this.lblReport.Name = "lblReport";
            this.lblReport.Size = new System.Drawing.Size(220, 28);
            this.lblReport.TabIndex = 6;
            this.lblReport.Text = "Match Results Report";
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.ColumnHeadersHeight = 34;
            this.dgvReport.Location = new System.Drawing.Point(530, 55);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersWidth = 62;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(640, 370);
            this.dgvReport.TabIndex = 6;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(25, 361);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(179, 54);
            this.button2.TabIndex = 21;
            this.button2.Text = "BACK";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Match_Score
            // 
            this.ClientSize = new System.Drawing.Size(1200, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblTeamA);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.rdoTeamA);
            this.Controls.Add(this.lblTeamB);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.rdoTeamB);
            this.Controls.Add(this.lblWinner);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblReport);
            this.Controls.Add(this.dgvReport);
            this.Name = "Match_Score";
            this.Text = "Match Score & Results";
            this.Load += new System.EventHandler(this.Match_Score_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblTeamA;
        private System.Windows.Forms.Label lblTeamB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.RadioButton rdoTeamA;
        private System.Windows.Forms.RadioButton rdoTeamB;
        private System.Windows.Forms.Label lblWinner;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button button2;
    }
}