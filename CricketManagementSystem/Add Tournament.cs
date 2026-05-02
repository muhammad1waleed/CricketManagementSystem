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
    public partial class Add_Tournament : Form
    {
        public Add_Tournament()
        {
            InitializeComponent();
        }

        private void Add_Tournament_Load(object sender, EventArgs e)
        {
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter tournament name");
                return;
            }

            DBAccess db = new DBAccess();

            db.AddTournament(
                textBox1.Text,
                dateTimePicker1.Value,
                dateTimePicker2.Value
            );

            MessageBox.Show("Tournament Added Successfully");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Management_System system = new Management_System();
            this.Hide();
            system.Show();
        }
    }
}
