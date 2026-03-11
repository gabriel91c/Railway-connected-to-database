using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace RailwayMS
{
    public partial class LoginForm: Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            EmailText.Visible = string.IsNullOrEmpty(txtEmail.Text);
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            PasswordText.Visible = string.IsNullOrEmpty(txtPassword.Text);
        }
        private void LoginBTN_Click(object sender, EventArgs e)
        {

            string connStr = @"Data Source=RUSALINA\SQLEXPRESS;
                   Initial Catalog=RailwayMS;
                   Integrated Security=True";

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                MessageBox.Show("Conectare reușită!");
            }


            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (checkBoxAdmin.Checked)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Admin WHERE email=@em AND password=@pw", conn))
                    {
                        cmd.Parameters.AddWithValue("@em", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@pw", txtPassword.Text);
                        int cnt = (int)cmd.ExecuteScalar();

                        if (cnt == 1)
                        {
                            this.Hide();
                            new AdminDashboardForm().Show();
                        }
                        else
                        {
                            MessageBox.Show("Email/parolă administrator incorecte!");
                        }
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Passenger WHERE email=@em AND password=@pw", conn))
                    {
                        cmd.Parameters.AddWithValue("@em", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@pw", txtPassword.Text);
                        int cnt = (int)cmd.ExecuteScalar();

                        if (cnt == 1)
                        {
                            this.Hide();
                            new UserForm().Show(); 
                        }
                        else
                        {
                            MessageBox.Show("Email/parolă utilizator incorecte!");
                        }
                    }
                }
            }
        }
        private void SignUpBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            new RegistrationForm().Show();
        }


    }
}
