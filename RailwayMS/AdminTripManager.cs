using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace RailwayMS
{
    public partial class AdminTripManager : Form
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        public AdminTripManager()
        {
            InitializeComponent();
            LoadComboBoxes();      // încarcă trenuri, stații, zile
            dtpDeparture.Format = DateTimePickerFormat.Time;
            dtpDeparture.ShowUpDown = true;
            dtpArrival.Format = DateTimePickerFormat.Time;
            dtpArrival.ShowUpDown = true;
        }

        private void AdminTripManager_Load(object sender, EventArgs e)
        {
            RefreshReport();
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

        private void LoadComboBoxes()
        {
            DataTable dt;

            // 1. Trenuri
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT TrainID, TrainName FROM dbo.Trains ORDER BY TrainName", cn))
            {
                dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            cmbTrain.DisplayMember = "TrainName";   // textul afișat
            cmbTrain.ValueMember = "TrainID";     // valoarea (ID)  
            cmbTrain.DataSource = dt;

            // 2. Stații de plecare
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT StationID, StationName FROM dbo.Stations ORDER BY StationName", cn))
            {
                dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            cmbDeparture.DisplayMember = "StationName";
            cmbDeparture.ValueMember = "StationID";
            cmbDeparture.DataSource = dt;

            // 3. Stații de destinație (poate aceeași tabelă ca plecare)
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT StationID, StationName FROM dbo.Stations ORDER BY StationName", cn))
            {
                dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            cmbDestination.DisplayMember = "StationName";
            cmbDestination.ValueMember = "StationID";
            cmbDestination.DataSource = dt;

            // 4. Zilele săptămânii
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT DayCode, DayName FROM dbo.DaysOfWeek ORDER BY DayCode", cn))
            {
                dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
            }
            cmbDay.DisplayMember = "DayName";
            cmbDay.ValueMember = "DayCode";
            cmbDay.DataSource = dt;
        }


        private void RefreshReport()
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetTrips", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                new SqlDataAdapter(cmd).Fill(dt);
            }

            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\TripsList.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("TripsDS", dt));
            reportViewer1.RefreshReport();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1) Verificare cod
            string code = txtTripCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Introduceți codul cursei.");
                return;
            }

            // 2) Verificare că s‐au selectat valorile (ID) din combo‐uri
            if (cmbTrain.SelectedValue == null)
            {
                MessageBox.Show("Selectați un tren.");
                return;
            }
            if (cmbDeparture.SelectedValue == null)
            {
                MessageBox.Show("Selectați o stație de plecare.");
                return;
            }
            if (cmbDestination.SelectedValue == null)
            {
                MessageBox.Show("Selectați o stație de destinație.");
                return;
            }
            if (cmbDay.SelectedValue == null)
            {
                MessageBox.Show("Selectați o zi a săptămânii.");
                return;
            }

            // 3) Citiți ID‐urile direct din SelectedValue
            int trainID = Convert.ToInt32(cmbTrain.SelectedValue);
            int fromID = Convert.ToInt32(cmbDeparture.SelectedValue);
            int toID = Convert.ToInt32(cmbDestination.SelectedValue);
            byte dayCode = Convert.ToByte(cmbDay.SelectedValue);

            // 4) Validări suplimentare
            if (fromID == toID)
            {
                MessageBox.Show("Stația de plecare și destinația nu pot fi identice.");
                return;
            }

            TimeSpan depTime = dtpDeparture.Value.TimeOfDay;
            TimeSpan arrTime = dtpArrival.Value.TimeOfDay;
            if (arrTime <= depTime)
            {
                MessageBox.Show("Ora sosire trebuie să fie după ora plecare.");
                return;
            }

            decimal price = nudPrice.Value;
            if (price <= 0)
            {
                MessageBox.Show("Prețul trebuie să fie mai mare decât zero.");
                return;
            }

            int seatsC1 = (int)nudClass1.Value;
            if (seatsC1 < 0)
            {
                MessageBox.Show("Numărul de locuri la clasa 1 trebuie să fie pozitiv.");
                return;
            }

            int seatsC2 = (int)nudClass2.Value;
            if (seatsC2 < 0)
            {
                MessageBox.Show("Numărul de locuri la clasa 2 trebuie să fie pozitiv.");
                return;
            }

            // 5) Apelează procedura sp_AddTrip
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_AddTrip", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@train", trainID);
                    cmd.Parameters.AddWithValue("@from", fromID);
                    cmd.Parameters.AddWithValue("@to", toID);
                    cmd.Parameters.AddWithValue("@day", dayCode);
                    cmd.Parameters.AddWithValue("@dep", depTime);
                    cmd.Parameters.AddWithValue("@arr", arrTime);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@c1", seatsC1);
                    cmd.Parameters.AddWithValue("@c2", seatsC2);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cursa a fost adăugată cu succes!");
                RefreshReport();  // reîmprospătează raportul
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la adăugare: " + ex.Message);
            }
        }









        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Pasul 1: Cerem codul cursei de modificat
            string tripCode = Microsoft.VisualBasic.Interaction.InputBox(
                "Introdu codul cursei pe care dorești să o modifici (ex: IR101):",
                "Modifică cursă");

            tripCode = tripCode?.Trim();
            if (string.IsNullOrEmpty(tripCode))
            {
                // Dacă utilizatorul a apăsat Cancel sau a introdus un șir gol
                MessageBox.Show("Nu ai introdus niciun cod de cursă.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal currentPrice;
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("SELECT Price FROM Trips WHERE TripCode = @code", cn))
                {
                    cmd.Parameters.AddWithValue("@code", tripCode);
                    cn.Open();

                    object result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show($"Cursa cu codul '{tripCode}' nu a fost găsită.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    currentPrice = Convert.ToDecimal(result);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la verificarea cursei: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string inputNewPrice = Microsoft.VisualBasic.Interaction.InputBox(
                $"Prețul curent pentru cursa '{tripCode}' este {currentPrice:C2}. Introdu noul preț:",
                "Modifică preț cursă",
                currentPrice.ToString());

            inputNewPrice = inputNewPrice?.Trim();
            if (string.IsNullOrEmpty(inputNewPrice))
            {
                MessageBox.Show("Nu ai introdus niciun preț.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(inputNewPrice, out decimal newPrice))
            {
                MessageBox.Show("Format incorect pentru preț. Te rugăm să introduci o valoare zecimală (ex: 125.50).", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPrice <= 0)
            {
                MessageBox.Show("Prețul trebuie să fie mai mare decât zero.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_UpdateTripPrice", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@tripCode", tripCode);
                    cmd.Parameters.AddWithValue("@newPrice", newPrice);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"Prețul cursei '{tripCode}' a fost actualizat cu succes la {newPrice:C2}.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshReport();  
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Eroare la actualizare: {ex.Message}", "Eroare SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare neașteptată: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            string inputCode = Microsoft.VisualBasic.Interaction.InputBox("Codul cursei de șters:", "Șterge");
            if (string.IsNullOrWhiteSpace(inputCode)) return;

            var confirm = MessageBox.Show("Confirmi ștergerea cursei cu cod: " + inputCode + "?", "Confirmare", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_DeleteTrip", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@tripCode", inputCode);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            RefreshReport();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshReport();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
