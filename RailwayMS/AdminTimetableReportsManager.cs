using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;
using SD = System.Data;  

namespace RailwayMS
{
    public partial class AdminTimetableReportsManager : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        // Stocăm ultimul DataTable încărcat pentru export
        private SD.DataTable lastTimetable = null;

        public AdminTimetableReportsManager()
        {
            InitializeComponent();
        }

        private void AdminTimetableReportsManager_Load(object sender, EventArgs e)
        {
            // La pornire, ReportViewer este gol
            reportViewerTimetable.LocalReport.DataSources.Clear();
            lastTimetable = null;
        }

        // Cerința (3): orar trenuri spre destinația D, ordonat după ziua săptămânii
        private void BtnShowTimetable_Click(object sender, EventArgs e)
        {
            string destination = txtDestination.Text.Trim();
            if (string.IsNullOrEmpty(destination))
            {
                MessageBox.Show("Introdu denumirea stației destinație.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dt = new SD.DataTable();
            using (var conn = new System.Data.SqlClient.SqlConnection(_connectionString))
            using (var cmd = new System.Data.SqlClient.SqlCommand("EXEC dbo.sp_GetTimetableByDestination @DestinationStationName", conn))
            {
                cmd.Parameters.AddWithValue("@DestinationStationName", destination);
                try
                {
                    using (var adapter = new System.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la generarea orarului: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            lastTimetable = dt;
            LoadReportViewer(dt);
        }

        // Cerința (5): orar plecări spre D între orele X–Y
        private void BtnShowTimetableRange_Click(object sender, EventArgs e)
        {
            string destination = txtDestination.Text.Trim();
            if (string.IsNullOrEmpty(destination))
            {
                MessageBox.Show("Introdu denumirea stației destinație.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!TimeSpan.TryParse(txtTimeFrom.Text, out TimeSpan timeFrom))
            {
                MessageBox.Show("Ora „de la” trebuie în format HH:mm.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!TimeSpan.TryParse(txtTimeTo.Text, out TimeSpan timeTo))
            {
                MessageBox.Show("Ora „până la” trebuie în format HH:mm.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dt = new SD.DataTable();
            using (var conn = new System.Data.SqlClient.SqlConnection(_connectionString))
            using (var cmd = new System.Data.SqlClient.SqlCommand(
                       "EXEC dbo.sp_GetTimetableByDestinationTimeRange @DestinationStationName, @TimeFrom, @TimeTo", conn))
            {
                cmd.Parameters.AddWithValue("@DestinationStationName", destination);
                cmd.Parameters.AddWithValue("@TimeFrom", timeFrom);
                cmd.Parameters.AddWithValue("@TimeTo", timeTo);

                try
                {
                    using (var adapter = new System.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la generarea orarului pe interval: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            lastTimetable = dt;
            LoadReportViewer(dt);
        }

        // Încarcă DataTable-ul în ReportViewer folosind Timetable.rdlc
        private void LoadReportViewer(SD.DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Nu s-au găsit curse pentru criteriile date.", "Informație", MessageBoxButtons.OK, MessageBoxIcon.Information);
                reportViewerTimetable.LocalReport.DataSources.Clear();
                reportViewerTimetable.RefreshReport();
                return;
            }

            string reportPath = Path.Combine(Application.StartupPath, "Reports", "Timetable.rdlc");
            if (!File.Exists(reportPath))
            {
                MessageBox.Show(
                    $"Fișierul de raport nu a fost găsit:\n{reportPath}\n\nVerifică proprietățile \"Copy to Output Directory = Copy if newer\".",
                    "Raport lipsă",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            reportViewerTimetable.LocalReport.DataSources.Clear();
            reportViewerTimetable.LocalReport.ReportPath = reportPath;

            // Numele „Timetable” trebuie să coincidă cu dataset-ul definit în Timetable.rdlc
            var rds = new ReportDataSource("Timetable", dt);
            reportViewerTimetable.LocalReport.DataSources.Add(rds);

            reportViewerTimetable.RefreshReport();
        }

        // Cerința (10a): export Excel din ultima căutare
        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (lastTimetable == null || lastTimetable.Rows.Count == 0)
            {
                MessageBox.Show("Nu există tabel de exportat.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet sheet = workbook.ActiveSheet;

                // Header
                for (int c = 0; c < lastTimetable.Columns.Count; c++)
                {
                    sheet.Cells[1, c + 1] = lastTimetable.Columns[c].ColumnName;
                }

                // Date
                for (int r = 0; r < lastTimetable.Rows.Count; r++)
                {
                    for (int c = 0; c < lastTimetable.Columns.Count; c++)
                    {
                        sheet.Cells[r + 2, c + 1] = lastTimetable.Rows[r][c]?.ToString() ?? "";
                    }
                }

                sheet.Columns.AutoFit();

                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string path = Path.Combine(desktop, $"Timetable_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                workbook.SaveAs(path);
                workbook.Close();
                excelApp.Quit();

                MessageBox.Show($"Orarul a fost exportat în Excel:\n{path}", "Export Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la exportul în Excel: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        // Cerința (10b): export Word din ultima căutare
        private void BtnExportWord_Click(object sender, EventArgs e)
        {
            if (lastTimetable == null || lastTimetable.Rows.Count == 0)
            {
                MessageBox.Show("Nu există tabel de exportat.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var wordApp = new Word.Application();
                Word.Document doc = wordApp.Documents.Add();

                int rows = lastTimetable.Rows.Count + 1;
                int cols = lastTimetable.Columns.Count;
                Word.Table table = doc.Tables.Add(doc.Range(0, 0), rows, cols);
                table.Borders.Enable = 1;

                // Header
                for (int c = 0; c < cols; c++)
                {
                    table.Cell(1, c + 1).Range.Text = lastTimetable.Columns[c].ColumnName;
                    table.Cell(1, c + 1).Range.Font.Bold = 1;
                }

                // Date
                for (int r = 0; r < lastTimetable.Rows.Count; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        string cellText = lastTimetable.Rows[r][c]?.ToString() ?? "";
                        table.Cell(r + 2, c + 1).Range.Text = cellText;
                    }
                }

                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string path = Path.Combine(desktop, $"Timetable_{DateTime.Now:yyyyMMdd_HHmmss}.docx");
                doc.SaveAs2(path);
                doc.Close();
                wordApp.Quit();

                MessageBox.Show($"Orarul a fost exportat în Word:\n{path}", "Export Word", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la exportul în Word: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
