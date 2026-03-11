using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;


namespace RailwayMS
{
    public partial class UserBookTickets : Form
    {
        private readonly string _cs =
            ConfigurationManager.ConnectionStrings["RailwayMS"].ConnectionString;
        private int _selectedTripID;
        private decimal _pricePerSeat;

        public UserBookTickets()
        {
            InitializeComponent();

        }

        private void UserBookTickets_Load(object sender, EventArgs e)
        {
            // Încarcă lista de curse (TripCode) în ComboBox
            var dt = new DataTable();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("SELECT TripID, TripCode, Price FROM Trips ORDER BY TripCode", cn))
                new SqlDataAdapter(cmd).Fill(dt);

            cbTripCodes.DisplayMember = "TripCode";
            cbTripCodes.ValueMember = "TripID";
            cbTripCodes.DataSource = dt;
        }

        private void CbTripCodes_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Când schimbăm cursa, afișăm locurile disponibile și prețul
            if (cbTripCodes.SelectedItem == null) return;
            var row = (cbTripCodes.SelectedItem as DataRowView).Row;
            _selectedTripID = (int)row["TripID"];
            _pricePerSeat = (decimal)row["Price"];

            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                "SELECT SeatsClass1, SeatsClass2 FROM Trips WHERE TripID = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", _selectedTripID);
                cn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        lblAvailCl1.Text = $"Clasă 1: {rdr.GetInt32(0)}";
                        lblAvailCl2.Text = $"Clasă 2: {rdr.GetInt32(1)}";
                    }
                }
            }
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            int want1 = (int)nudClass1.Value;
            int want2 = (int)nudClass2.Value;
            if (want1 + want2 == 0)
            {
                MessageBox.Show("Alege măcar un loc de rezervat.", "Atenție");
                return;
            }

            using (var cn = new SqlConnection(_cs))
            {
                cn.Open();
                using (var tr = cn.BeginTransaction())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.Transaction = tr;

                    try
                    {
                        // 1) Verificăm și actualizăm locurile
                        cmd.CommandText = @"
UPDATE Trips
SET 
    SeatsClass1 = SeatsClass1 - @want1,
    SeatsClass2 = SeatsClass2 - @want2
WHERE TripID = @id
  AND SeatsClass1 >= @want1
  AND SeatsClass2 >= @want2;
";
                        cmd.Parameters.AddWithValue("@want1", want1);
                        cmd.Parameters.AddWithValue("@want2", want2);
                        cmd.Parameters.AddWithValue("@id", _selectedTripID);
                        int updated = cmd.ExecuteNonQuery();
                        if (updated == 0)
                            throw new Exception("Nu sunt suficiente locuri disponibile.");

                        // 2) Inserează biletul în tabela Tickets
                        cmd.Parameters.Clear();
                        cmd.CommandText = @"
INSERT INTO Tickets (PassengerID, TripID, SeatsClass1, SeatsClass2, TotalPrice)
VALUES (@pid, @id, @want1, @want2, @price)";
                        // presupunem că id-ul pasagerului curent e salvat undeva, de ex.:
                        int passengerId = /* preiei din sesiune/Login */ 1;
                        decimal totalPrice = want1 * _pricePerSeat + want2 * _pricePerSeat;
                        cmd.Parameters.AddWithValue("@pid", passengerId);
                        cmd.Parameters.AddWithValue("@id", _selectedTripID);
                        cmd.Parameters.AddWithValue("@want1", want1);
                        cmd.Parameters.AddWithValue("@want2", want2);
                        cmd.Parameters.AddWithValue("@price", totalPrice);
                        cmd.ExecuteNonQuery();

                        tr.Commit();
                        string passengerEmail;
                        using (var cmd2 = new SqlCommand(
                            "SELECT email FROM Passenger WHERE id = @pid", cn))
                        {
                            cmd2.Parameters.AddWithValue("@pid", passengerId);
                            using (var rdr2 = cmd2.ExecuteReader())
                            {
                                rdr2.Read();
                                passengerEmail = rdr2.GetString(0);
                            }
                        }

                        // Construieste subiectul si corpul email-ului
                        string subject = $"Confirmare rezervare tren #{_selectedTripID}";
                        string body =
                            $"Salut,\n\nAi rezervat cu succes {want1} loc(uri) Clasa1 și {want2} loc(uri) Clasa2 " +
                            $"pentru cursa {_selectedTripID}.\nTotal de plată: {totalPrice:C2}\n\nMulțumim că ai ales RailwayMS!";

                        // Trimite email-ul
                        try
                        {
                            SendConfirmationEmail(passengerEmail, subject, body);
                        }
                        catch (Exception exMail)
                        {
                            MessageBox.Show("Rezervarea s-a făcut, dar nu s-a putut trimite email-ul:\n"
                                            + exMail.Message, "Atenție");
                        }


                        MessageBox.Show(
                            $"Bilet rezervat cu succes! Total de plată: {totalPrice:C2}",
                            "Succes");
                        // reîncărcăm disponibilitatea
                        CbTripCodes_SelectedIndexChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        tr.Rollback();
                        MessageBox.Show(ex.Message, "Eroare la rezervare");
                    }
                }
            }
        }

        private void SendConfirmationEmail(string toEmail, string subject, string body)
        {
            // 1. Configurare mesaj
            var msg = new MailMessage();
            msg.From = new MailAddress("begurusalina@gmail.com", "RailwayMS");
            msg.To.Add(toEmail);
            msg.Subject = subject;
            msg.Body = body;
            msg.IsBodyHtml = false;

            // 2. Configurare SMTP (Gmail)
            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential("begurusalina@gmail.com", "xhdn qddt jqmz kjcw");
                smtp.Send(msg);
            }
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
