namespace SinemaOtomasyon
{
    public class BiletDetayForm : Form
    {
        private string biletNo;

        public BiletDetayForm(string biletNumarasi)
        {
            this.biletNo = biletNumarasi;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[BİLET DETAY EKRANI]";
            this.Size = new Size(750, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(245, 245, 245);

            // Başlık paneli
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 35;
            panelHeader.BackColor = Color.FromArgb(70, 80, 90);
            this.Controls.Add(panelHeader);

            Label lblTitle = new Label();
            lblTitle.Text = "[BİLET DETAY EKRANI]";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTitle.Location = new Point(10, 8);
            lblTitle.AutoSize = true;
            panelHeader.Controls.Add(lblTitle);

            Button btnKapat = new Button();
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

            panelHeader.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };
            lblTitle.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };

            // Sol bilet paneli
            Panel panelSolBilet = new Panel();
            panelSolBilet.Location = new Point(25, 55);
            panelSolBilet.Size = new Size(260, 295);
            panelSolBilet.BackColor = Color.White;
            panelSolBilet.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelSolBilet);

            // Sol üst turuncu bant
            Panel panelSolUst = new Panel();
            panelSolUst.Location = new Point(0, 0);
            panelSolUst.Size = new Size(220, 30);
            panelSolUst.BackColor = Color.FromArgb(200, 140, 60);
            panelSolBilet.Controls.Add(panelSolUst);

            // Film ikonu ve site adı
            Label lblSolSite = new Label();
            lblSolSite.Text = "🎬 zinematiX.com";
            lblSolSite.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSolSite.ForeColor = Color.White;
            lblSolSite.Location = new Point(5, 6);
            lblSolSite.AutoSize = true;
            panelSolUst.Controls.Add(lblSolSite);

            // Kamera ikonu
            Label lblKamera = new Label();
            lblKamera.Text = "🎥";
            lblKamera.Font = new Font("Segoe UI", 20);
            lblKamera.Location = new Point(110, 35);
            lblKamera.AutoSize = true;
            panelSolBilet.Controls.Add(lblKamera);

            // Film adı
            Label lblFilmAdiSol = new Label();
            lblFilmAdiSol.Text = "HIZLI VE ÖFKELİ 10";
            lblFilmAdiSol.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFilmAdiSol.ForeColor = Color.FromArgb(50, 50, 50);
            lblFilmAdiSol.Location = new Point(55, 82);
            lblFilmAdiSol.AutoSize = true;
            panelSolBilet.Controls.Add(lblFilmAdiSol);

            // Tarih ve saat
            Label lblTarihSaat = new Label();
            lblTarihSaat.Text = "22-05-2023 17:00";
            lblTarihSaat.Font = new Font("Segoe UI", 8);
            lblTarihSaat.ForeColor = Color.FromArgb(100, 100, 100);
            lblTarihSaat.Location = new Point(25, 120);
            lblTarihSaat.AutoSize = true;
            panelSolBilet.Controls.Add(lblTarihSaat);

            // Salon
            Label lblSalon = new Label();
            lblSalon.Text = "SALON 1";
            lblSalon.Font = new Font("Segoe UI", 8);
            lblSalon.ForeColor = Color.FromArgb(100, 100, 100);
            lblSalon.Location = new Point(25, 138);
            lblSalon.AutoSize = true;
            panelSolBilet.Controls.Add(lblSalon);

            // Bilet numarası (barkod altı)
            Label lblBiletNoSol = new Label();
            lblBiletNoSol.Text = biletNo;
            lblBiletNoSol.Font = new Font("Segoe UI", 8);
            lblBiletNoSol.ForeColor = Color.FromArgb(100, 100, 100);
            lblBiletNoSol.Location = new Point(165, 180);
            lblBiletNoSol.AutoSize = true;
            panelSolBilet.Controls.Add(lblBiletNoSol);

            // Barkod sol (alt sağ)
            PictureBox picBarkodSol = new PictureBox();
            picBarkodSol.Location = new Point(160, 135);
            picBarkodSol.Size = new Size(90, 45);
            DrawBarcode(picBarkodSol);
            panelSolBilet.Controls.Add(picBarkodSol);

            // Koltuk ikonu ve koltuklar
            Label lblKoltukIkon = new Label();
            lblKoltukIkon.Text = "🎤";
            lblKoltukIkon.Font = new Font("Segoe UI", 11);
            lblKoltukIkon.Location = new Point(20, 210);
            lblKoltukIkon.AutoSize = true;
            panelSolBilet.Controls.Add(lblKoltukIkon);

            Label lblKoltuklar = new Label();
            lblKoltuklar.Text = "A1,A3,A7,B8,C7,A1,A3,A7,A1,A3,A7,B8,C7,B8,C7";
            lblKoltuklar.Font = new Font("Segoe UI", 7);
            lblKoltuklar.ForeColor = Color.FromArgb(80, 80, 80);
            lblKoltuklar.Location = new Point(40, 212);
            lblKoltuklar.Size = new Size(200, 45);
            panelSolBilet.Controls.Add(lblKoltuklar);

