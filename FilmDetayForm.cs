namespace SinemaOtomasyon
{
    public class FilmDetayForm : Form
    {
        private Film film;

        public FilmDetayForm(Film film)
        {
            this.film = film;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[FİLM DETAY EKRANI]";
            this.Size = new Size(750, 500);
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
            lblTitle.Text = "[FİLM DETAY EKRANI]";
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

            // Ana içerik paneli
            Panel panelContent = new Panel();
            panelContent.Location = new Point(20, 50);
            panelContent.Size = new Size(710, 390);
            panelContent.BackColor = Color.White;
            panelContent.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelContent);

            // FİLM AFİŞİ
            Label lblAfisBaslik = new Label();
            lblAfisBaslik.Text = "FİLM AFİŞİ";
            lblAfisBaslik.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblAfisBaslik.ForeColor = Color.FromArgb(100, 100, 100);
            lblAfisBaslik.Location = new Point(10, 10);
            lblAfisBaslik.AutoSize = true;
            panelContent.Controls.Add(lblAfisBaslik);

            PictureBox picAfis = new PictureBox();
            picAfis.Location = new Point(10, 30);
            picAfis.Size = new Size(140, 160);
            picAfis.BackColor = Color.White;
            picAfis.SizeMode = PictureBoxSizeMode.Zoom;
            DrawGraduationCapIcon(picAfis, Color.FromArgb(52, 152, 219));
            panelContent.Controls.Add(picAfis);

            // Satır 1: FİLM ADI, FİLM TÜRÜ, FİLM BİÇİMİ
            int col1X = 160;
            int col2X = 320;
            int col3X = 480;

            // FİLM ADI
            CreateInfoCell(panelContent, "FİLM ADI", film.Ad, col1X, 10, Color.FromArgb(200, 130, 50));

            // FİLM TÜRÜ
            Label lblTuruBaslik = new Label();
            lblTuruBaslik.Text = "FİLM TÜRÜ 🎬👻😄🎭";
            lblTuruBaslik.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblTuruBaslik.ForeColor = Color.FromArgb(100, 100, 100);
            lblTuruBaslik.Location = new Point(col2X, 10);
            lblTuruBaslik.AutoSize = true;
            panelContent.Controls.Add(lblTuruBaslik);

            Label lblTuruDeger = new Label();
            lblTuruDeger.Text = "AKSİYON";
            lblTuruDeger.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTuruDeger.ForeColor = Color.FromArgb(200, 130, 50);
            lblTuruDeger.Location = new Point(col2X, 30);
            lblTuruDeger.AutoSize = true;
            panelContent.Controls.Add(lblTuruDeger);

            // FİLM BİÇİMİ
            Label lblBicimiBaslik = new Label();
            lblBicimiBaslik.Text = "FİLM BİÇİMİ";
            lblBicimiBaslik.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblBicimiBaslik.ForeColor = Color.FromArgb(100, 100, 100);
            lblBicimiBaslik.Location = new Point(col3X, 10);
            lblBicimiBaslik.AutoSize = true;
            panelContent.Controls.Add(lblBicimiBaslik);

            // Bayrak ikonları
            Label lblBayraklar = new Label();
            lblBayraklar.Text = "🇹🇷 🇺🇸 CC";
            lblBayraklar.Font = new Font("Segoe UI", 12);
            lblBayraklar.Location = new Point(col3X, 28);
            lblBayraklar.AutoSize = true;
            panelContent.Controls.Add(lblBayraklar);

            // Dikey çizgi 1
            Panel line1 = new Panel();
            line1.Location = new Point(col1X - 5, 10);
            line1.Size = new Size(1, 55);
            line1.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line1);

            // Dikey çizgi 2
            Panel line2 = new Panel();
            line2.Location = new Point(col2X - 5, 10);
            line2.Size = new Size(1, 55);
            line2.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line2);

            // Dikey çizgi 3
            Panel line3 = new Panel();
            line3.Location = new Point(col3X - 5, 10);
            line3.Size = new Size(1, 55);
            line3.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line3);

            // Yatay çizgi 1
            Panel hLine1 = new Panel();
            hLine1.Location = new Point(col1X - 5, 65);
            hLine1.Size = new Size(560, 1);
            hLine1.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(hLine1);

            // Satır 2: FİLM YÖNETMENİ, FİLM OYUNCULARI, FİLM ÖZELLİKLERİ
            int row2Y = 75;

            CreateInfoCell(panelContent, "FİLM YÖNETMENİ", "YÖNETMEN", col1X, row2Y, Color.FromArgb(200, 130, 50));
            CreateInfoCell(panelContent, "FİLM OYUNCULARI", "OYUNCU", col2X, row2Y, Color.FromArgb(200, 130, 50));

            // FİLM ÖZELLİKLERİ
            Label lblOzellikBaslik = new Label();
            lblOzellikBaslik.Text = "FİLM ÖZELLİKLERİ    🔒";
            lblOzellikBaslik.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblOzellikBaslik.ForeColor = Color.FromArgb(100, 100, 100);
            lblOzellikBaslik.Location = new Point(col3X, row2Y);
            lblOzellikBaslik.AutoSize = true;
            panelContent.Controls.Add(lblOzellikBaslik);

            Label lblOzellikDeger = new Label();
            lblOzellikDeger.Text = "+13 .KORKU/ŞİDDET";
            lblOzellikDeger.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblOzellikDeger.ForeColor = Color.FromArgb(200, 130, 50);
            lblOzellikDeger.Location = new Point(col3X, row2Y + 20);
            lblOzellikDeger.AutoSize = true;
            panelContent.Controls.Add(lblOzellikDeger);

            // Dikey çizgiler satır 2
            Panel line4 = new Panel();
            line4.Location = new Point(col1X - 5, row2Y);
            line4.Size = new Size(1, 55);
            line4.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line4);

            Panel line5 = new Panel();
            line5.Location = new Point(col2X - 5, row2Y);
            line5.Size = new Size(1, 55);
            line5.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line5);

            Panel line6 = new Panel();
            line6.Location = new Point(col3X - 5, row2Y);
            line6.Size = new Size(1, 55);
            line6.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line6);

            // Yatay çizgi 2
            Panel hLine2 = new Panel();
            hLine2.Location = new Point(col1X - 5, row2Y + 55);
            hLine2.Size = new Size(560, 1);
            hLine2.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(hLine2);

            // Satır 3: FİLM PUANI, FİLM VİZYON TARİHİ, FİLM DURUM
            int row3Y = 140;

            // FİLM PUANI
            Label lblPuanBaslik = new Label();
            lblPuanBaslik.Text = "FİLM PUANI        ⭐";
            lblPuanBaslik.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblPuanBaslik.ForeColor = Color.FromArgb(100, 100, 100);
            lblPuanBaslik.Location = new Point(col1X, row3Y);
            lblPuanBaslik.AutoSize = true;
            panelContent.Controls.Add(lblPuanBaslik);

            Label lblPuanDeger = new Label();
            lblPuanDeger.Text = "6";
            lblPuanDeger.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblPuanDeger.ForeColor = Color.FromArgb(200, 130, 50);
            lblPuanDeger.Location = new Point(col1X + 60, row3Y + 18);
            lblPuanDeger.AutoSize = true;
            panelContent.Controls.Add(lblPuanDeger);

            CreateInfoCell(panelContent, "FİLM VİZYON TARİHİ", "20-5-2023", col2X, row3Y, Color.FromArgb(200, 130, 50));

            // FİLM DURUM
            Label lblDurumBaslik = new Label();
            lblDurumBaslik.Text = "FİLM DURUM";
            lblDurumBaslik.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblDurumBaslik.ForeColor = Color.FromArgb(100, 100, 100);
            lblDurumBaslik.Location = new Point(col3X, row3Y);
            lblDurumBaslik.AutoSize = true;
            panelContent.Controls.Add(lblDurumBaslik);

            Label lblDurumDeger = new Label();
            lblDurumDeger.Text = "FİLM VİZYONA GİRMEDİ!";
            lblDurumDeger.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblDurumDeger.ForeColor = Color.FromArgb(192, 57, 43);
            lblDurumDeger.Location = new Point(col3X, row3Y + 20);
            lblDurumDeger.AutoSize = true;
            panelContent.Controls.Add(lblDurumDeger);

            // Dikey çizgiler satır 3
            Panel line7 = new Panel();
            line7.Location = new Point(col1X - 5, row3Y);
            line7.Size = new Size(1, 55);
            line7.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line7);

            Panel line8 = new Panel();
            line8.Location = new Point(col2X - 5, row3Y);
            line8.Size = new Size(1, 55);
            line8.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line8);

            Panel line9 = new Panel();
            line9.Location = new Point(col3X - 5, row3Y);
            line9.Size = new Size(1, 55);
            line9.BackColor = Color.FromArgb(200, 200, 200);
            panelContent.Controls.Add(line9);

            // FİLM DETAYI GroupBox
            GroupBox grpDetay = new GroupBox();
            grpDetay.Text = "FİLM DETAYI";
            grpDetay.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grpDetay.ForeColor = Color.FromArgb(100, 100, 100);
            grpDetay.Location = new Point(10, 200);
            grpDetay.Size = new Size(685, 120);
            panelContent.Controls.Add(grpDetay);

            Label lblDetayIcerik = new Label();
            lblDetayIcerik.Text = film.Detay ?? "ASDASD";
            lblDetayIcerik.Font = new Font("Segoe UI", 10);
            lblDetayIcerik.ForeColor = Color.FromArgb(200, 130, 50);
            lblDetayIcerik.Location = new Point(20, 40);
            lblDetayIcerik.AutoSize = true;
            grpDetay.Controls.Add(lblDetayIcerik);

            this.ResumeLayout(false);
        }

        private void CreateInfoCell(Control parent, string baslik, string deger, int x, int y, Color degerRenk)
        {
            Label lblBaslik = new Label();
            lblBaslik.Text = baslik;
            lblBaslik.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(100, 100, 100);
            lblBaslik.Location = new Point(x, y);
            lblBaslik.AutoSize = true;
            parent.Controls.Add(lblBaslik);

            Label lblDeger = new Label();
            lblDeger.Text = deger;
            lblDeger.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDeger.ForeColor = degerRenk;
            lblDeger.Location = new Point(x, y + 20);
            lblDeger.AutoSize = true;
            parent.Controls.Add(lblDeger);
        }

        private void DrawGraduationCapIcon(PictureBox pic, Color color)
        {
            Bitmap bmp = new Bitmap(140, 160);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (SolidBrush brush = new SolidBrush(color))
                {
                    Point[] diamond = {
                        new Point(70, 30),
                        new Point(125, 55),
                        new Point(70, 80),
                        new Point(15, 55)
                    };
                    g.FillPolygon(brush, diamond);

                    Point[] bottom = {
                        new Point(35, 65),
                        new Point(105, 65),
                        new Point(105, 95),
                        new Point(70, 115),
                        new Point(35, 95)
                    };
                    g.FillPolygon(brush, bottom);

                    g.FillRectangle(brush, 105, 55, 3, 55);
                    g.FillRectangle(brush, 100, 110, 13, 22);
                }
            }
            pic.Image = bmp;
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
