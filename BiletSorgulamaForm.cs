using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public class BiletSorgulamaForm : Form
    {
        private TextBox txtBiletNumarasi;
        private Button btnSorgula;

        public BiletSorgulamaForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "[BİLET SORGULAMA EKRANI]";
            this.Size = new Size(500, 200);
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
            lblTitle.Text = "[BİLET SORGULAMA EKRANI]";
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

            // BİLET NUMARASI Label
            Label lblBiletNumarasi = new Label();
            lblBiletNumarasi.Text = "BİLET NUMARASI";
            lblBiletNumarasi.Font = new Font("Segoe UI", 10);
            lblBiletNumarasi.ForeColor = Color.FromArgb(80, 80, 80);
            lblBiletNumarasi.Location = new Point(30, 70);
            lblBiletNumarasi.AutoSize = true;
            this.Controls.Add(lblBiletNumarasi);

            // BİLET NUMARASI TextBox
            txtBiletNumarasi = new TextBox();
            txtBiletNumarasi.Location = new Point(180, 67);
            txtBiletNumarasi.Size = new Size(280, 28);
            txtBiletNumarasi.Font = new Font("Segoe UI", 11);
            txtBiletNumarasi.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtBiletNumarasi);

            // SORGULA butonu
            btnSorgula = new Button();
            btnSorgula.Text = "SORGULA";
            btnSorgula.Location = new Point(170, 115);
            btnSorgula.Size = new Size(280, 45);
            btnSorgula.FlatStyle = FlatStyle.Flat;
            btnSorgula.FlatAppearance.BorderSize = 0;
            btnSorgula.BackColor = Color.FromArgb(180, 180, 180);
            btnSorgula.ForeColor = Color.White;
            btnSorgula.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSorgula.Cursor = Cursors.Hand;
            btnSorgula.Click += BtnSorgula_Click;
            this.Controls.Add(btnSorgula);

            this.ResumeLayout(false);
        }

        private void BtnSorgula_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBiletNumarasi.Text))
            {
                MessageBox.Show("Lütfen bilet numarası giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Veritabanından bilet sorgula
            try
            {
                string query = "SELECT BiletNo, MusteriAd, KoltukNo, Fiyat FROM Biletler WHERE BiletNo LIKE @biletNo";
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var parameters = new SqlParameter[] { new SqlParameter("@biletNo", txtBiletNumarasi.Text + "%") };
                    using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, conn, parameters))
                    {
                        if (reader.Read())
                        {
                            BiletDetayForm detayForm = new BiletDetayForm(txtBiletNumarasi.Text);
                            detayForm.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("Bilet bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Veritabanı hatası olsa bile detay formunu aç
                BiletDetayForm detayForm = new BiletDetayForm(txtBiletNumarasi.Text);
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
}
