using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class FilmListeForm : Form
    {
        private TextBox txtArama;
        private Panel panelFilmler;
        private Button btnKapat;

        private List<Film> filmler = new List<Film>();

        public FilmListeForm()
        {
            InitializeComponent();
            LoadDataFromDatabase();
            DisplayFilmler();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[FİLM LİSTE EKRANI]";
            this.Size = new Size(750, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Başlık paneli
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 40;
            panelHeader.BackColor = Color.FromArgb(70, 80, 90);
            this.Controls.Add(panelHeader);

            Label lblTitle = new Label();
            lblTitle.Text = "[FİLM LİSTE EKRANI]";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.Location = new Point(15, 9);
            lblTitle.AutoSize = true;
            panelHeader.Controls.Add(lblTitle);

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

            panelHeader.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };
            lblTitle.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };

            // Arama paneli
            Panel panelArama = new Panel();
            panelArama.Location = new Point(0, 40);
            panelArama.Size = new Size(750, 45);
            panelArama.BackColor = Color.FromArgb(200, 200, 200);
            this.Controls.Add(panelArama);

            Label lblArama = new Label();
            lblArama.Text = "FİLM İSMİ :";
            lblArama.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblArama.ForeColor = Color.FromArgb(70, 80, 90);
            lblArama.Location = new Point(400, 12);
            lblArama.AutoSize = true;
            panelArama.Controls.Add(lblArama);

            txtArama = new TextBox();
            txtArama.Location = new Point(500, 10);
            txtArama.Size = new Size(200, 25);
            txtArama.Font = new Font("Segoe UI", 10);
            txtArama.BorderStyle = BorderStyle.FixedSingle;
            txtArama.TextChanged += TxtArama_TextChanged;
            panelArama.Controls.Add(txtArama);

            // Film listesi paneli
            panelFilmler = new Panel();
            panelFilmler.Location = new Point(0, 85);
            panelFilmler.Size = new Size(750, 515);
            panelFilmler.AutoScroll = true;
            panelFilmler.BackColor = Color.FromArgb(245, 245, 245);
            this.Controls.Add(panelFilmler);

            this.ResumeLayout(false);
        }

        private void LoadDataFromDatabase()
        {
            filmler.Clear();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Id, FilmAdi, Tur, Aciklama, AfisYolu, Sure FROM Filmler ORDER BY Id DESC";
                    using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, conn))
                    {
                        while (reader.Read())
                        {
                            string? afisYolu = reader.IsDBNull(4) ? null : reader.GetString(4);
                            filmler.Add(new Film
                            {
                                Id = reader.GetInt32(0),
                                Ad = reader.GetString(1),
                                HasAfis = !string.IsNullOrEmpty(afisYolu),
                                AfisYolu = afisYolu,
                                Detay = reader.IsDBNull(3) ? null : reader.GetString(3)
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

        private void DisplayFilmler(string? filter = null)
        {
            panelFilmler.Controls.Clear();

            var filteredList = filmler;
            if (!string.IsNullOrWhiteSpace(filter))
            {
                filteredList = filmler.Where(f =>
                    f.Ad.ToUpper().Contains(filter.ToUpper())).ToList();
            }

            int col = 0;
            int row = 0;
            int cardWidth = 220;
            int cardHeight = 280;
            int spacing = 20;

            foreach (var film in filteredList)
            {
                Panel card = CreateFilmCard(film);
                card.Location = new Point(spacing + col * (cardWidth + spacing), spacing + row * (cardHeight + spacing));
                panelFilmler.Controls.Add(card);

                col++;
                if (col >= 3)
                {
                    col = 0;
                    row++;
                }
            }
        }

        private Panel CreateFilmCard(Film film)
        {
            Panel card = new Panel();
            card.Size = new Size(220, 275);
            card.BackColor = Color.FromArgb(250, 250, 250);

            // Film adı
            Label lblFilmAdi = new Label();
            lblFilmAdi.Text = film.Ad;
            lblFilmAdi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblFilmAdi.ForeColor = Color.FromArgb(50, 50, 50);
            lblFilmAdi.Location = new Point(5, 5);
            lblFilmAdi.Size = new Size(210, 20);
            lblFilmAdi.AutoEllipsis = true;
            card.Controls.Add(lblFilmAdi);

            // Film afişi
            PictureBox picAfis = new PictureBox();
            picAfis.Location = new Point(5, 28);
            picAfis.Size = new Size(210, 200);
            picAfis.BorderStyle = BorderStyle.FixedSingle;
            picAfis.SizeMode = PictureBoxSizeMode.Zoom;
            picAfis.BackColor = Color.White;

            // Afiş yolu varsa ve dosya mevcutsa yükle
            if (!string.IsNullOrEmpty(film.AfisYolu) && System.IO.File.Exists(film.AfisYolu))
            {
                try
                {
                    picAfis.Image = Image.FromFile(film.AfisYolu);
                }
                catch
                {
                    DrawGraduationCapIcon(picAfis, film.AfisRenk);
                }
            }
            else
            {
                DrawGraduationCapIcon(picAfis, film.AfisRenk);
            }
            card.Controls.Add(picAfis);

            // DETAY butonu
            Button btnDetay = new Button();
            btnDetay.Text = "DETAY";
            btnDetay.Location = new Point(5, 233);
            btnDetay.Size = new Size(210, 38);
            btnDetay.FlatStyle = FlatStyle.Flat;
            btnDetay.FlatAppearance.BorderSize = 0;
            btnDetay.BackColor = Color.FromArgb(230, 160, 60);
            btnDetay.ForeColor = Color.White;
            btnDetay.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDetay.Cursor = Cursors.Hand;
            btnDetay.Tag = film;
            btnDetay.Click += BtnDetay_Click;
            card.Controls.Add(btnDetay);

            return card;
        }

        private void DrawGraduationCapIcon(PictureBox pic, Color color)
        {
            Bitmap bmp = new Bitmap(175, 200);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Mezuniyet şapkası ikonu
                using (SolidBrush brush = new SolidBrush(color))
                {
                    // Şapka üst kısmı (dörtgen)
                    Point[] diamond = {
                        new Point(87, 40),
                        new Point(150, 70),
                        new Point(87, 100),
                        new Point(25, 70)
                    };
                    g.FillPolygon(brush, diamond);

                    // Şapka alt kısmı
                    Point[] bottom = {
                        new Point(50, 80),
                        new Point(125, 80),
                        new Point(125, 110),
                        new Point(87, 130),
                        new Point(50, 110)
                    };
                    g.FillPolygon(brush, bottom);

                    // Püskül ipi
                    g.FillRectangle(brush, 125, 70, 3, 60);

                    // Püskül
                    g.FillRectangle(brush, 120, 130, 13, 25);
                }
            }
            pic.Image = bmp;
        }

        private void DrawSampleMoviePoster(PictureBox pic)
        {
            Bitmap bmp = new Bitmap(175, 200);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Gradient arka plan
                using (System.Drawing.Drawing2D.LinearGradientBrush brush =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Rectangle(0, 0, 175, 200),
                        Color.FromArgb(60, 40, 80),
                        Color.FromArgb(180, 100, 60),
                        45F))
                {
                    g.FillRectangle(brush, 0, 0, 175, 200);
                }

                // Film adı
                using (Font font = new Font("Impact", 20, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.DrawString("JOHN", font, brush, 40, 100);
                }

                using (Font font = new Font("Impact", 28, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.Orange))
                {
                    g.DrawString("4", font, brush, 75, 120);
                }

                using (Font font = new Font("Impact", 16, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.DrawString("WICK", font, brush, 95, 130);
                }

                // Üst yazı
                using (Font font = new Font("Segoe UI", 6))
                using (SolidBrush brush = new SolidBrush(Color.LightGray))
                {
                    g.DrawString("KEANU REEVES", font, brush, 55, 85);
                }

                // Siluet efekti
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
                {
                    g.FillEllipse(brush, 50, 20, 75, 75);
                }
            }
            pic.Image = bmp;
        }

        private void TxtArama_TextChanged(object? sender, EventArgs e)
        {
            DisplayFilmler(txtArama.Text);
        }

        private void BtnDetay_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Film film)
            {
                FilmDetayForm detayForm = new FilmDetayForm(film);
                detayForm.ShowDialog();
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

    public class Film
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public bool HasAfis { get; set; }
        public Color AfisRenk { get; set; } = Color.FromArgb(52, 152, 219);
        public string? AfisYolu { get; set; }
        public string? Detay { get; set; }
        public int ImdbPuani { get; set; }
    }
}
