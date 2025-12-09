using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class SalonKayitForm : Form
    {
        private TextBox txtSalonAdi;
        private ComboBox cmbKoltukSayisi;
        private Button btnEkle;
        private Panel panelSalonlar;
        private Button btnKapat;

        private List<Salon> salonlar = new List<Salon>();
        private int selectedSalonIndex = -1;

        public SalonKayitForm()
        {
            InitializeComponent();
            LoadDataFromDatabase();
            DisplaySalonlar();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[SALON KAYIT EKRANI]";
            this.Size = new Size(700, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Başlık paneli
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 40;
            panelHeader.BackColor = Color.FromArgb(70, 80, 90);
            this.Controls.Add(panelHeader);

            // Başlık etiketi
            Label lblTitle = new Label();
            lblTitle.Text = "[SALON KAYIT EKRANI]";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.Location = new Point(15, 9);
            lblTitle.AutoSize = true;
            panelHeader.Controls.Add(lblTitle);

            // Kapatma butonu
            btnKapat = new Button();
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

            // Sürükleme
            panelHeader.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };
            lblTitle.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };

            // Üst giriş paneli
            Panel panelGiris = new Panel();
            panelGiris.Location = new Point(20, 55);
            panelGiris.Size = new Size(660, 70);
            panelGiris.BackColor = Color.FromArgb(250, 250, 250);
            panelGiris.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelGiris);

            // SALON ADI
            Label lblSalonAdi = new Label();
            lblSalonAdi.Text = "SALON ADI";
            lblSalonAdi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSalonAdi.ForeColor = Color.FromArgb(50, 50, 50);
            lblSalonAdi.Location = new Point(15, 10);
            lblSalonAdi.AutoSize = true;
            panelGiris.Controls.Add(lblSalonAdi);

            txtSalonAdi = new TextBox();
            txtSalonAdi.Location = new Point(15, 32);
            txtSalonAdi.Size = new Size(170, 25);
            txtSalonAdi.Font = new Font("Segoe UI", 10);
            txtSalonAdi.BorderStyle = BorderStyle.FixedSingle;
            panelGiris.Controls.Add(txtSalonAdi);

            // KOLTUK SAYISI
            Label lblKoltukSayisi = new Label();
            lblKoltukSayisi.Text = "KOLTUK SAYISI";
            lblKoltukSayisi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblKoltukSayisi.ForeColor = Color.FromArgb(50, 50, 50);
            lblKoltukSayisi.Location = new Point(210, 10);
            lblKoltukSayisi.AutoSize = true;
            panelGiris.Controls.Add(lblKoltukSayisi);

            cmbKoltukSayisi = new ComboBox();
            cmbKoltukSayisi.Location = new Point(210, 32);
            cmbKoltukSayisi.Size = new Size(100, 25);
            cmbKoltukSayisi.Font = new Font("Segoe UI", 10);
            cmbKoltukSayisi.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int i = 1; i <= 100; i++)
            {
                cmbKoltukSayisi.Items.Add(i.ToString());
            }
            cmbKoltukSayisi.SelectedIndex = 0;
            panelGiris.Controls.Add(cmbKoltukSayisi);

            // EKLE butonu
            btnEkle = new Button();
            btnEkle.Text = "EKLE";
            btnEkle.Location = new Point(440, 22);
            btnEkle.Size = new Size(200, 40);
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.BackColor = Color.FromArgb(200, 140, 70);
            btnEkle.ForeColor = Color.White;
            btnEkle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.Click += BtnEkle_Click;
            panelGiris.Controls.Add(btnEkle);

            // Salonlar paneli
            panelSalonlar = new Panel();
            panelSalonlar.Location = new Point(20, 140);
            panelSalonlar.Size = new Size(660, 490);
            panelSalonlar.BackColor = Color.FromArgb(250, 250, 250);
            panelSalonlar.BorderStyle = BorderStyle.FixedSingle;
            panelSalonlar.AutoScroll = true;
            this.Controls.Add(panelSalonlar);

            this.ResumeLayout(false);
        }

        private void LoadDataFromDatabase()
        {
            salonlar.Clear();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Id, SalonAdi, Kapasite FROM Salonlar ORDER BY Id";
                    using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, conn))
                    {
                        while (reader.Read())
                        {
                            salonlar.Add(new Salon
                            {
                                Id = reader.GetInt32(0),
                                Ad = reader.GetString(1),
                                KoltukSayisi = reader.GetInt32(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplaySalonlar()
        {
            panelSalonlar.Controls.Clear();

            int col = 0;
            int row = 0;
            int cardWidth = 310;
            int cardHeight = 90;
            int spacing = 10;

            for (int i = 0; i < salonlar.Count; i++)
            {
                var salon = salonlar[i];
                bool isSelected = (i == selectedSalonIndex);

                Panel card = CreateSalonCard(salon, isSelected, i);
                card.Location = new Point(spacing + col * (cardWidth + spacing), spacing + row * (cardHeight + spacing));
                panelSalonlar.Controls.Add(card);

                col++;
                if (col >= 2)
                {
                    col = 0;
                    row++;
                }
            }
        }

        private Panel CreateSalonCard(Salon salon, bool isSelected, int index)
        {
            Panel card = new Panel();
            card.Size = new Size(310, 90);
            card.BackColor = isSelected ? Color.FromArgb(70, 80, 90) : Color.FromArgb(245, 245, 245);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Cursor = Cursors.Hand;
            card.Tag = index;
            card.Click += Card_Click;

            // Sinema ikonu paneli
            Panel iconPanel = new Panel();
            iconPanel.Location = new Point(10, 15);
            iconPanel.Size = new Size(60, 60);
            iconPanel.BackColor = Color.FromArgb(60, 70, 80);
            card.Controls.Add(iconPanel);

            // İkon çizimi
            PictureBox picIcon = new PictureBox();
            picIcon.Location = new Point(0, 0);
            picIcon.Size = new Size(60, 60);
            picIcon.BackColor = Color.Transparent;
            DrawCinemaIcon(picIcon);
            iconPanel.Controls.Add(picIcon);
            picIcon.Click += (s, e) => Card_Click(card, e);

            // Salon adı
            Label lblSalonAdi = new Label();
            lblSalonAdi.Text = salon.Ad;
            lblSalonAdi.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSalonAdi.ForeColor = isSelected ? Color.White : Color.FromArgb(50, 50, 50);
            lblSalonAdi.Location = new Point(80, 15);
            lblSalonAdi.AutoSize = true;
            card.Controls.Add(lblSalonAdi);
            lblSalonAdi.Click += (s, e) => Card_Click(card, e);

            // Koltuk Sayısı label
            Label lblKoltukLabel = new Label();
            lblKoltukLabel.Text = "Koltuk Sayısı:";
            lblKoltukLabel.Font = new Font("Segoe UI", 9);
            lblKoltukLabel.ForeColor = Color.FromArgb(200, 140, 70);
            lblKoltukLabel.Location = new Point(80, 45);
            lblKoltukLabel.AutoSize = true;
            card.Controls.Add(lblKoltukLabel);
            lblKoltukLabel.Click += (s, e) => Card_Click(card, e);

            // Koltuk sayısı değeri
            Label lblKoltukDeger = new Label();
            lblKoltukDeger.Text = salon.KoltukSayisi.ToString();
            lblKoltukDeger.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblKoltukDeger.ForeColor = Color.FromArgb(200, 140, 70);
            lblKoltukDeger.Location = new Point(lblKoltukLabel.Right + 3, 45);
            lblKoltukDeger.AutoSize = true;
            card.Controls.Add(lblKoltukDeger);
            lblKoltukDeger.Click += (s, e) => Card_Click(card, e);

            return card;
        }

        private void DrawCinemaIcon(PictureBox pic)
        {
            Bitmap bmp = new Bitmap(60, 60);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(60, 70, 80));
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Perde/ekran
                using (Pen pen = new Pen(Color.FromArgb(150, 160, 170), 2))
                {
                    // Sol direk
                    g.DrawLine(pen, 10, 10, 10, 35);
                    // Sağ direk
                    g.DrawLine(pen, 35, 10, 35, 35);
                    // Üst çizgi
                    g.DrawLine(pen, 10, 10, 35, 10);
                    // Perde
                    g.FillRectangle(new SolidBrush(Color.FromArgb(100, 110, 120)), 12, 12, 22, 20);
                }

                // Play ikonu
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(150, 160, 170)))
                {
                    Point[] triangle = { new Point(18, 16), new Point(18, 28), new Point(28, 22) };
                    g.FillPolygon(brush, triangle);
                }

                // Koltuklar (3 kişi ikonu)
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(150, 160, 170)))
                {
                    // Sol kişi
                    g.FillEllipse(brush, 8, 40, 8, 8);
                    g.FillRectangle(brush, 8, 48, 8, 10);

                    // Orta kişi
                    g.FillEllipse(brush, 20, 38, 10, 10);
                    g.FillRectangle(brush, 20, 48, 10, 10);

                    // Sağ kişi
                    g.FillEllipse(brush, 34, 40, 8, 8);
                    g.FillRectangle(brush, 34, 48, 8, 10);
                }
            }
            pic.Image = bmp;
        }

        private void Card_Click(object? sender, EventArgs e)
        {
            if (sender is Panel card && card.Tag is int index)
            {
                selectedSalonIndex = index;
                DisplaySalonlar();
            }
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSalonAdi.Text))
            {
                MessageBox.Show("Lütfen salon adı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int koltukSayisi = int.Parse(cmbKoltukSayisi.SelectedItem?.ToString() ?? "1");

            try
            {
                string query = "INSERT INTO Salonlar (SalonAdi, Kapasite) VALUES (@salonAdi, @kapasite)";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@salonAdi", txtSalonAdi.Text.ToUpper().Trim()),
                    new SqlParameter("@kapasite", koltukSayisi)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    txtSalonAdi.Clear();
                    cmbKoltukSayisi.SelectedIndex = 0;
                    LoadDataFromDatabase();
                    DisplaySalonlar();
                    MessageBox.Show("Salon başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Form sürükleme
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

    // Salon sınıfı
    public class Salon
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public int KoltukSayisi { get; set; }
    }
}
