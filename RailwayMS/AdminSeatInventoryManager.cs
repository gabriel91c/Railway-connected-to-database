
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace RailwayMS
{
    public partial class AdminSeatInventoryManager : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        public AdminSeatInventoryManager()
        {
            InitializeComponent();
            this.Load += AdminSeatInventoryManager_Load;
            btnShowClass1Seats.Click += BtnShowClass1Seats_Click;
            btnShowFreeSeatsByTrain.Click += BtnShowFreeSeatsByTrain_Click;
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
        private void AdminSeatInventoryManager_Load(object sender, EventArgs e)
        {
            lblClass1Result.Text = string.Empty;
        }

        // Cerința (4): Numărul de locuri libere clasă 1 pentru TripCode
        private void BtnShowClass1Seats_Click(object sender, EventArgs e)
        {
            string tripCode = txtTripCode.Text.Trim();
            if (string.IsNullOrEmpty(tripCode))
            {
                MessageBox.Show("Completează mai întâi codul cursei.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("EXEC dbo.sp_GetFreeSeatsClass1ByTripCode @TripCode", conn))
            {
                cmd.Parameters.AddWithValue("@TripCode", tripCode);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        lblClass1Result.Text = $"Cursa '{tripCode}' nu a fost găsită.";
                    }
                    else
                    {
                        int seatsClass1 = Convert.ToInt32(result);
                        lblClass1Result.Text = $"Locuri libere cls.1 pentru '{tripCode}': {seatsClass1}";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la citirea locurilor clasei 1: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Cerința (9): Afișarea numărului total de locuri libere din fiecare tren
        private void BtnShowFreeSeatsByTrain_Click(object sender, EventArgs e)
        {
            // 1) Obținem datele din sp_GetFreeSeatsByTrain
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("EXEC dbo.sp_GetFreeSeatsByTrain", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                try
                {
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la obținerea locurilor libere per tren: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 2) Calea către fișierul RDLC
            string reportPath = Path.Combine(Application.StartupPath, "Reports", "FreeSeatsByTrain.rdlc");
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

            // 3) Configurăm ReportViewer
            reportViewerFreeSeatsByTrain.LocalReport.DataSources.Clear();
            reportViewerFreeSeatsByTrain.LocalReport.ReportPath = reportPath;

            // 4) Adăugăm sursa de date cu exact numele „FreeSeatsByTrain” (aşa cum e în RDLC)
            var rds = new ReportDataSource("FreeSeatsByTrain", dt);
            reportViewerFreeSeatsByTrain.LocalReport.DataSources.Add(rds);

            // 5) Încărcăm raportul
            reportViewerFreeSeatsByTrain.RefreshReport();
        }
    }
}
