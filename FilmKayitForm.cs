using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class FilmKayitForm : Form
    {
        private TextBox txtFilmAdi;
        private CheckBox chkAksiyon, chkAsk, chkKorku, chkKomedi, chkDrama, chkGerilim;
        private CheckBox chkKorkuSiddet, chkOlumsuzIcerik, chkGenelIzleyici, chkCinsellik;
        private NumericUpDown numKorkuSiddet, numOlumsuzIcerik;
        private CheckBox chkTurkce, chkAltyazi, chkIngilizce;
        private ListBox lstYonetmenler;
        private ListBox lstOyuncular;
        private NumericUpDown numGun, numAy, numYil;
        private Label lblTarih, lblSaat;
        private RadioButton[] rbImdbPuani;
        private PictureBox picAfis;
        private TextBox txtFilmDetay;
        private Label lblKarakterSayisi;
        private Button btnKaydet;
        private string? afisYolu;

        public FilmKayitForm()
        {
            InitializeComponent();
            LoadDataFromDatabase();
        }

        private void LoadDataFromDatabase()
        {
            // Yönetmenleri yükle
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Ad, Soyad FROM Yonetmenler ORDER BY Ad, Soyad";
                    using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, conn))
                    {
                        while (reader.Read())
                        {
                            lstYonetmenler.Items.Add("➕ " + reader.GetString(0) + " " + reader.GetString(1));
                        }
                    }
                }
            }
            catch { }

            // Oyuncuları yükle
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Ad, Soyad FROM Oyuncular ORDER BY Ad, Soyad";
                    using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, conn))
                    {
                        while (reader.Read())
                        {
                            lstOyuncular.Items.Add("➕ " + reader.GetString(0) + " " + reader.GetString(1));
                        }
                    }
                }
            }
            catch { }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[FİLM KAYIT EKRANI]";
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
            lblTitle.Text = "[FİLM KAYIT EKRANI]";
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

            // FİLM ADI
            Label lblFilmAdi = new Label();
            lblFilmAdi.Text = "FİLM ADI";
            lblFilmAdi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblFilmAdi.Location = new Point(50, 55);
            lblFilmAdi.AutoSize = true;
            this.Controls.Add(lblFilmAdi);

            txtFilmAdi = new TextBox();
            txtFilmAdi.Location = new Point(50, 75);
            txtFilmAdi.Size = new Size(220, 25);
            txtFilmAdi.Font = new Font("Segoe UI", 10);
            txtFilmAdi.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtFilmAdi);

            // FİLM TÜRÜ(LERİ) GroupBox
            GroupBox grpFilmTuru = new GroupBox();
            grpFilmTuru.Text = "FİLM TÜRÜ(LERİ)";
            grpFilmTuru.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grpFilmTuru.Location = new Point(50, 105);
            grpFilmTuru.Size = new Size(240, 120);
            this.Controls.Add(grpFilmTuru);

            chkAksiyon = CreateCheckBox("🎬 AKSİYON", 10, 22, grpFilmTuru);
            chkAsk = CreateCheckBox("💑 AŞK", 130, 22, grpFilmTuru);
            chkKorku = CreateCheckBox("👻 KORKU", 10, 47, grpFilmTuru);
            chkKomedi = CreateCheckBox("😄 KOMEDİ", 130, 47, grpFilmTuru);
            chkDrama = CreateCheckBox("🎭 DRAMA", 10, 72, grpFilmTuru);
            chkGerilim = CreateCheckBox("😰 GERİLİM", 130, 72, grpFilmTuru);

            // FİLM ÖZELLİKLERİ GroupBox
            GroupBox grpFilmOzellikleri = new GroupBox();
            grpFilmOzellikleri.Text = "FİLM ÖZELLİKLERİ";
            grpFilmOzellikleri.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grpFilmOzellikleri.Location = new Point(50, 230);
            grpFilmOzellikleri.Size = new Size(220, 120);
            this.Controls.Add(grpFilmOzellikleri);

            // KORKU/ŞİDDET satırı
            Label lblKorkuSiddet = new Label();
            lblKorkuSiddet.Text = "KORKU/ŞİDDET";
            lblKorkuSiddet.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblKorkuSiddet.Location = new Point(18, 22);
            lblKorkuSiddet.AutoSize = true;
            grpFilmOzellikleri.Controls.Add(lblKorkuSiddet);

            Label lblKorkuDeger = new Label();
            lblKorkuDeger.Text = "+7";
            lblKorkuDeger.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblKorkuDeger.Location = new Point(150, 22);
            lblKorkuDeger.AutoSize = true;
            grpFilmOzellikleri.Controls.Add(lblKorkuDeger);

            // OLUMSUZ İÇERİK satırı
            Label lblOlumsuz = new Label();
            lblOlumsuz.Text = "OLUMSUZ İÇERİK";
            lblOlumsuz.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblOlumsuz.Location = new Point(18, 47);
            lblOlumsuz.AutoSize = true;
            grpFilmOzellikleri.Controls.Add(lblOlumsuz);

            Label lblOlumsuzDeger = new Label();
            lblOlumsuzDeger.Text = "+13";
            lblOlumsuzDeger.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblOlumsuzDeger.Location = new Point(150, 47);
            lblOlumsuzDeger.AutoSize = true;
            grpFilmOzellikleri.Controls.Add(lblOlumsuzDeger);

            // GENEL İZLEYİCİ satırı
            Label lblGenel = new Label();
            lblGenel.Text = "GENEL İZLEYİCİ";
            lblGenel.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblGenel.Location = new Point(18, 72);
            lblGenel.AutoSize = true;
            grpFilmOzellikleri.Controls.Add(lblGenel);

            // CİNSELLİK satırı
            Label lblCinsellik = new Label();
            lblCinsellik.Text = "CİNSELLİK";
            lblCinsellik.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblCinsellik.Location = new Point(18, 92);
            lblCinsellik.AutoSize = true;
            grpFilmOzellikleri.Controls.Add(lblCinsellik);

            // FİLM BİÇİMİ GroupBox
            GroupBox grpFilmBicimi = new GroupBox();
            grpFilmBicimi.Text = "FİLM BİÇİMİ";
            grpFilmBicimi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grpFilmBicimi.Location = new Point(50, 355);
            grpFilmBicimi.Size = new Size(220, 100);
            this.Controls.Add(grpFilmBicimi);

            chkTurkce = CreateCheckBox("TR TÜRKÇE", 10, 22, grpFilmBicimi);
            chkAltyazi = CreateCheckBox("CC ALTYAZI", 10, 47, grpFilmBicimi);
            chkIngilizce = CreateCheckBox("US İNGİLİZCE", 10, 72, grpFilmBicimi);

            // FİLM YÖNETMEN(LER) GroupBox
            GroupBox grpYonetmenler = new GroupBox();
            grpYonetmenler.Text = "FİLM YÖNETMEN(LER)";
            grpYonetmenler.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grpYonetmenler.Location = new Point(290, 55);
            grpYonetmenler.Size = new Size(220, 170);
            this.Controls.Add(grpYonetmenler);

            lstYonetmenler = new ListBox();
            lstYonetmenler.Location = new Point(10, 22);
            lstYonetmenler.Size = new Size(200, 140);
            lstYonetmenler.Font = new Font("Segoe UI", 9);
            lstYonetmenler.BorderStyle = BorderStyle.FixedSingle;
            lstYonetmenler.SelectionMode = SelectionMode.MultiSimple;
            grpYonetmenler.Controls.Add(lstYonetmenler);

            // FİLM OYUNCU(LAR) GroupBox
            GroupBox grpOyuncular = new GroupBox();
            grpOyuncular.Text = "FİLM OYUNCU(LAR)";
            grpOyuncular.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grpOyuncular.Location = new Point(290, 230);
            grpOyuncular.Size = new Size(220, 160);
            this.Controls.Add(grpOyuncular);

            lstOyuncular = new ListBox();
            lstOyuncular.Location = new Point(10, 22);
            lstOyuncular.Size = new Size(200, 130);
            lstOyuncular.Font = new Font("Segoe UI", 9);
            lstOyuncular.BorderStyle = BorderStyle.FixedSingle;
            lstOyuncular.SelectionMode = SelectionMode.MultiSimple;
            grpOyuncular.Controls.Add(lstOyuncular);

            // FİLM VİZYON TARİHİ
            Label lblVizyonTarihi = new Label();
            lblVizyonTarihi.Text = "FİLM VİZYON TARİHİ";
            lblVizyonTarihi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblVizyonTarihi.Location = new Point(530, 55);
            lblVizyonTarihi.AutoSize = true;
            this.Controls.Add(lblVizyonTarihi);

            Label lblGun = new Label();
            lblGun.Text = "GÜN";
            lblGun.Font = new Font("Segoe UI", 8);
            lblGun.Location = new Point(530, 77);
            lblGun.AutoSize = true;
            this.Controls.Add(lblGun);

            Label lblAy = new Label();
            lblAy.Text = "AY";
            lblAy.Font = new Font("Segoe UI", 8);
            lblAy.Location = new Point(600, 77);
            lblAy.AutoSize = true;
            this.Controls.Add(lblAy);

            Label lblYil = new Label();
            lblYil.Text = "YIL";
            lblYil.Font = new Font("Segoe UI", 8);
            lblYil.Location = new Point(660, 77);
            lblYil.AutoSize = true;
            this.Controls.Add(lblYil);

            numGun = new NumericUpDown();
            numGun.Location = new Point(530, 95);
            numGun.Size = new Size(55, 25);
            numGun.Minimum = 1;
            numGun.Maximum = 31;
            numGun.Value = 23;
            this.Controls.Add(numGun);

            numAy = new NumericUpDown();
            numAy.Location = new Point(600, 95);
            numAy.Size = new Size(50, 25);
            numAy.Minimum = 1;
            numAy.Maximum = 12;
            numAy.Value = 5;
            this.Controls.Add(numAy);

            numYil = new NumericUpDown();
            numYil.Location = new Point(660, 95);
            numYil.Size = new Size(70, 25);
            numYil.Minimum = 2000;
            numYil.Maximum = 2100;
            numYil.Value = 2023;
            this.Controls.Add(numYil);

            // TARİH SEÇ butonu
            Button btnTarihSec = new Button();
            btnTarihSec.Text = "TARİH SEÇ";
            btnTarihSec.Location = new Point(530, 125);
            btnTarihSec.Size = new Size(200, 35);
            btnTarihSec.FlatStyle = FlatStyle.Flat;
            btnTarihSec.FlatAppearance.BorderSize = 0;
            btnTarihSec.BackColor = Color.FromArgb(70, 80, 90);
            btnTarihSec.ForeColor = Color.White;
            btnTarihSec.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnTarihSec.Click += BtnTarihSec_Click;
            this.Controls.Add(btnTarihSec);

            // TARİH ve SAAT gösterimi
            Label lblTarihLabel = new Label();
            lblTarihLabel.Text = "TARİH";
            lblTarihLabel.Font = new Font("Segoe UI", 8);
            lblTarihLabel.ForeColor = Color.Gray;
            lblTarihLabel.Location = new Point(530, 165);
            lblTarihLabel.AutoSize = true;
            this.Controls.Add(lblTarihLabel);

            lblTarih = new Label();
            lblTarih.Text = "23.05.2023";
            lblTarih.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTarih.Location = new Point(600, 165);
            lblTarih.AutoSize = true;
            this.Controls.Add(lblTarih);

            Label lblSaatLabel = new Label();
            lblSaatLabel.Text = "SAAT";
            lblSaatLabel.Font = new Font("Segoe UI", 8);
            lblSaatLabel.ForeColor = Color.Gray;
            lblSaatLabel.Location = new Point(530, 185);
            lblSaatLabel.AutoSize = true;
            this.Controls.Add(lblSaatLabel);

            lblSaat = new Label();
            lblSaat.Text = "02:44";
            lblSaat.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSaat.Location = new Point(600, 185);
            lblSaat.AutoSize = true;
            this.Controls.Add(lblSaat);

            // FİLM IMDB PUANI
            GroupBox grpImdb = new GroupBox();
            grpImdb.Text = "FİLM IMDB PUANI";
            grpImdb.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grpImdb.Location = new Point(530, 210);
            grpImdb.Size = new Size(80, 230);
            this.Controls.Add(grpImdb);

            rbImdbPuani = new RadioButton[10];
            int yPos = 20;
            for (int i = 0; i < 10; i++)
            {
                rbImdbPuani[i] = new RadioButton();
                rbImdbPuani[i].Text = (i + 1).ToString();
                rbImdbPuani[i].Location = new Point(8, yPos);
                rbImdbPuani[i].Size = new Size(50, 20);
                rbImdbPuani[i].Font = new Font("Segoe UI", 8);
                grpImdb.Controls.Add(rbImdbPuani[i]);

                yPos += 20;
            }

            // FİLM AFİŞİ
            Label lblAfis = new Label();
            lblAfis.Text = "FİLM AFİŞİ";
            lblAfis.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblAfis.Location = new Point(650, 210);
            lblAfis.AutoSize = true;
            this.Controls.Add(lblAfis);

            picAfis = new PictureBox();
            picAfis.Location = new Point(650, 235);
            picAfis.Size = new Size(140, 120);
            picAfis.BorderStyle = BorderStyle.FixedSingle;
            picAfis.SizeMode = PictureBoxSizeMode.Zoom;
            picAfis.BackColor = Color.White;
            DrawNoImageIcon(picAfis);
            this.Controls.Add(picAfis);

            Button btnYukle = new Button();
            btnYukle.Text = "YÜKLE";
            btnYukle.Location = new Point(650, 360);
            btnYukle.Size = new Size(140, 35);
            btnYukle.FlatStyle = FlatStyle.Flat;
            btnYukle.FlatAppearance.BorderSize = 0;
            btnYukle.BackColor = Color.FromArgb(200, 140, 70);
            btnYukle.ForeColor = Color.White;
            btnYukle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnYukle.Click += BtnYukle_Click;
            this.Controls.Add(btnYukle);

            // FİLM DETAY
            Label lblFilmDetay = new Label();
            lblFilmDetay.Text = "FİLM DETAY";
            lblFilmDetay.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblFilmDetay.Location = new Point(50, 460);
            lblFilmDetay.AutoSize = true;
            this.Controls.Add(lblFilmDetay);

            Label lblMaxKarakter = new Label();
            lblMaxKarakter.Text = "(max 300 karakter)";
            lblMaxKarakter.Font = new Font("Segoe UI", 8);
            lblMaxKarakter.ForeColor = Color.FromArgb(192, 57, 43);
            lblMaxKarakter.Location = new Point(720, 460);
            lblMaxKarakter.AutoSize = true;
            this.Controls.Add(lblMaxKarakter);

            txtFilmDetay = new TextBox();
            txtFilmDetay.Location = new Point(50, 485);
            txtFilmDetay.Size = new Size(780, 120);
            txtFilmDetay.Multiline = true;
            txtFilmDetay.MaxLength = 300;
            txtFilmDetay.Font = new Font("Segoe UI", 9);
            txtFilmDetay.BorderStyle = BorderStyle.FixedSingle;
            txtFilmDetay.ScrollBars = ScrollBars.Vertical;
            txtFilmDetay.TextChanged += TxtFilmDetay_TextChanged;
            this.Controls.Add(txtFilmDetay);

            lblKarakterSayisi = new Label();
            lblKarakterSayisi.Text = "300";
            lblKarakterSayisi.Font = new Font("Segoe UI", 9);
            lblKarakterSayisi.ForeColor = Color.Gray;
            lblKarakterSayisi.Location = new Point(800, 610);
            lblKarakterSayisi.AutoSize = true;
            this.Controls.Add(lblKarakterSayisi);

            // KAYIT TAMAMLA butonu
            btnKaydet = new Button();
            btnKaydet.Text = "KAYIT TAMAMLA";
            btnKaydet.Location = new Point(50, 630);
            btnKaydet.Size = new Size(780, 55);
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.BackColor = Color.FromArgb(70, 80, 90);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            this.ResumeLayout(false);
        }

        private CheckBox CreateCheckBox(string text, int x, int y, Control parent)
        {
            CheckBox chk = new CheckBox();
            chk.Text = text;
            chk.Location = new Point(x, y);
            chk.AutoSize = true;
            chk.Font = new Font("Segoe UI", 8);
            parent.Controls.Add(chk);
            return chk;
        }

        private NumericUpDown CreateNumericUpDown(int x, int y, Control parent)
        {
            NumericUpDown num = new NumericUpDown();
            num.Location = new Point(x, y);
            num.Size = new Size(40, 20);
            num.Minimum = 0;
            num.Maximum = 99;
            num.Font = new Font("Segoe UI", 8);
            parent.Controls.Add(num);
            return num;
        }

        private void DrawNoImageIcon(PictureBox pic)
        {
            Bitmap bmp = new Bitmap(120, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (Pen pen = new Pen(Color.FromArgb(40, 50, 60), 3))
                {
                    g.DrawEllipse(pen, 25, 15, 70, 70);
                    g.DrawLine(pen, 35, 75, 85, 25);
                }

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 50, 60)))
                {
                    g.FillRectangle(brush, 40, 38, 40, 25);
                    g.FillEllipse(brush, 48, 43, 18, 18);
                }

                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.FillEllipse(brush, 52, 47, 10, 10);
                }
            }
            pic.Image = bmp;
        }

        private void BtnTarihSec_Click(object? sender, EventArgs e)
        {
            DateTime selectedDate = new DateTime((int)numYil.Value, (int)numAy.Value, (int)numGun.Value);
            lblTarih.Text = selectedDate.ToString("dd.MM.yyyy");
            lblSaat.Text = DateTime.Now.ToString("HH:mm");
        }

        private void BtnYukle_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Film Afişi Seç";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    afisYolu = ofd.FileName;
                    picAfis.Image = Image.FromFile(afisYolu);
                }
            }
        }

        private void TxtFilmDetay_TextChanged(object? sender, EventArgs e)
        {
            int kalan = 300 - txtFilmDetay.Text.Length;
            lblKarakterSayisi.Text = kalan.ToString();
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilmAdi.Text))
            {
                MessageBox.Show("Lütfen film adı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Film türünü oluştur
                List<string> turler = new List<string>();
                if (chkAksiyon.Checked) turler.Add("Aksiyon");
                if (chkAsk.Checked) turler.Add("Aşk");
                if (chkKorku.Checked) turler.Add("Korku");
                if (chkKomedi.Checked) turler.Add("Komedi");
                if (chkDrama.Checked) turler.Add("Drama");
                if (chkGerilim.Checked) turler.Add("Gerilim");
                string tur = string.Join(", ", turler);

                // IMDB puanını al
                int imdbPuani = 0;
                for (int i = 0; i < 10; i++)
                {
                    if (rbImdbPuani[i].Checked)
                    {
                        imdbPuani = i + 1;
                        break;
                    }
                }

                // Vizyon tarihi
                DateTime vizyonTarihi = new DateTime((int)numYil.Value, (int)numAy.Value, (int)numGun.Value);

                string query = @"INSERT INTO Filmler (FilmAdi, Tur, Aciklama, AfisYolu, Sure) 
                                VALUES (@filmAdi, @tur, @aciklama, @afisYolu, @sure)";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@filmAdi", txtFilmAdi.Text.Trim()),
                    new SqlParameter("@tur", string.IsNullOrEmpty(tur) ? DBNull.Value : tur),
                    new SqlParameter("@aciklama", string.IsNullOrEmpty(txtFilmDetay.Text) ? DBNull.Value : txtFilmDetay.Text),
                    new SqlParameter("@afisYolu", string.IsNullOrEmpty(afisYolu) ? DBNull.Value : afisYolu),
                    new SqlParameter("@sure", imdbPuani * 10) // Örnek süre
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    MessageBox.Show($"Film Kaydedildi!\n\nFilm Adı: {txtFilmAdi.Text}",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
