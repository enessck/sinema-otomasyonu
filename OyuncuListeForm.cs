using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class OyuncuListeForm : Form
    {
        private TextBox txtArama;
        private Panel panelListe;
        private Button btnKapat;

        private List<Oyuncu> oyuncular = new List<Oyuncu>();

        public OyuncuListeForm()
        {
            InitializeComponent();
            LoadDataFromDatabase();
            DisplayOyuncular();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[OYUNCU LİSTE EKRANI]";
            this.Size = new Size(650, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(230, 230, 230);

            // Başlık paneli
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 40;
            panelHeader.BackColor = Color.FromArgb(70, 80, 90);
            this.Controls.Add(panelHeader);

            // Başlık etiketi
            Label lblTitle = new Label();
            lblTitle.Text = "[OYUNCU LİSTE EKRANI]";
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

            // Arama paneli
            Panel panelArama = new Panel();
            panelArama.Location = new Point(0, 40);
            panelArama.Size = new Size(650, 40);
            panelArama.BackColor = Color.FromArgb(200, 200, 200);
            this.Controls.Add(panelArama);

            // AD VE SOYAD label
            Label lblArama = new Label();
            lblArama.Text = "AD VE SOYAD :";
            lblArama.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblArama.ForeColor = Color.FromArgb(70, 80, 90);
            lblArama.Location = new Point(280, 12);
            lblArama.AutoSize = true;
            panelArama.Controls.Add(lblArama);

            // Arama TextBox
            txtArama = new TextBox();
            txtArama.Location = new Point(400, 9);
            txtArama.Size = new Size(150, 25);
            txtArama.Font = new Font("Segoe UI", 9);
            txtArama.BorderStyle = BorderStyle.FixedSingle;
            txtArama.TextChanged += TxtArama_TextChanged;
            panelArama.Controls.Add(txtArama);

            // Liste paneli (scrollable)
            panelListe = new Panel();
            panelListe.Location = new Point(0, 80);
            panelListe.Size = new Size(650, 520);
            panelListe.AutoScroll = true;
            panelListe.BackColor = Color.FromArgb(240, 240, 240);
            this.Controls.Add(panelListe);

            this.ResumeLayout(false);
        }

        private void LoadDataFromDatabase()
        {
            oyuncular.Clear();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Id, Ad, Soyad, DogumTarihi, Cinsiyet, Biyografi, ResimYolu FROM Oyuncular ORDER BY Id DESC";
                    using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, conn))
                    {
                        while (reader.Read())
                        {
                            oyuncular.Add(new Oyuncu
                            {
                                Id = reader.GetInt32(0),
                                Ad = reader.GetString(1),
                                Soyad = reader.GetString(2),
                                DogumTarihi = reader.IsDBNull(3) ? DateTime.MinValue : reader.GetDateTime(3),
                                Cinsiyet = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Biyografi = reader.IsDBNull(5) ? null : reader.GetString(5),
                                ResimYolu = reader.IsDBNull(6) ? null : reader.GetString(6),
                                HasImage = !reader.IsDBNull(6) && !string.IsNullOrEmpty(reader.GetString(6))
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

        private void DisplayOyuncular(string? filter = null)
        {
            panelListe.Controls.Clear();
            int yPosition = 0;

            var filteredList = oyuncular;
            if (!string.IsNullOrWhiteSpace(filter))
            {
                filteredList = oyuncular.Where(o =>
                    (o.Ad + " " + o.Soyad).ToUpper().Contains(filter.ToUpper())).ToList();
            }

            foreach (var oyuncu in filteredList)
            {
                Panel itemPanel = CreateOyuncuItem(oyuncu, yPosition);
                panelListe.Controls.Add(itemPanel);
                yPosition += 105;
            }
        }

        private Panel CreateOyuncuItem(Oyuncu oyuncu, int yPosition)
        {
            Panel panel = new Panel();
            panel.Location = new Point(0, yPosition);
            panel.Size = new Size(630, 100);
            panel.BackColor = Color.FromArgb(250, 250, 250);

            // Sol kenar çizgisi
            Panel leftBorder = new Panel();
            leftBorder.Location = new Point(0, 0);
            leftBorder.Size = new Size(4, 100);
            leftBorder.BackColor = Color.FromArgb(70, 80, 90);
            panel.Controls.Add(leftBorder);

            // Resim
            PictureBox picResim = new PictureBox();
            picResim.Location = new Point(15, 10);
            picResim.Size = new Size(80, 80);
            picResim.BackColor = Color.White;
            picResim.BorderStyle = BorderStyle.FixedSingle;
            picResim.SizeMode = PictureBoxSizeMode.Zoom;

            // Resim yolu varsa ve dosya mevcutsa yükle
            if (!string.IsNullOrEmpty(oyuncu.ResimYolu) && System.IO.File.Exists(oyuncu.ResimYolu))
            {
                try
                {
                    picResim.Image = Image.FromFile(oyuncu.ResimYolu);
                }
                catch
                {
                    DrawNoImageIcon(picResim);
                }
            }
            else
            {
                DrawNoImageIcon(picResim);
            }
            panel.Controls.Add(picResim);

            // Ad Soyad
            Label lblAdSoyad = new Label();
            lblAdSoyad.Text = oyuncu.Ad + " " + oyuncu.Soyad;
            lblAdSoyad.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblAdSoyad.ForeColor = Color.FromArgb(50, 50, 50);
            lblAdSoyad.Location = new Point(110, 22);
            lblAdSoyad.AutoSize = true;
            panel.Controls.Add(lblAdSoyad);

            // Cinsiyet ikonu (ismin sağında)
            Label lblCinsiyet = new Label();
            lblCinsiyet.Text = oyuncu.Cinsiyet == "Erkek" ? "♂" : "♀";
            lblCinsiyet.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblCinsiyet.ForeColor = oyuncu.Cinsiyet == "Erkek" ? Color.FromArgb(52, 152, 219) : Color.FromArgb(231, 76, 140);
            lblCinsiyet.Location = new Point(lblAdSoyad.Right + 5, 20);
            lblCinsiyet.AutoSize = true;
            panel.Controls.Add(lblCinsiyet);

            // DETAY butonu
            Button btnDetay = new Button();
            btnDetay.Text = "DETAY";
            btnDetay.Size = new Size(90, 35);
            btnDetay.Location = new Point(420, 55);
            btnDetay.FlatStyle = FlatStyle.Flat;
            btnDetay.FlatAppearance.BorderSize = 0;
            btnDetay.BackColor = Color.FromArgb(100, 120, 180);
            btnDetay.ForeColor = Color.White;
            btnDetay.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDetay.Cursor = Cursors.Hand;
            btnDetay.Tag = oyuncu;
            btnDetay.Click += BtnDetay_Click;
            panel.Controls.Add(btnDetay);

            // SİL butonu
            Button btnSil = new Button();
            btnSil.Text = "SİL";
            btnSil.Size = new Size(70, 35);
            btnSil.Location = new Point(520, 55);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.BackColor = Color.FromArgb(231, 100, 100);
            btnSil.ForeColor = Color.White;
            btnSil.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSil.Cursor = Cursors.Hand;
            btnSil.Tag = oyuncu;
            btnSil.Click += BtnSil_Click;
            panel.Controls.Add(btnSil);

            // Alt çizgi
            Panel bottomBorder = new Panel();
            bottomBorder.Location = new Point(0, 99);
            bottomBorder.Size = new Size(630, 1);
            bottomBorder.BackColor = Color.FromArgb(200, 200, 200);
            panel.Controls.Add(bottomBorder);

            return panel;
        }

        private void DrawSamplePersonImage(PictureBox pic, string cinsiyet)
        {
            Bitmap bmp = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(40, 50, 60));
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Basit kişi silueti
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(80, 90, 100)))
                {
                    // Kafa
                    g.FillEllipse(brush, 25, 10, 30, 30);
                    // Gövde
                    g.FillEllipse(brush, 15, 40, 50, 40);
                }
            }
            pic.Image = bmp;
        }

        private void DrawNoImageIcon(PictureBox pic)
        {
            Bitmap bmp = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Daire çiz
                using (Pen pen = new Pen(Color.FromArgb(40, 50, 60), 3))
                {
                    g.DrawEllipse(pen, 10, 10, 60, 60);
                }

                // Çapraz çizgi
                using (Pen pen = new Pen(Color.FromArgb(40, 50, 60), 3))
                {
                    g.DrawLine(pen, 18, 65, 62, 18);
                }

                // Kamera ikonu
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 50, 60)))
                {
                    g.FillRectangle(brush, 25, 30, 30, 20);
                    g.FillEllipse(brush, 32, 34, 14, 14);
                }

                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.FillEllipse(brush, 35, 37, 8, 8);
                }
            }
            pic.Image = bmp;
        }

        private void TxtArama_TextChanged(object? sender, EventArgs e)
        {
            DisplayOyuncular(txtArama.Text);
        }

        private void BtnDetay_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Oyuncu oyuncu)
            {
                MessageBox.Show($"Oyuncu Detayı:\n\nAd: {oyuncu.Ad}\nSoyad: {oyuncu.Soyad}\nCinsiyet: {oyuncu.Cinsiyet}",
                    "Detay", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Oyuncu oyuncu)
            {
                var result = MessageBox.Show($"{oyuncu.Ad} {oyuncu.Soyad} silinecek. Emin misiniz?",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        string query = "DELETE FROM Oyuncular WHERE Id = @id";
                        var parameters = new SqlParameter[] { new SqlParameter("@id", oyuncu.Id) };
                        DatabaseHelper.ExecuteNonQuery(query, parameters);
                        
                        oyuncular.Remove(oyuncu);
                        DisplayOyuncular(txtArama.Text);
                        MessageBox.Show("Oyuncu silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Silme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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

    // Oyuncu sınıfı
    public class Oyuncu
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string Cinsiyet { get; set; } = "";
        public DateTime DogumTarihi { get; set; }
        public string? Biyografi { get; set; }
        public string? ResimYolu { get; set; }
        public bool HasImage { get; set; }
    }
}
