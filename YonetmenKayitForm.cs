using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class YonetmenKayitForm : Form
    {
        private TextBox txtAd;
        private TextBox txtSoyad;
        private NumericUpDown numGun;
        private NumericUpDown numAy;
        private NumericUpDown numYil;
        private RadioButton rbErkek;
        private RadioButton rbKadin;
        private PictureBox picResim;
        private TextBox txtBiyografi;
        private Label lblKarakterSayisi;
        private Button btnYukle;
        private Button btnKaydet;
        private Button btnKapat;
        private string? resimYolu;

        public YonetmenKayitForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[YÖNETMEN KAYIT EKRANI]";
            this.Size = new Size(680, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(230, 230, 230);

            // Başlık paneli
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 35;
            panelHeader.BackColor = Color.FromArgb(70, 80, 90);
            this.Controls.Add(panelHeader);

            // Başlık etiketi
            Label lblTitle = new Label();
            lblTitle.Text = "[YÖNETMEN KAYIT EKRANI]";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.Location = new Point(10, 7);
            lblTitle.AutoSize = true;
            panelHeader.Controls.Add(lblTitle);

            // Kapatma butonu
            btnKapat = new Button();
            btnKapat.Text = "X";
            btnKapat.ForeColor = Color.White;
            btnKapat.BackColor = Color.FromArgb(192, 57, 43);
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Size = new Size(35, 35);
            btnKapat.Location = new Point(this.Width - 35, 0);
            btnKapat.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnKapat.Click += (s, e) => this.Close();
            panelHeader.Controls.Add(btnKapat);

            // Sürükleme
            panelHeader.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };
            lblTitle.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };

            // Ana içerik paneli
            Panel panelContent = new Panel();
            panelContent.Location = new Point(50, 60);
            panelContent.Size = new Size(580, 360);
            panelContent.BackColor = Color.FromArgb(245, 245, 245);
            panelContent.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelContent);

            // Sol taraf - AD
            Label lblAd = new Label();
            lblAd.Text = "AD";
            lblAd.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblAd.Location = new Point(20, 15);
            lblAd.AutoSize = true;
            panelContent.Controls.Add(lblAd);

            txtAd = new TextBox();
            txtAd.Location = new Point(20, 35);
            txtAd.Size = new Size(230, 25);
            txtAd.Font = new Font("Segoe UI", 10);
            txtAd.BorderStyle = BorderStyle.FixedSingle;
            panelContent.Controls.Add(txtAd);

            // SOYAD
            Label lblSoyad = new Label();
            lblSoyad.Text = "SOYAD";
            lblSoyad.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSoyad.Location = new Point(20, 65);
            lblSoyad.AutoSize = true;
            panelContent.Controls.Add(lblSoyad);

            txtSoyad = new TextBox();
            txtSoyad.Location = new Point(20, 85);
            txtSoyad.Size = new Size(230, 25);
            txtSoyad.Font = new Font("Segoe UI", 10);
            txtSoyad.BorderStyle = BorderStyle.FixedSingle;
            panelContent.Controls.Add(txtSoyad);

            // DOĞUM TARİHİ
            Label lblDogumTarihi = new Label();
            lblDogumTarihi.Text = "DOĞUM TARİHİ";
            lblDogumTarihi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblDogumTarihi.Location = new Point(20, 115);
            lblDogumTarihi.AutoSize = true;
            panelContent.Controls.Add(lblDogumTarihi);

            // Gün
            numGun = new NumericUpDown();
            numGun.Location = new Point(20, 135);
            numGun.Size = new Size(50, 25);
            numGun.Minimum = 1;
            numGun.Maximum = 31;
            numGun.Value = 1;
            numGun.Font = new Font("Segoe UI", 9);
            panelContent.Controls.Add(numGun);

            // Ay
            numAy = new NumericUpDown();
            numAy.Location = new Point(80, 135);
            numAy.Size = new Size(50, 25);
            numAy.Minimum = 1;
            numAy.Maximum = 12;
            numAy.Value = 1;
            numAy.Font = new Font("Segoe UI", 9);
            panelContent.Controls.Add(numAy);

            // Yıl
            numYil = new NumericUpDown();
            numYil.Location = new Point(140, 135);
            numYil.Size = new Size(70, 25);
            numYil.Minimum = 1900;
            numYil.Maximum = DateTime.Now.Year;
            numYil.Value = 2023;
            numYil.Font = new Font("Segoe UI", 9);
            panelContent.Controls.Add(numYil);

            // CİNSİYET
            Label lblCinsiyet = new Label();
            lblCinsiyet.Text = "CİNSİYET";
            lblCinsiyet.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblCinsiyet.Location = new Point(20, 170);
            lblCinsiyet.AutoSize = true;
            panelContent.Controls.Add(lblCinsiyet);

            // Erkek RadioButton
            rbErkek = new RadioButton();
            rbErkek.Text = "ERKEK ♂";
            rbErkek.Font = new Font("Segoe UI", 9);
            rbErkek.Location = new Point(20, 190);
            rbErkek.AutoSize = true;
            rbErkek.Checked = true;
            rbErkek.ForeColor = Color.FromArgb(50, 50, 50);
            panelContent.Controls.Add(rbErkek);

            // Kadın RadioButton
            rbKadin = new RadioButton();
            rbKadin.Text = "KADIN ♀";
            rbKadin.Font = new Font("Segoe UI", 9);
            rbKadin.Location = new Point(120, 190);
            rbKadin.AutoSize = true;
            rbKadin.ForeColor = Color.FromArgb(50, 50, 50);
            panelContent.Controls.Add(rbKadin);

            // Sağ taraf - RESİM
            Label lblResim = new Label();
            lblResim.Text = "RESİM";
            lblResim.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblResim.Location = new Point(320, 15);
            lblResim.AutoSize = true;
            panelContent.Controls.Add(lblResim);

            // Resim kutusu
            picResim = new PictureBox();
            picResim.Location = new Point(320, 35);
            picResim.Size = new Size(180, 140);
            picResim.BorderStyle = BorderStyle.FixedSingle;
            picResim.SizeMode = PictureBoxSizeMode.Zoom;
            picResim.BackColor = Color.White;
            panelContent.Controls.Add(picResim);

            // Varsayılan "resim yok" ikonu çiz
            DrawNoImageIcon();

            // YÜKLE butonu
            btnYukle = new Button();
            btnYukle.Text = "YÜKLE";
            btnYukle.Location = new Point(320, 180);
            btnYukle.Size = new Size(180, 35);
            btnYukle.FlatStyle = FlatStyle.Flat;
            btnYukle.FlatAppearance.BorderSize = 0;
            btnYukle.BackColor = Color.FromArgb(180, 130, 70);
            btnYukle.ForeColor = Color.White;
            btnYukle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnYukle.Cursor = Cursors.Hand;
            btnYukle.Click += BtnYukle_Click;
            panelContent.Controls.Add(btnYukle);

            // BİYOGRAFİ
            Label lblBiyografi = new Label();
            lblBiyografi.Text = "BİYOGRAFİ";
            lblBiyografi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblBiyografi.Location = new Point(20, 230);
            lblBiyografi.AutoSize = true;
            panelContent.Controls.Add(lblBiyografi);

            // Max karakter uyarısı
            Label lblMaxKarakter = new Label();
            lblMaxKarakter.Text = "(max 300 karakter)";
            lblMaxKarakter.Font = new Font("Segoe UI", 8);
            lblMaxKarakter.ForeColor = Color.FromArgb(192, 57, 43);
            lblMaxKarakter.Location = new Point(450, 230);
            lblMaxKarakter.AutoSize = true;
            panelContent.Controls.Add(lblMaxKarakter);

            // Biyografi TextBox
            txtBiyografi = new TextBox();
            txtBiyografi.Location = new Point(20, 250);
            txtBiyografi.Size = new Size(540, 80);
            txtBiyografi.Multiline = true;
            txtBiyografi.MaxLength = 300;
            txtBiyografi.Font = new Font("Segoe UI", 9);
            txtBiyografi.BorderStyle = BorderStyle.FixedSingle;
            txtBiyografi.ScrollBars = ScrollBars.Vertical;
            txtBiyografi.TextChanged += TxtBiyografi_TextChanged;
            panelContent.Controls.Add(txtBiyografi);

            // Karakter sayısı
            lblKarakterSayisi = new Label();
            lblKarakterSayisi.Text = "300";
            lblKarakterSayisi.Font = new Font("Segoe UI", 9);
            lblKarakterSayisi.ForeColor = Color.FromArgb(100, 100, 100);
            lblKarakterSayisi.Location = new Point(530, 335);
            lblKarakterSayisi.AutoSize = true;
            panelContent.Controls.Add(lblKarakterSayisi);

            // KAYIT TAMAMLA butonu
            btnKaydet = new Button();
            btnKaydet.Text = "KAYIT TAMAMLA";
            btnKaydet.Location = new Point(50, 440);
            btnKaydet.Size = new Size(580, 50);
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

        private void DrawNoImageIcon()
        {
            Bitmap bmp = new Bitmap(150, 130);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Daire çiz
                using (Pen pen = new Pen(Color.FromArgb(40, 50, 60), 4))
                {
                    g.DrawEllipse(pen, 25, 15, 100, 100);
                }

                // Çapraz çizgi
                using (Pen pen = new Pen(Color.FromArgb(40, 50, 60), 4))
                {
                    g.DrawLine(pen, 35, 100, 115, 30);
                }

                // Kamera ikonu (basit)
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 50, 60)))
                {
                    // Kamera gövdesi
                    g.FillRectangle(brush, 50, 45, 50, 35);
                    // Lens
                    g.FillEllipse(brush, 60, 50, 25, 25);
                }

                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.FillEllipse(brush, 65, 55, 15, 15);
                }
            }
            picResim.Image = bmp;
        }

        private void BtnYukle_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Resim Seç";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    resimYolu = ofd.FileName;
                    picResim.Image = Image.FromFile(resimYolu);
                }
            }
        }

        private void TxtBiyografi_TextChanged(object? sender, EventArgs e)
        {
            int kalan = 300 - txtBiyografi.Text.Length;
            lblKarakterSayisi.Text = kalan.ToString();
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Lütfen ad giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen soyad giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cinsiyet = rbErkek.Checked ? "Erkek" : "Kadın";
            DateTime dogumTarihi = new DateTime((int)numYil.Value, (int)numAy.Value, (int)numGun.Value);

            try
            {
                string query = @"INSERT INTO Yonetmenler (Ad, Soyad, DogumTarihi, Cinsiyet, Biyografi, ResimYolu) 
                                VALUES (@ad, @soyad, @dogumTarihi, @cinsiyet, @biyografi, @resimYolu)";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@ad", txtAd.Text.Trim()),
                    new SqlParameter("@soyad", txtSoyad.Text.Trim()),
                    new SqlParameter("@dogumTarihi", dogumTarihi),
                    new SqlParameter("@cinsiyet", cinsiyet),
                    new SqlParameter("@biyografi", string.IsNullOrEmpty(txtBiyografi.Text) ? DBNull.Value : txtBiyografi.Text),
                    new SqlParameter("@resimYolu", string.IsNullOrEmpty(resimYolu) ? DBNull.Value : resimYolu)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    MessageBox.Show($"Yönetmen Kaydedildi!\n\nAd: {txtAd.Text}\nSoyad: {txtSoyad.Text}\nDoğum Tarihi: {dogumTarihi:dd.MM.yyyy}\nCinsiyet: {cinsiyet}",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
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
}
