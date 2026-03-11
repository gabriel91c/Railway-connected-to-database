using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace RailwayMS
{
    public partial class UserSearchRoutes : Form
    {
        // Preia connection-string din App.config
        private readonly string _connectionString =
            ConfigurationManager
                .ConnectionStrings["RailwayMS"]
                .ConnectionString;

        public UserSearchRoutes()
        {
            InitializeComponent();

            
        }

        private void UserSearchRoutes_Load(object sender, EventArgs e)
        {
            try
            {
                // Populează combo-ul cu toate stațiile din tabelă
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(
                          "SELECT StationName FROM Stations ORDER BY StationName", cn))
                {
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    cbDestination.DisplayMember = "StationName";
                    cbDestination.ValueMember = "StationName";
                    cbDestination.DataSource = dt;
                }

                // Configurează picker-ele de oră
                dtpStart.Format = DateTimePickerFormat.Time;
                dtpStart.ShowUpDown = true;
                dtpEnd.Format = DateTimePickerFormat.Time;
                dtpEnd.ShowUpDown = true;

                // Pregătește ReportViewer
                reportViewer1.Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Eroare la încărcare: " + ex.Message,
                    "Eroare",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnByDays_Click(object sender, EventArgs e)
        {
            // 1) Orar spre destinație ordonat după ziua săptămânii
            var dest = cbDestination.Text;
            const string sql = @"
                SELECT d.DayName,
                       fs.StationName AS FromStation,
                       t.DepartureTime,
                       t.ArrivalTime
                  FROM Trips t
                  JOIN DaysOfWeek d ON t.DayCode              = d.DayCode
                  JOIN Stations fs  ON t.DepartureStationID   = fs.StationID
                  JOIN Stations ts  ON t.DestinationStationID = ts.StationID
                 WHERE ts.StationName = @dest
                 ORDER BY t.DayCode, t.DepartureTime;
            ";

            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@dest", dest);
                new SqlDataAdapter(cmd).Fill(dt);
            }

            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\SearchRoutesByDays.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("TripsDataSet", dt));
            reportViewer1.RefreshReport();
        }

        private void BtnByInterval_Click(object sender, EventArgs e)
        {
            // 2) Orar spre destinație între orele X și Y
            var dest = cbDestination.Text;
            var startTime = dtpStart.Value.TimeOfDay;
            var endTime = dtpEnd.Value.TimeOfDay;

            // Vom apela stored procedure sp_GetRoutesByInterval
            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetRoutesByInterval", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@dest", dest);
                cmd.Parameters.AddWithValue("@start", startTime);
                cmd.Parameters.AddWithValue("@end", endTime);

                new SqlDataAdapter(cmd).Fill(dt);
            }

            // Reconfigurăm ReportViewer pentru raportul pe interval
            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\SearchRoutesByInterval.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();

            // Numele „RoutesIntervalDS” trebuie să coincida cu cel definit în RDLC
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("RoutesIntervalDS", dt));

            reportViewer1.RefreshReport();
        }



        private void SearchRBtn_Click(object sender, EventArgs e)
        {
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
