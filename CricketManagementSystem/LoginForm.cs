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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            DBAccess db = new DBAccess();
            db.OpenConnection();
            string username = txtUsername.Text;
            string email = txtEmail.Text;
            string pswrd = txtPswrd.Text;

            int result = db.CheckAdminLogin(username, email, pswrd);

            if (result == 1)
            {
                MessageBox.Show("Login Successfully");
                Management_System mngmnt = new Management_System();
                this.Hide();
                mngmnt.Show();
            }
            else
            {
                MessageBox.Show("Login failed");
            }
            db.CloseConnection();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
