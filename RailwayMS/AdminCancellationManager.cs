using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Microsoft.VisualBasic; 

namespace RailwayMS
{
    public partial class AdminCancellationManager : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        public AdminCancellationManager()
        {
            InitializeComponent();

        }
        private void TrainManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminTrainManager())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void StationManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminStationManager())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void RouteManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminTripManager())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void CancellationManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminCancellationManager())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void WeeklyScheduleManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminWeeklyScheduleManager())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void SeatInventoryManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminSeatInventoryManager())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void AnalyticsPricingManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminAnalyticsPricingManager())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void TimetableReportsManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminTimetableReportsManager())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AdminCancellationManager_Load(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void LoadReports()
        {
            LoadCancelledTicketsReport();
            LoadAllTicketsReport();
        }

        private void LoadCancelledTicketsReport()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("EXEC sp_GetCancelledTickets", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

            reportViewerActive.LocalReport.DataSources.Clear();
            string cancelledPath = Path.Combine(Application.StartupPath, "Reports", "CancelledTickets.rdlc");
            reportViewerActive.LocalReport.ReportPath = cancelledPath;
            var rdsCancelled = new ReportDataSource("CancelledTickets", dt);
            reportViewerActive.LocalReport.DataSources.Add(rdsCancelled);
            reportViewerActive.RefreshReport();
        }

        private void LoadAllTicketsReport()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("EXEC sp_GetAllTickets", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

            reportViewerCancelled.LocalReport.DataSources.Clear();
            string allTicketsPath = Path.Combine(Application.StartupPath, "Reports", "AllTickets.rdlc");
            reportViewerCancelled.LocalReport.ReportPath = allTicketsPath;
            var rdsAll = new ReportDataSource("AllTickets", dt);
            reportViewerCancelled.LocalReport.DataSources.Add(rdsAll);
            reportViewerCancelled.RefreshReport();
        }

        private void BtnCancelTicket_Click(object sender, EventArgs e)
        {
            string input = Interaction.InputBox(
                "Introduceți TicketID-ul pe care doriți să-l anulați:",
                "Anulare bilet",
                "0");

            if (!int.TryParse(input, out int ticketId) || ticketId <= 0)
            {
                MessageBox.Show("TicketID invalid.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Sigur doriți să anulați biletul cu TicketID = {ticketId}?",
                "Confirmare anulare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand("EXEC sp_CancelTicket @TicketID", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@TicketID", ticketId);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        MessageBox.Show("Biletul a fost anulat cu succes.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadReports();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show($"Eroare la anulare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
