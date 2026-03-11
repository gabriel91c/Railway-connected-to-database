using System;
using System.Windows.Forms;

namespace RailwayMS
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();

        }

        private void SearchRBtn_Click(object sender, EventArgs e)
        {
            // Deschide fereastra de căutare rute
            this.Hide();
            using (var frm = new UserSearchRoutes())
                frm.ShowDialog();
            this.Show();
        }

        private void CheckABtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserCheckAvailability())
                frm.ShowDialog();
            this.Show();
        }

        private void BookTBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserBookTickets())
                frm.ShowDialog();
            this.Show();
        }

        private void CancelTBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserCancelTickets())
                frm.ShowDialog();
            this.Show();
        }

        private void HistoryBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserHistory())
                frm.ShowDialog();
            this.Show();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