            // Sağ bilet paneli
            Panel panelSagBilet = new Panel();
            panelSagBilet.Location = new Point(280, 55);
            panelSagBilet.Size = new Size(470, 295);
            panelSagBilet.BackColor = Color.White;
            panelSagBilet.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelSagBilet);

            // Sağ üst turuncu bant
            Panel panelSagUst = new Panel();
            panelSagUst.Location = new Point(0, 0);
            panelSagUst.Size = new Size(450, 30);
            panelSagUst.BackColor = Color.FromArgb(200, 140, 60);
            panelSagBilet.Controls.Add(panelSagUst);

            // Sağ site adı
            Label lblSagSite = new Label();
            lblSagSite.Text = "🎬 zinematiX.com";
            lblSagSite.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSagSite.ForeColor = Color.White;
            lblSagSite.Location = new Point(5, 6);
            lblSagSite.AutoSize = true;
            panelSagUst.Controls.Add(lblSagSite);

            // Film ikonu ve adı sağ
            Label lblFilmIkon = new Label();
            lblFilmIkon.Text = "🎬";
            lblFilmIkon.Font = new Font("Segoe UI", 11);
            lblFilmIkon.Location = new Point(25, 55);
            lblFilmIkon.AutoSize = true;
            panelSagBilet.Controls.Add(lblFilmIkon);

            Label lblFilmAdiSag = new Label();
            lblFilmAdiSag.Text = "HIZLI VE ÖFKELİ 10";
            lblFilmAdiSag.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblFilmAdiSag.ForeColor = Color.FromArgb(70, 80, 90);
            lblFilmAdiSag.Location = new Point(55, 53);
            lblFilmAdiSag.AutoSize = true;
            panelSagBilet.Controls.Add(lblFilmAdiSag);

            // Tarih sağ üst
            Label lblTarihSag = new Label();
            lblTarihSag.Text = "23-05-2023 14:00";
            lblTarihSag.Font = new Font("Segoe UI", 9);
            lblTarihSag.ForeColor = Color.FromArgb(100, 100, 100);
            lblTarihSag.Location = new Point(325, 53);
            lblTarihSag.AutoSize = true;
            panelSagBilet.Controls.Add(lblTarihSag);

            // Bilgi satırları
            int infoY = 95;
            int labelX = 80;
            int valueX = 210;

            CreateInfoRow(panelSagBilet, "AD SOYAD :", "null", labelX, valueX, infoY);
            CreateInfoRow(panelSagBilet, "TELEFON NO :", "null", labelX, valueX, infoY + 24);
            CreateInfoRow(panelSagBilet, "TARİH :", "null", labelX, valueX, infoY + 48);
            CreateInfoRow(panelSagBilet, "SALON/SEANS :", "null", labelX, valueX, infoY + 72);
            CreateInfoRow(panelSagBilet, "BİLET TÜRÜ :", "null", labelX, valueX, infoY + 96);

            // Koltuk ikonu ve koltuklar sağ
            Label lblKoltukIkonSag = new Label();
            lblKoltukIkonSag.Text = "🎤";
            lblKoltukIkonSag.Font = new Font("Segoe UI", 11);
            lblKoltukIkonSag.Location = new Point(80, 220);
            lblKoltukIkonSag.AutoSize = true;
            panelSagBilet.Controls.Add(lblKoltukIkonSag);

            Label lblKoltukSag = new Label();
            lblKoltukSag.Text = "A1,A3,A7,B8,C7,A1,A3,A7,A1,A3,A7,B8,C7,B8,C7";
            lblKoltukSag.Font = new Font("Segoe UI", 8);
            lblKoltukSag.ForeColor = Color.FromArgb(80, 80, 80);
            lblKoltukSag.Location = new Point(100, 220);
            lblKoltukSag.Size = new Size(260, 40);
            panelSagBilet.Controls.Add(lblKoltukSag);

            // Barkod sağ
            PictureBox picBarkodSag = new PictureBox();
            picBarkodSag.Location = new Point(360, 170);
            picBarkodSag.Size = new Size(95, 55);
            DrawBarcode(picBarkodSag);
            panelSagBilet.Controls.Add(picBarkodSag);

            // Barkod altı numara
            Label lblBarkodNo = new Label();
            lblBarkodNo.Text = biletNo;
            lblBarkodNo.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblBarkodNo.ForeColor = Color.FromArgb(50, 50, 50);
            lblBarkodNo.Location = new Point(365, 230);
            lblBarkodNo.AutoSize = true;
            panelSagBilet.Controls.Add(lblBarkodNo);

            this.ResumeLayout(false);
        }

        private void CreateInfoRow(Panel parent, string label, string value, int labelX, int valueX, int y)
        {
            Label lblLabel = new Label();
            lblLabel.Text = label;
            lblLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblLabel.ForeColor = Color.FromArgb(80, 80, 80);
            lblLabel.Location = new Point(labelX, y);
            lblLabel.AutoSize = true;
            lblLabel.TextAlign = ContentAlignment.MiddleRight;
            parent.Controls.Add(lblLabel);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 9);
            lblValue.ForeColor = Color.FromArgb(200, 140, 60);
            lblValue.Location = new Point(valueX, y);
            lblValue.AutoSize = true;
            parent.Controls.Add(lblValue);
        }

        private void DrawBarcode(PictureBox pic)
        {
            Bitmap bmp = new Bitmap(pic.Width, pic.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                Random rnd = new Random(12345);
                int x = 5;
                while (x < pic.Width - 5)
                {
                    int width = rnd.Next(1, 4);
                    if (rnd.Next(2) == 0)
                    {
                        using (SolidBrush brush = new SolidBrush(Color.Black))
                        {
                            g.FillRectangle(brush, x, 5, width, pic.Height - 10);
                        }
                    }
                    x += width + 1;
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
