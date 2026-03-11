using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace RailwayMS
{
    public partial class UserCancelTickets : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;
        private readonly int _currentPassengerId = 1; // exemplu, preluat de la Login

        public UserCancelTickets()
        {
            InitializeComponent();
        }

        private void UserCancelTickets_Load(object sender, EventArgs e)
        {
            LoadTicketIDs();
            RefreshReport();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadTicketIDs()
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetActiveTicketsByUser", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pid", _currentPassengerId);
                var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            cbTicketIDs.DisplayMember = "TicketID";
            cbTicketIDs.ValueMember = "TicketID";
            cbTicketIDs.DataSource = dt;
        }

        private void RefreshReport()
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetActiveTicketsByUser", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pid", _currentPassengerId);
                var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\MyActiveTickets.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("ActiveTicketsDS", dt));
            reportViewer1.RefreshReport();
        }

        private void CbTicketIDs_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Nu trebuie nimic suplimentar aici
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (cbTicketIDs.SelectedValue == null) return;
            int ticketId = Convert.ToInt32(cbTicketIDs.SelectedValue);

            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                using (var tr = cn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand("sp_CancelTicket", cn, tr))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            // Procedura sp_CancelTicket așteaptă doar @TicketID
                            cmd.Parameters.AddWithValue("@TicketID", ticketId);
                            cmd.ExecuteNonQuery();
                        }

                        tr.Commit();
                        MessageBox.Show(
                            "Biletul a fost anulat cu succes.",
                            "Succes",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception ex)
                    {
                        tr.Rollback();
                        MessageBox.Show(
                            "Eroare la anulare: " + ex.Message,
                            "Eroare",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }

            LoadTicketIDs();
            RefreshReport();
        }

        private void SearchRBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserSearchRoutes()) frm.ShowDialog();
            this.Show();
        }

        private void CheckABtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserCheckAvailability()) frm.ShowDialog();
            this.Show();
        }

        private void BookTBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserBookTickets()) frm.ShowDialog();
            this.Show();
        }

        private void CancelTBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserCancelTickets()) frm.ShowDialog();
            this.Show();
        }

        private void HistoryBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new UserHistory()) frm.ShowDialog();
            this.Show();
        }
    }
}
