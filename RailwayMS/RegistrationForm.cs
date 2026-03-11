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
    public partial class RegistrationForm: Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
            UsernameText.Visible = string.IsNullOrEmpty(txtUsername.Text);
            PasswordText.Visible = string.IsNullOrEmpty(txtPassword.Text);
            EmailText.Visible = string.IsNullOrEmpty(txtEmail.Text);
            AdressText.Visible = string.IsNullOrEmpty(txtAddress.Text);
            PhoneText.Visible = string.IsNullOrEmpty(txtPhone.Text);
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
            => UsernameText.Visible = string.IsNullOrEmpty(txtUsername.Text);

        private void txtPassword_TextChanged(object sender, EventArgs e)
            => PasswordText.Visible = string.IsNullOrEmpty(txtPassword.Text);

        private void txtEmail_TextChanged(object sender, EventArgs e)
            => EmailText.Visible = string.IsNullOrEmpty(txtEmail.Text);

        private void txtAddress_TextChanged(object sender, EventArgs e)
            => AdressText.Visible = string.IsNullOrEmpty(txtAddress.Text);

        private void txtPhone_TextChanged(object sender, EventArgs e)
            => PhoneText.Visible = string.IsNullOrEmpty(txtPhone.Text);

        private void ExitBtn_Click(object sender, EventArgs e)
            => Application.Exit();

        private void SignUpBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Completează toate câmpurile obligatorii!");
                return;
            }

            string connStr = @"Data Source=RUSALINA\SQLEXPRESS;
                   Initial Catalog=RailwayMS;
                   Integrated Security=True";

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    @"INSERT INTO Passenger 
              (username, email, password, address, phone, gender)
              VALUES (@u, @e, @p, @a, @ph, @g)", conn))
                {
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@a", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@ph", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@g",
                        MenRadioBtn.Checked ? "Male" : "Female");

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 1)
                        MessageBox.Show("Cont creat cu succes!");
                    else
                        MessageBox.Show("Eroare la creare cont.");
                }
            }
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            new LoginForm().Show();
        }
    
    }
}
