using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class BiletOlusturmaForm : Form
    {
        private TextBox txtBiletNumarasi;
        private TextBox txtAdSoyad;
        private TextBox txtTelefon;
        private ComboBox cmbFilmAdi;
        private ComboBox cmbTarih;
        private ListBox lstSaatSeans;
        private ComboBox cmbSalonAdi;
        private ComboBox cmbBiletTuru;
        private TextBox txtSecilenKoltuklar;
        private Panel panelKoltuklar;
        private Button btnOlustur;
        private Button btnTemizle;

        private List<Button> koltukButtons = new List<Button>();
        private List<int> secilenKoltuklar = new List<int>();
        private List<int> doluKoltuklar = new List<int> { 3, 7, 12, 15, 23, 28, 35 }; // Örnek dolu koltuklar

        public BiletOlusturmaForm()
        {
            InitializeComponent();
            GenerateBiletNumarasi();
            LoadDataFromDatabase();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[BİLET OLUŞTURMA EKRANI]";
            this.Size = new Size(850, 750);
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
            lblTitle.Text = "[BİLET OLUŞTURMA EKRANI]";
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
            int rightX = 250;

            // BİLET NUMARASI
            CreateGroupBox("BİLET NUMARASI", leftX, 50, 220, 50, out GroupBox grpBiletNo);
            txtBiletNumarasi = new TextBox();
            txtBiletNumarasi.Location = new Point(10, 20);
            txtBiletNumarasi.Size = new Size(200, 25);
            txtBiletNumarasi.Font = new Font("Segoe UI", 10);
            txtBiletNumarasi.BorderStyle = BorderStyle.None;
            txtBiletNumarasi.ReadOnly = true;
            txtBiletNumarasi.BackColor = Color.White;
            grpBiletNo.Controls.Add(txtBiletNumarasi);

            // AD SOYAD
            CreateGroupBox("AD SOYAD", leftX, 105, 220, 50, out GroupBox grpAdSoyad);
            txtAdSoyad = new TextBox();
            txtAdSoyad.Location = new Point(10, 20);
            txtAdSoyad.Size = new Size(200, 25);
            txtAdSoyad.Font = new Font("Segoe UI", 10);
            txtAdSoyad.BorderStyle = BorderStyle.None;
            grpAdSoyad.Controls.Add(txtAdSoyad);

            // TELEFON NUMARASI
            CreateGroupBox("TELEFON NUMARASI", leftX, 160, 220, 50, out GroupBox grpTelefon);
            txtTelefon = new TextBox();
            txtTelefon.Location = new Point(10, 20);
            txtTelefon.Size = new Size(200, 25);
            txtTelefon.Font = new Font("Segoe UI", 10);
            txtTelefon.BorderStyle = BorderStyle.None;
            grpTelefon.Controls.Add(txtTelefon);

            // FİLM ADI
            CreateGroupBox("FİLM ADI", leftX, 215, 220, 50, out GroupBox grpFilmAdi);
            cmbFilmAdi = new ComboBox();
            cmbFilmAdi.Location = new Point(10, 18);
            cmbFilmAdi.Size = new Size(200, 25);
            cmbFilmAdi.Font = new Font("Segoe UI", 10);
            cmbFilmAdi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilmAdi.FlatStyle = FlatStyle.Flat;
            grpFilmAdi.Controls.Add(cmbFilmAdi);

            // TARİH
            GroupBox grpTarih = new GroupBox();
            grpTarih.Text = "TARİH";
            grpTarih.Font = new Font("Segoe UI", 9);
            grpTarih.ForeColor = Color.FromArgb(100, 100, 100);
            grpTarih.Location = new Point(leftX, 270);
            grpTarih.Size = new Size(220, 50);
            this.Controls.Add(grpTarih);

            Label lblTarihFormat = new Label();
            lblTarihFormat.Text = "gg/aa/yyyy";
            lblTarihFormat.Font = new Font("Segoe UI", 8);
            lblTarihFormat.ForeColor = Color.FromArgb(200, 130, 50);
            lblTarihFormat.Location = new Point(120, 0);
            lblTarihFormat.AutoSize = true;
            grpTarih.Controls.Add(lblTarihFormat);

            cmbTarih = new ComboBox();
            cmbTarih.Location = new Point(10, 18);
            cmbTarih.Size = new Size(200, 25);
            cmbTarih.Font = new Font("Segoe UI", 10);
            cmbTarih.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTarih.FlatStyle = FlatStyle.Flat;
            cmbTarih.Items.AddRange(new string[] { "25/12/2024", "26/12/2024", "27/12/2024" });
            grpTarih.Controls.Add(cmbTarih);

            // SAAT/SEANS
            CreateGroupBox("SAAT/SEANS", leftX, 325, 220, 70, out GroupBox grpSeans);
            lstSaatSeans = new ListBox();
            lstSaatSeans.Location = new Point(10, 18);
            lstSaatSeans.Size = new Size(200, 45);
            lstSaatSeans.Font = new Font("Segoe UI", 9);
            lstSaatSeans.BorderStyle = BorderStyle.None;
            lstSaatSeans.Items.AddRange(new string[] { "10:00", "13:00", "16:00", "19:00", "22:00" });
            grpSeans.Controls.Add(lstSaatSeans);

            // SALON ADI
            CreateGroupBox("SALON ADI", leftX, 400, 220, 50, out GroupBox grpSalon);
            cmbSalonAdi = new ComboBox();
            cmbSalonAdi.Location = new Point(10, 18);
            cmbSalonAdi.Size = new Size(200, 25);
            cmbSalonAdi.Font = new Font("Segoe UI", 10);
            cmbSalonAdi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSalonAdi.FlatStyle = FlatStyle.Flat;
            cmbSalonAdi.SelectedIndexChanged += CmbSalonAdi_SelectedIndexChanged;
            grpSalon.Controls.Add(cmbSalonAdi);

            // BİLET TÜRÜ
            CreateGroupBox("BİLET TÜRÜ", leftX, 455, 220, 50, out GroupBox grpBiletTuru);
            cmbBiletTuru = new ComboBox();
            cmbBiletTuru.Location = new Point(10, 18);
            cmbBiletTuru.Size = new Size(200, 25);
            cmbBiletTuru.Font = new Font("Segoe UI", 10);
            cmbBiletTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBiletTuru.FlatStyle = FlatStyle.Flat;
            cmbBiletTuru.Items.AddRange(new string[] { "TAM", "ÖĞRENCİ", "ÇOCUK" });
            grpBiletTuru.Controls.Add(cmbBiletTuru);

            // SEÇİLEN KOLTUK(LAR)
            CreateGroupBox("SEÇİLEN KOLTUK(LAR)", leftX, 510, 220, 50, out GroupBox grpKoltuklar);
            txtSecilenKoltuklar = new TextBox();
            txtSecilenKoltuklar.Location = new Point(10, 20);
            txtSecilenKoltuklar.Size = new Size(200, 25);
            txtSecilenKoltuklar.Font = new Font("Segoe UI", 10);
            txtSecilenKoltuklar.BorderStyle = BorderStyle.None;
            txtSecilenKoltuklar.ReadOnly = true;
            txtSecilenKoltuklar.BackColor = Color.White;
            grpKoltuklar.Controls.Add(txtSecilenKoltuklar);

            // OLUŞTUR butonu
            btnOlustur = new Button();
            btnOlustur.Text = "OLUŞTUR";
            btnOlustur.Location = new Point(leftX, 565);
            btnOlustur.Size = new Size(220, 35);
            btnOlustur.FlatStyle = FlatStyle.Flat;
            btnOlustur.FlatAppearance.BorderSize = 0;
            btnOlustur.BackColor = Color.FromArgb(230, 160, 60);
            btnOlustur.ForeColor = Color.White;
            btnOlustur.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnOlustur.Cursor = Cursors.Hand;
            btnOlustur.Click += BtnOlustur_Click;
            this.Controls.Add(btnOlustur);

            // TEMİZLE butonu
            btnTemizle = new Button();
            btnTemizle.Text = "TEMİZLE";
            btnTemizle.Location = new Point(leftX, 605);
            btnTemizle.Size = new Size(220, 35);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.BackColor = Color.FromArgb(70, 80, 90);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.Click += BtnTemizle_Click;
            this.Controls.Add(btnTemizle);

            // PERDE
            Panel panelPerde = new Panel();
            panelPerde.Location = new Point(rightX, 50);
            panelPerde.Size = new Size(420, 50);
            panelPerde.BackColor = Color.FromArgb(120, 20, 20);
            this.Controls.Add(panelPerde);

            // Perde efekti
            DrawPerdeEffect(panelPerde);

            Label lblPerde = new Label();
            lblPerde.Text = "PERDE";
            lblPerde.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblPerde.ForeColor = Color.White;
            lblPerde.BackColor = Color.Transparent;
            lblPerde.Location = new Point(180, 15);
            lblPerde.AutoSize = true;
            panelPerde.Controls.Add(lblPerde);

            // Koltuklar paneli
            panelKoltuklar = new Panel();
            panelKoltuklar.Location = new Point(rightX, 110);
            panelKoltuklar.Size = new Size(420, 450);
            panelKoltuklar.BackColor = Color.FromArgb(250, 250, 250);
            panelKoltuklar.AutoScroll = true;
            this.Controls.Add(panelKoltuklar);

            // Koltuk açıklamaları
            int legendY = 570;

            // Boş koltuk
            PictureBox picBos = new PictureBox();
            picBos.Location = new Point(rightX + 50, legendY);
            picBos.Size = new Size(40, 40);
            DrawKoltukIcon(picBos, Color.FromArgb(52, 152, 219));
            this.Controls.Add(picBos);

            Label lblBos = new Label();
            lblBos.Text = "BOŞ KOLTUK";
            lblBos.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblBos.ForeColor = Color.FromArgb(52, 152, 219);
            lblBos.Location = new Point(rightX + 35, legendY + 42);
            lblBos.AutoSize = true;
            this.Controls.Add(lblBos);

            // Dolu koltuk
            PictureBox picDolu = new PictureBox();
            picDolu.Location = new Point(rightX + 160, legendY);
            picDolu.Size = new Size(40, 40);
            DrawKoltukIcon(picDolu, Color.FromArgb(192, 57, 43));
            this.Controls.Add(picDolu);

            Label lblDolu = new Label();
            lblDolu.Text = "DOLU KOLTUK";
            lblDolu.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblDolu.ForeColor = Color.FromArgb(192, 57, 43);
            lblDolu.Location = new Point(rightX + 143, legendY + 42);
            lblDolu.AutoSize = true;
            this.Controls.Add(lblDolu);

            // Seçilen koltuk
            PictureBox picSecilen = new PictureBox();
            picSecilen.Location = new Point(rightX + 280, legendY);
            picSecilen.Size = new Size(40, 40);
            DrawKoltukIcon(picSecilen, Color.FromArgb(241, 196, 15));
            this.Controls.Add(picSecilen);

            Label lblSecilen = new Label();
            lblSecilen.Text = "SEÇİLEN KOLTUK";
            lblSecilen.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblSecilen.ForeColor = Color.FromArgb(241, 196, 15);
            lblSecilen.Location = new Point(rightX + 255, legendY + 42);
            lblSecilen.AutoSize = true;
            this.Controls.Add(lblSecilen);

            this.ResumeLayout(false);
        }

        private void CreateGroupBox(string text, int x, int y, int width, int height, out GroupBox grp)
        {
            grp = new GroupBox();
            grp.Text = text;
            grp.Font = new Font("Segoe UI", 9);
            grp.ForeColor = Color.FromArgb(100, 100, 100);
            grp.Location = new Point(x, y);
            grp.Size = new Size(width, height);
            this.Controls.Add(grp);
        }

        private void DrawPerdeEffect(Panel panel)
        {
            panel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                // Perde kıvrımları
                for (int i = 0; i < panel.Width; i += 15)
                {
                    using (Pen pen = new Pen(Color.FromArgb(80, 0, 0), 2))
                    {
                        g.DrawLine(pen, i, 0, i, panel.Height);
                    }
                    using (Pen pen = new Pen(Color.FromArgb(150, 30, 30), 1))
                    {
                        g.DrawLine(pen, i + 7, 0, i + 7, panel.Height);
                    }
                }
            };
        }

        private void DrawKoltukIcon(PictureBox pic, Color color)
        {
            Bitmap bmp = new Bitmap(40, 40);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(250, 250, 250));
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (SolidBrush brush = new SolidBrush(color))
                {
                    // Koltuk sırtlığı
                    g.FillRectangle(brush, 8, 5, 24, 18);
                    // Koltuk oturma yeri
                    g.FillRectangle(brush, 5, 23, 30, 12);
                }
            }
            pic.Image = bmp;
        }

        private void GenerateBiletNumarasi()
        {
            Random rnd = new Random();
            txtBiletNumarasi.Text = rnd.Next(1000000000, int.MaxValue).ToString();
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

        private void CmbSalonAdi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CreateKoltuklar(46); // Varsayılan 46 koltuk
        }

        private void CreateKoltuklar(int koltukSayisi)
        {
            panelKoltuklar.Controls.Clear();
            koltukButtons.Clear();
            secilenKoltuklar.Clear();
            txtSecilenKoltuklar.Text = "";

            int cols = 8;
            int btnSize = 40;
            int spacing = 8;

            for (int i = 0; i < koltukSayisi; i++)
            {
                int row = i / cols;
                int col = i % cols;

                Button btn = new Button();
                btn.Size = new Size(btnSize, btnSize);
                btn.Location = new Point(20 + col * (btnSize + spacing), 10 + row * (btnSize + spacing));
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Text = (i + 1).ToString();
                btn.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                btn.Tag = i + 1;
                btn.Cursor = Cursors.Hand;

                if (doluKoltuklar.Contains(i + 1))
                {
                    btn.BackColor = Color.FromArgb(192, 57, 43);
                    btn.ForeColor = Color.White;
                    btn.Enabled = false;
                }
                else
                {
                    btn.BackColor = Color.FromArgb(52, 152, 219);
                    btn.ForeColor = Color.White;
                    btn.Click += Koltuk_Click;
                }

                koltukButtons.Add(btn);
                panelKoltuklar.Controls.Add(btn);
            }
        }

        private void Koltuk_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is int koltukNo)
            {
                if (secilenKoltuklar.Contains(koltukNo))
                {
                    secilenKoltuklar.Remove(koltukNo);
                    btn.BackColor = Color.FromArgb(52, 152, 219);
                }
                else
                {
                    secilenKoltuklar.Add(koltukNo);
                    btn.BackColor = Color.FromArgb(241, 196, 15);
                }

                secilenKoltuklar.Sort();
                txtSecilenKoltuklar.Text = string.Join(", ", secilenKoltuklar);
            }
        }

        private void BtnOlustur_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Lütfen ad soyad giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (secilenKoltuklar.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir koltuk seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                foreach (int koltukNo in secilenKoltuklar)
                {
                    string query = @"INSERT INTO Biletler (BiletNo, KoltukNo, MusteriAd, Fiyat) 
                                    VALUES (@biletNo, @koltukNo, @musteriAd, @fiyat)";

                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@biletNo", txtBiletNumarasi.Text + "-" + koltukNo),
                        new SqlParameter("@koltukNo", koltukNo.ToString()),
                        new SqlParameter("@musteriAd", txtAdSoyad.Text.Trim()),
                        new SqlParameter("@fiyat", 50.00m)
                    };

                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                }

                MessageBox.Show($"Bilet Oluşturuldu!\n\nBilet No: {txtBiletNumarasi.Text}\nAd Soyad: {txtAdSoyad.Text}\nKoltuklar: {txtSecilenKoltuklar.Text}",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            GenerateBiletNumarasi();
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            cmbFilmAdi.SelectedIndex = -1;
            cmbTarih.SelectedIndex = -1;
            lstSaatSeans.ClearSelected();
            cmbSalonAdi.SelectedIndex = -1;
            cmbBiletTuru.SelectedIndex = -1;
            secilenKoltuklar.Clear();
            txtSecilenKoltuklar.Clear();
            panelKoltuklar.Controls.Clear();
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
