using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class SalonAtamaForm : Form
    {
        private ComboBox cmbFilmAdi;
        private ComboBox cmbSalonAdi;
        private NumericUpDown numGun;
        private NumericUpDown numAy;
        private NumericUpDown numYil;
        private Panel panelSaatSeans;
        private Button btnTamamla;
        private Button btnTemizle;

        public SalonAtamaForm()
        {
            InitializeComponent();
            LoadDataFromDatabase();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[SALON ATAMA EKRANI]";
            this.Size = new Size(700, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(245, 245, 245);

            // Başlık paneli
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 40;
            panelHeader.BackColor = Color.FromArgb(70, 80, 90);
            this.Controls.Add(panelHeader);

            Label lblTitle = new Label();
            lblTitle.Text = "[SALON ATAMA EKRANI]";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.Location = new Point(15, 9);
            lblTitle.AutoSize = true;
            panelHeader.Controls.Add(lblTitle);

            Button btnKapat = new Button();
            btnKapat.Text = "X";
            btnKapat.ForeColor = Color.White;
            btnKapat.BackColor = Color.FromArgb(192, 57, 43);
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Size = new Size(40, 40);
            btnKapat.Location = new Point(this.Width - 40, 0);
            btnKapat.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnKapat.Click += (s, e) => this.Close();
            panelHeader.Controls.Add(btnKapat);

            panelHeader.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };
            lblTitle.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };

            int leftX = 20;
            int rightX = 280;

            // FİLM ADI GroupBox
            GroupBox grpFilmAdi = new GroupBox();
            grpFilmAdi.Text = "FİLM ADI";
            grpFilmAdi.Font = new Font("Segoe UI", 9);
            grpFilmAdi.ForeColor = Color.FromArgb(100, 100, 100);
            grpFilmAdi.Location = new Point(leftX, 50);
            grpFilmAdi.Size = new Size(240, 50);
            this.Controls.Add(grpFilmAdi);

            cmbFilmAdi = new ComboBox();
            cmbFilmAdi.Location = new Point(10, 18);
            cmbFilmAdi.Size = new Size(220, 25);
            cmbFilmAdi.Font = new Font("Segoe UI", 10);
            cmbFilmAdi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilmAdi.FlatStyle = FlatStyle.Flat;
            grpFilmAdi.Controls.Add(cmbFilmAdi);

            // SALON ADI GroupBox
            GroupBox grpSalonAdi = new GroupBox();
            grpSalonAdi.Text = "SALON ADI";
            grpSalonAdi.Font = new Font("Segoe UI", 9);
            grpSalonAdi.ForeColor = Color.FromArgb(100, 100, 100);
            grpSalonAdi.Location = new Point(leftX, 105);
            grpSalonAdi.Size = new Size(240, 50);
            this.Controls.Add(grpSalonAdi);

            cmbSalonAdi = new ComboBox();
            cmbSalonAdi.Location = new Point(10, 18);
            cmbSalonAdi.Size = new Size(220, 25);
            cmbSalonAdi.Font = new Font("Segoe UI", 10);
            cmbSalonAdi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSalonAdi.FlatStyle = FlatStyle.Flat;
            grpSalonAdi.Controls.Add(cmbSalonAdi);

            // TARİH GroupBox
            GroupBox grpTarih = new GroupBox();
            grpTarih.Text = "TARİH";
            grpTarih.Font = new Font("Segoe UI", 9);
            grpTarih.ForeColor = Color.FromArgb(100, 100, 100);
            grpTarih.Location = new Point(leftX, 160);
            grpTarih.Size = new Size(240, 55);
            this.Controls.Add(grpTarih);

            // gg/aa/yyyy label
            Label lblTarihFormat = new Label();
            lblTarihFormat.Text = "gg/aa/yyyy";
            lblTarihFormat.Font = new Font("Segoe UI", 8);
            lblTarihFormat.ForeColor = Color.FromArgb(200, 130, 50);
            lblTarihFormat.Location = new Point(155, 0);
            lblTarihFormat.AutoSize = true;
            grpTarih.Controls.Add(lblTarihFormat);

            // Gün
            numGun = new NumericUpDown();
            numGun.Location = new Point(10, 22);
            numGun.Size = new Size(50, 25);
            numGun.Minimum = 1;
            numGun.Maximum = 31;
            numGun.Value = 23;
            numGun.Font = new Font("Segoe UI", 9);
            grpTarih.Controls.Add(numGun);

            // Ay
            numAy = new NumericUpDown();
            numAy.Location = new Point(70, 22);
            numAy.Size = new Size(50, 25);
            numAy.Minimum = 1;
            numAy.Maximum = 12;
            numAy.Value = 5;
            numAy.Font = new Font("Segoe UI", 9);
            grpTarih.Controls.Add(numAy);

            // Yıl
            numYil = new NumericUpDown();
            numYil.Location = new Point(130, 22);
            numYil.Size = new Size(70, 25);
            numYil.Minimum = 2000;
            numYil.Maximum = 2100;
            numYil.Value = 2023;
            numYil.Font = new Font("Segoe UI", 9);
            grpTarih.Controls.Add(numYil);

            // TAMAMLA butonu
            btnTamamla = new Button();
            btnTamamla.Text = "TAMAMLA";
            btnTamamla.Location = new Point(leftX, 220);
            btnTamamla.Size = new Size(240, 35);
            btnTamamla.FlatStyle = FlatStyle.Flat;
            btnTamamla.FlatAppearance.BorderSize = 0;
            btnTamamla.BackColor = Color.FromArgb(230, 160, 60);
            btnTamamla.ForeColor = Color.White;
            btnTamamla.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnTamamla.Cursor = Cursors.Hand;
            btnTamamla.Click += BtnTamamla_Click;
            this.Controls.Add(btnTamamla);

            // TEMİZLE butonu
            btnTemizle = new Button();
            btnTemizle.Text = "TEMİZLE";
            btnTemizle.Location = new Point(leftX, 260);
            btnTemizle.Size = new Size(240, 35);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.BackColor = Color.FromArgb(70, 80, 90);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.Click += BtnTemizle_Click;
            this.Controls.Add(btnTemizle);

            // SAAT/SEANS GroupBox
            GroupBox grpSaatSeans = new GroupBox();
            grpSaatSeans.Text = "SAAT/SEANS";
            grpSaatSeans.Font = new Font("Segoe UI", 9);
            grpSaatSeans.ForeColor = Color.FromArgb(100, 100, 100);
            grpSaatSeans.Location = new Point(rightX, 50);
            grpSaatSeans.Size = new Size(300, 245);
            this.Controls.Add(grpSaatSeans);

            // Saat/Seans paneli
            panelSaatSeans = new Panel();
            panelSaatSeans.Location = new Point(10, 20);
            panelSaatSeans.Size = new Size(280, 215);
            panelSaatSeans.BackColor = Color.White;
            panelSaatSeans.BorderStyle = BorderStyle.FixedSingle;
            panelSaatSeans.AutoScroll = true;
            grpSaatSeans.Controls.Add(panelSaatSeans);

            this.ResumeLayout(false);
        }

        private void LoadDataFromDatabase()
        {
            // Filmleri yükle
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT FilmAdi FROM Filmler ORDER BY FilmAdi";
                    using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, conn))
                    {
                        while (reader.Read())
                        {
                            cmbFilmAdi.Items.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch { }

            // Salonları yükle
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SalonAdi FROM Salonlar ORDER BY SalonAdi";
                    using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, conn))
                    {
                        while (reader.Read())
                        {
                            cmbSalonAdi.Items.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch { }
        }

        private void BtnTamamla_Click(object? sender, EventArgs e)
        {
            if (cmbFilmAdi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen film seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSalonAdi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen salon seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tarih = $"{numGun.Value:00}/{numAy.Value:00}/{numYil.Value}";

            try
            {
                string query = @"INSERT INTO Seanslar (FilmId, SalonId, Tarih) 
                                SELECT f.Id, s.Id, @tarih 
                                FROM Filmler f, Salonlar s 
                                WHERE f.FilmAdi = @filmAdi AND s.SalonAdi = @salonAdi";

                DateTime secilenTarih = new DateTime((int)numYil.Value, (int)numAy.Value, (int)numGun.Value);
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@filmAdi", cmbFilmAdi.SelectedItem?.ToString()),
                    new SqlParameter("@salonAdi", cmbSalonAdi.SelectedItem?.ToString()),
                    new SqlParameter("@tarih", secilenTarih)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);

                MessageBox.Show($"Salon Ataması Tamamlandı!\n\nFilm: {cmbFilmAdi.SelectedItem}\nSalon: {cmbSalonAdi.SelectedItem}\nTarih: {tarih}",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            cmbFilmAdi.SelectedIndex = -1;
            cmbSalonAdi.SelectedIndex = -1;
            numGun.Value = 1;
            numAy.Value = 1;
            numYil.Value = 2023;
            panelSaatSeans.Controls.Clear();
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private void DragForm()
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0xA1, 0x2, 0);
        }
    }
}
