using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CricketManagementSystem
{
    public partial class RegisterUser : Form
    {
        public RegisterUser()
        {
            InitializeComponent();
        }

        private void RegisterUser_Load(object sender, EventArgs e)
        {
            cmbx_PlayerType.Items.Add("Bowler");
            cmbx_PlayerType.Items.Add("Batsman");
            cmbx_PlayerType.Items.Add("All Rounder");
        }

        private void btn_RegisterUser(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string email = txtEmail.Text;
            string phno = txtPhno.Text;
            string age = txtAge.Text;
            string type = cmbx_PlayerType.Text;
            string pswrd = txtPswrd.Text;
            string cpswrd = txtConPswrd.Text;


            if (pswrd != cpswrd)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            DBAccess db = new DBAccess();
            db.OpenConnection();

            SqlCommand cmd = new SqlCommand("InsertPlayer", db.con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@phno", phno);
            cmd.Parameters.AddWithValue("@playertype", type);
            cmd.Parameters.AddWithValue("@pswrd", pswrd);

            cmd.ExecuteNonQuery();

            db.CloseConnection();

            MessageBox.Show("User Registered Successfully!");
        
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Management_System system = new Management_System();
            this.Hide();
            system.Show();
        }
    }
}
