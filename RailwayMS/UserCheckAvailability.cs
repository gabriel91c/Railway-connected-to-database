using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace RailwayMS
{
    public partial class UserCheckAvailability : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        public UserCheckAvailability()
        {
            InitializeComponent();

            this.Load += UserCheckAvailability_Load;
            btnCheckClass1.Click += BtnCheckClass1_Click;
            btnLoadAll.Click += BtnLoadAll_Click;
            ExitBtn.Click += (s, e) => this.Close();
        }

        private void UserCheckAvailability_Load(object sender, EventArgs e)
        {
            LoadTripCodes();
            reportViewer1.Reset();
        }

        private void LoadTripCodes()
        {
            const string sql = "SELECT TripCode FROM Trips ORDER BY TripCode";
            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, cn))
                new SqlDataAdapter(cmd).Fill(dt);

            cbTripCodes.DisplayMember = "TripCode";
            cbTripCodes.ValueMember = "TripCode";
            cbTripCodes.DataSource = dt;
        }

        // Cerinţa 4: număr locuri libere clasă 1 pentru un TripCode
        private void BtnCheckClass1_Click(object sender, EventArgs e)
        {
            var code = cbTripCodes.Text;
            var dt = new DataTable();

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetAvailabilityByTrip", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@code", code);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            lblClass1Result.Text = $"Raport disponibil pentru cursa {code}.";
            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\AvailabilityByTrip.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("AvailabilityByTripDS", dt));
            reportViewer1.RefreshReport();
        }

        // Cerinţa 9: total locuri libere pentru fiecare tren
        private void BtnLoadAll_Click(object sender, EventArgs e)
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "SELECT TripCode, SeatsClass1 + SeatsClass2 AS TotalSeats FROM Trips ORDER BY TripCode", cn))
            {
                new SqlDataAdapter(cmd).Fill(dt);
            }

            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\AvailabilityAllTrips.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("AvailabilityAllTripsDS", dt));
            reportViewer1.RefreshReport();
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

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
