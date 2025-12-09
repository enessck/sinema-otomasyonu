using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class GirisForm : Form
    {
        private TextBox txtYetkiliKisi;
        private TextBox txtSifre;
        private Button btnGirisYap;
        private Button btnKapat;

        public bool GirisBasarili { get; private set; } = false;

        public GirisForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "zinematiX.com";
            this.Size = new Size(450, 280);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(245, 245, 245);

            // Başlık paneli
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 35;
            panelHeader.BackColor = Color.FromArgb(230, 230, 230);
            this.Controls.Add(panelHeader);

            // Başlık etiketi
            Label lblTitle = new Label();
            lblTitle.Text = "zinematiX.com";
            lblTitle.ForeColor = Color.FromArgb(50, 80, 100);
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.Location = new Point(15, 7);
            lblTitle.AutoSize = true;
            panelHeader.Controls.Add(lblTitle);

            // Kapatma butonu
            btnKapat = new Button();
            btnKapat.Text = "X";
            btnKapat.ForeColor = Color.White;
            btnKapat.BackColor = Color.FromArgb(192, 57, 43);
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Size = new Size(40, 35);
            btnKapat.Location = new Point(this.Width - 40, 0);
            btnKapat.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnKapat.Click += (s, e) => this.Close();
            panelHeader.Controls.Add(btnKapat);

            // Sürükleme
            panelHeader.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };
            lblTitle.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { DragForm(); } };

            // İçerik paneli
            Panel panelContent = new Panel();
            panelContent.Location = new Point(30, 55);
            panelContent.Size = new Size(390, 180);
            panelContent.BackColor = Color.White;
            panelContent.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelContent);

            // YETKİLİ KİŞİ Label
            Label lblYetkiliKisi = new Label();
            lblYetkiliKisi.Text = "YETKİLİ KİŞİ";
            lblYetkiliKisi.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblYetkiliKisi.ForeColor = Color.FromArgb(50, 80, 100);
            lblYetkiliKisi.Location = new Point(10, 25);
            lblYetkiliKisi.AutoSize = true;
            panelContent.Controls.Add(lblYetkiliKisi);

            // YETKİLİ KİŞİ TextBox
            txtYetkiliKisi = new TextBox();
            txtYetkiliKisi.Location = new Point(120, 22);
            txtYetkiliKisi.Size = new Size(240, 28);
            txtYetkiliKisi.Font = new Font("Segoe UI", 11);
            txtYetkiliKisi.BorderStyle = BorderStyle.FixedSingle;
            panelContent.Controls.Add(txtYetkiliKisi);

            // ŞİFRE Label
            Label lblSifre = new Label();
            lblSifre.Text = "ŞİFRE";
            lblSifre.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(50, 80, 100);
            lblSifre.Location = new Point(20, 65);
            lblSifre.AutoSize = true;
            panelContent.Controls.Add(lblSifre);

            // ŞİFRE TextBox
            txtSifre = new TextBox();
            txtSifre.Location = new Point(120, 62);
            txtSifre.Size = new Size(240, 28);
            txtSifre.Font = new Font("Segoe UI", 11);
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            txtSifre.PasswordChar = '*';
            panelContent.Controls.Add(txtSifre);

            // GİRİŞ YAP butonu
            btnGirisYap = new Button();
            btnGirisYap.Text = "GİRİŞ YAP";
            btnGirisYap.Location = new Point(100, 115);
            btnGirisYap.Size = new Size(180, 45);
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.FlatAppearance.BorderSize = 1;
            btnGirisYap.FlatAppearance.BorderColor = Color.FromArgb(50, 80, 100);
            btnGirisYap.BackColor = Color.White;
            btnGirisYap.ForeColor = Color.FromArgb(50, 80, 100);
            btnGirisYap.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnGirisYap.Cursor = Cursors.Hand;
            btnGirisYap.Click += BtnGirisYap_Click;
            panelContent.Controls.Add(btnGirisYap);

            // Enter tuşu ile giriş
            this.AcceptButton = btnGirisYap;

            this.ResumeLayout(false);
        }

        private void BtnGirisYap_Click(object? sender, EventArgs e)
        {
            string yetkiliKisi = txtYetkiliKisi.Text.Trim();
            string sifre = txtSifre.Text;

            // Veritabanından kullanıcı doğrulama
            try
            {
                string query = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @kullanici AND Sifre = @sifre";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@kullanici", yetkiliKisi),
                    new SqlParameter("@sifre", sifre)
                };

                object? result = DatabaseHelper.ExecuteScalar(query, parameters);
                int count = result != null ? Convert.ToInt32(result) : 0;

                if (count > 0)
                {
                    GirisBasarili = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Yetkili kişi veya şifre hatalı!", "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
            catch (Exception ex)
            {
                // Veritabanı bağlantısı yoksa varsayılan kullanıcı ile giriş
                if (yetkiliKisi.ToLower() == "admin" && sifre == "1907")
                {
                    GirisBasarili = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show($"Veritabanı hatası: {ex.Message}\n\nVarsayılan giriş deneniyor...", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSifre.Clear();
                    txtSifre.Focus();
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
}
