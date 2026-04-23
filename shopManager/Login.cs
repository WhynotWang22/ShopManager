using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shopManager
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void close_login_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClickClear_Login_Click(object sender, EventArgs e)
        {
            UserTb.Text = "";
            PassTb.Text = "";
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (UserTb.Text == "" || PassTb.Text == "")
                {
                    MessageBox.Show("Enter UserName and Password");
                }
                else if (UserTb.Text == "Admin" && PassTb.Text == "Admin")
                {
                    MessageBox.Show("Login Successful");
                    Products prod = new Products();
                    prod.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong UserName or Password");
                }

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }
    }
}
