using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace RailwayMS
{
    public partial class UserHistory : Form
    {
        // Connection string către baza de date
        private readonly string _cs =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;

        // ID-ul pasagerului curent (preia-l din contextul de login în practică)
        private readonly int _currentPassengerId = 1;

        // Lista de imagini din Resources pentru slideshow
        private readonly List<Image> _images;
        private int _currentImageIndex = 0;

        public UserHistory()
        {
            InitializeComponent();

            // 1) Încarcă imaginile direct din Resources
            _images = new List<Image>
            {
                Properties.Resources.train1,
                Properties.Resources.train2,
                Properties.Resources.train3,
                Properties.Resources.train4,
                Properties.Resources.train5
                // dacă ai și alte imagini, adaugă-le aici
            };

            // 2) Configurează PictureBox-ul și afișează prima imagine
            pictureBoxSlideshow.SizeMode = PictureBoxSizeMode.Zoom;
            if (_images.Any())
                pictureBoxSlideshow.Image = _images[0];
        }

        private void UserHistory_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            // 1) Obține datele
            DataTable dt = new DataTable();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("sp_GetAllTicketsByUser", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pid", _currentPassengerId);
                new SqlDataAdapter(cmd).Fill(dt);
            }

            // 2) Configurează ReportViewer
            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            reportViewer1.LocalReport.ReportPath = "Reports\\MyHistory.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("MyHistoryDS", dt));
            reportViewer1.RefreshReport();
        }

        private void btnNextImage_Click(object sender, EventArgs e)
        {
            if (!_images.Any()) return;

            // Parcurgem circular lista de imagini
            _currentImageIndex = (_currentImageIndex + 1) % _images.Count;
            pictureBoxSlideshow.Image = _images[_currentImageIndex];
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
            // Dacă apăsăm din nou pe istoric, reîmprospătăm raportul
            LoadReport();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
