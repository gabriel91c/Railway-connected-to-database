using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RailwayMS
{
    public partial class AdminStationManager: Form
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        public AdminStationManager()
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
        private void AdminStationManager_Load(object sender, EventArgs e)
        {
            RefreshReport();
        }

        private void RefreshReport()
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetStations", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                new SqlDataAdapter(cmd).Fill(dt);
            }

            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\StationsList.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("StationsDS", dt));
            reportViewer1.RefreshReport();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string name = txtStationName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Introduceți numele stației.");
                return;
            }

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_AddStation", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", name);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            txtStationName.Clear();
            RefreshReport();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            string inputId = Microsoft.VisualBasic.Interaction.InputBox("ID-ul stației de modificat:", "Modificare");
            if (!int.TryParse(inputId, out int id)) return;

            string newName = Microsoft.VisualBasic.Interaction.InputBox("Noul nume al stației:", "Modificare");
            if (string.IsNullOrEmpty(newName)) return;

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_UpdateStation", cn))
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
            string inputId = Microsoft.VisualBasic.Interaction.InputBox("ID-ul stației de șters:", "Ștergere");
            if (!int.TryParse(inputId, out int id)) return;

            var confirm = MessageBox.Show($"Sigur doriți să ștergeți stația cu ID = {id}?", "Confirmare", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_DeleteStation", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Eroare la ștergere: " + ex.Message);
                }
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
}