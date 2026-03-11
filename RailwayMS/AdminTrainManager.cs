using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace RailwayMS
{
    public partial class AdminTrainManager : Form
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;


        public AdminTrainManager()
        {
            InitializeComponent();
           
        }
        private void TrainManagerBtn_Click(object sender, EventArgs e)
        {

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

        private void AdminTrainManager_Load(object sender, EventArgs e)
        {
            RefreshReport();
        }

        private void RefreshReport()
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetTrains", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                new SqlDataAdapter(cmd).Fill(dt);
            }

            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\TrainsList.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("TrainsDS", dt));
            reportViewer1.RefreshReport();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string name = txtTrainName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Completează numele trenului.");
                return;
            }

            using (var cn = new SqlConnection(_connectionString))
            {
                cn.Open();

                using (var cmd = new SqlCommand("sp_AddTrain", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.ExecuteNonQuery();
                }
            }

        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            string inputId = Microsoft.VisualBasic.Interaction.InputBox("ID-ul trenului de modificat:", "Modifică tren");
            if (!int.TryParse(inputId, out int id))
            {
                MessageBox.Show("ID invalid.");
                return;
            }

            string newName = Microsoft.VisualBasic.Interaction.InputBox("Noul nume al trenului:", "Modifică tren");
            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Numele nu poate fi gol.");
                return;
            }

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_UpdateTrain", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", newName);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            RefreshReport();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            string inputId = Microsoft.VisualBasic.Interaction.InputBox("ID-ul trenului de șters:", "Șterge tren");
            if (!int.TryParse(inputId, out int id))
            {
                MessageBox.Show("ID invalid.");
                return;
            }

            var confirm = MessageBox.Show("Confirmi ștergerea trenului cu ID = " + id + "?", "Confirmare", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_DeleteTrain", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            RefreshReport();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshReport();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    public partial class AdminMain : Form
    {
        private void TrainManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminTrainManager()) frm.ShowDialog();
            this.Show();
        }

        private void StationManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminStationManager()) frm.ShowDialog();
            this.Show();
        }

        private void RouteManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminTripManager()) frm.ShowDialog();
            this.Show();
        }

        private void CancellationManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminCancellationManager()) frm.ShowDialog();
            this.Show();
        }

        private void WeeklyScheduleManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminWeeklyScheduleManager()) frm.ShowDialog();
            this.Show();
        }

        private void SeatInventoryManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminSeatInventoryManager()) frm.ShowDialog();
            this.Show();
        }

        private void AnalyticsPricingManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminAnalyticsPricingManager()) frm.ShowDialog();
            this.Show();
        }

        private void TimetableReportsManagerBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new AdminTimetableReportsManager()) frm.ShowDialog();
            this.Show();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
}
