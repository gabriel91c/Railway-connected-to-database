// AdminAnalyticsPricingManager.cs

using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace RailwayMS
{
    public partial class AdminAnalyticsPricingManager : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        public AdminAnalyticsPricingManager()
        {
            InitializeComponent();
            
        }

        private void AdminAnalyticsPricingManager_Load(object sender, EventArgs e)
        {
            lblLongestTrip.Text = string.Empty;
            lblAvgPrice.Text = string.Empty;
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
        // Cerința (6): „Determină cursa cu cea mai lungă durată”
        private void BtnShowLongestTrip_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("EXEC dbo.sp_GetLongestTrip", conn))
            {
                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string tripCode = reader["TripCode"].ToString();
                            int duration = Convert.ToInt32(reader["DurationMinutes"]);
                            lblLongestTrip.Text = $"Cursa cu durata maximă: {tripCode} ({duration} minute)";
                        }
                        else
                        {
                            lblLongestTrip.Text = "Nu există curse în tabel.";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Eroare la determinarea cursei cu durata maximă: {ex.Message}",
                        "Eroare",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // Cerința (7): „Calculează prețul mediu al biletului spre o destinație”
        private void BtnShowAvgPrice_Click(object sender, EventArgs e)
        {
            string destName = txtDestination.Text.Trim();
            if (string.IsNullOrEmpty(destName))
            {
                MessageBox.Show(
                    "Introdu denumirea stației de destinație.",
                    "Atenție",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("EXEC dbo.sp_GetAvgPriceByDestination @DestinationStationName", conn))
            {
                cmd.Parameters.AddWithValue("@DestinationStationName", destName);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result == DBNull.Value || result == null)
                    {
                        lblAvgPrice.Text = $"Nu există bilete spre '{destName}'.";
                    }
                    else
                    {
                        decimal avgPrice = Convert.ToDecimal(result);
                        lblAvgPrice.Text = $"Preț mediu bilet spre '{destName}': {avgPrice:F2} lei";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Eroare la calculul prețului mediu: {ex.Message}",
                        "Eroare",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
    }
}
