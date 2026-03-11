// AdminWeeklyScheduleManager.cs

using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace RailwayMS
{
    public partial class AdminWeeklyScheduleManager : Form
    {
        // Citim connection string din App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        public AdminWeeklyScheduleManager()
        {
            InitializeComponent();

            // Asociem evenimentele butoanelor și Load-ul formei
            this.Load += AdminWeeklyScheduleManager_Load;
            btnGenerateWeekly.Click += BtnGenerateWeekly_Click;
            btnRefreshWeekly.Click += BtnRefreshWeekly_Click;
        }

        private void AdminWeeklyScheduleManager_Load(object sender, EventArgs e)
        {
            // La deschidere, afișăm raportul pentru săptămâna 1 (valoarea implicită)
            LoadWeeklyTripsReport((int)numWeekNumber.Value);
        }

        private void BtnGenerateWeekly_Click(object sender, EventArgs e)
        {
            int week = (int)numWeekNumber.Value;

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                using (var cmd = new SqlCommand("EXEC dbo.sp_CreateWeeklySchedule @WeekNumber", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@WeekNumber", week);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        tran.Commit();

                        MessageBox.Show(
                            $"Cursele au fost copiate în WeeklyTrips pentru săptămâna {week}.",
                            "Succes",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        // După inserare, reîncărcăm raportul
                        LoadWeeklyTripsReport(week);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show(
                            $"Eroare la generarea programului săptămânal: {ex.Message}",
                            "Eroare",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void BtnRefreshWeekly_Click(object sender, EventArgs e)
        {
            // Reîncărcăm raportul fără a apela procedura
            LoadWeeklyTripsReport((int)numWeekNumber.Value);
        }

        private void LoadWeeklyTripsReport(int weekNumber)
        {
            // 1) Obținem datele apelând procedura stocată
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("EXEC dbo.sp_GetWeeklyTrips @WeekNumber", conn))
            {
                cmd.Parameters.AddWithValue("@WeekNumber", weekNumber);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            // 2) Setăm calea către fișierul RDLC
            string reportPath = Path.Combine(Application.StartupPath, "Reports", "WeeklyTrips.rdlc");
            if (!File.Exists(reportPath))
            {
                MessageBox.Show(
                    $"Fișierul de raport nu a fost găsit:\n{reportPath}\n\n" +
                    "Verifică 'Copy to Output Directory = Copy if newer'.",
                    "Raport lipsă",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // 3) Curățăm sursele de date și setăm noul report
            reportViewerWeekly.LocalReport.DataSources.Clear();
            reportViewerWeekly.LocalReport.ReportPath = reportPath;

            // 4) Adăugăm ReportDataSource cu numele exact "WeeklyTrips"
            ReportDataSource rds = new ReportDataSource("WeeklyTrips", dt);
            reportViewerWeekly.LocalReport.DataSources.Add(rds);

            // 5) Reîmprospătăm controlul
            reportViewerWeekly.RefreshReport();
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
    }
}
