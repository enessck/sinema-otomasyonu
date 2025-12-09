namespace SinemaOtomasyon
{
    public partial class AnaForm : Form
    {
        private Panel panelMenu;
        private Panel panelContent;
        private Label lblTitle;
        private Button btnClose;

        public AnaForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "zinematiX.com [ANAFORM]";
            this.Size = new Size(1024, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(60, 60, 60);

            // Başlık paneli
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 25;
            panelHeader.BackColor = Color.FromArgb(70, 70, 70);
            this.Controls.Add(panelHeader);

            // Başlık etiketi
            lblTitle = new Label();
            lblTitle.Text = "zinematiX.com [ANAFORM]";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 9);
            lblTitle.Location = new Point(5, 4);
            lblTitle.AutoSize = true;
            panelHeader.Controls.Add(lblTitle);

            // Küçültme butonu (önce eklenir, en solda görünür)
            Button btnMinimize = new Button();
            btnMinimize.Text = "—";
            btnMinimize.ForeColor = Color.White;
            btnMinimize.BackColor = Color.FromArgb(70, 70, 70);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.Size = new Size(35, 25);
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            panelHeader.Controls.Add(btnMinimize);

            // Büyütme/Küçültme butonu (ortada)
            Button btnMaximize = new Button();
            btnMaximize.Text = "☐";
            btnMaximize.ForeColor = Color.White;
            btnMaximize.BackColor = Color.FromArgb(70, 70, 70);
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.FlatAppearance.BorderSize = 0;
            btnMaximize.Size = new Size(35, 25);
            btnMaximize.Dock = DockStyle.Right;
            btnMaximize.Click += (s, e) => {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                    btnMaximize.Text = "☐";
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                    btnMaximize.Text = "❐";
                }
            };
            panelHeader.Controls.Add(btnMaximize);

            // Kapatma butonu (son eklenir, en sağda görünür)
            btnClose = new Button();
            btnClose.Text = "X";
            btnClose.ForeColor = Color.White;
            btnClose.BackColor = Color.FromArgb(192, 57, 43);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Size = new Size(35, 25);
            btnClose.Dock = DockStyle.Right;
            btnClose.Click += (s, e) => this.Close();
            panelHeader.Controls.Add(btnClose);

            // Sürükleme için mouse events
            panelHeader.MouseDown += PanelHeader_MouseDown;
            lblTitle.MouseDown += PanelHeader_MouseDown;

            // Sol menü paneli
            panelMenu = new Panel();
            panelMenu.Width = 180;
            panelMenu.Dock = DockStyle.Left;
            panelMenu.BackColor = Color.FromArgb(60, 60, 60);
            panelMenu.Padding = new Padding(0, 30, 0, 0);
            this.Controls.Add(panelMenu);

            // İçerik paneli
            panelContent = new Panel();
            panelContent.Dock = DockStyle.Fill;
            panelContent.BackColor = Color.FromArgb(200, 200, 200);
            this.Controls.Add(panelContent);

            // Menü butonlarını oluştur
            CreateMenuButtons();

            this.ResumeLayout(false);
        }

        private void CreateMenuButtons()
        {
            string[] menuItems = new string[]
            {
                "YÖNETMEN KAYIT EKRANI",
                "YÖNETMEN LİSTE EKRANI",
                "OYUNCU KAYIT EKRANI",
                "OYUNCU LİSTE EKRANI",
                "SALON KAYIT EKRANI",
                "FİLM KAYIT EKRANI",
                "FİLM LİSTE EKRANI",
                "BİLET OLUŞTURMA EKRANI",
                "BİLET SORGULAMA EKRANI",
                "SALON ATAMA EKRANI"
            };

            int yPosition = 5;

            foreach (string menuItem in menuItems)
            {
                Button btn = new Button();
                btn.Text = menuItem;
                btn.Size = new Size(170, 30);
                btn.Location = new Point(5, yPosition);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.FromArgb(85, 98, 112);
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
                btn.Tag = menuItem;

                // Hover efektleri
                btn.MouseEnter += (s, e) => {
                    ((Button)s!).BackColor = Color.FromArgb(100, 115, 130);
                };
                btn.MouseLeave += (s, e) => {
                    ((Button)s!).BackColor = Color.FromArgb(85, 98, 112);
                };

                btn.Click += MenuButton_Click;

                panelMenu.Controls.Add(btn);
                yPosition += 35;
            }
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string menuName = btn.Tag?.ToString() ?? "";

                switch (menuName)
                {
                    case "YÖNETMEN KAYIT EKRANI":
                        YonetmenKayitForm yonetmenKayitForm = new YonetmenKayitForm();
                        yonetmenKayitForm.ShowDialog();
                        break;
                    case "YÖNETMEN LİSTE EKRANI":
                        YonetmenListeForm yonetmenListeForm = new YonetmenListeForm();
                        yonetmenListeForm.ShowDialog();
                        break;
                    case "SALON KAYIT EKRANI":
                        SalonKayitForm salonKayitForm = new SalonKayitForm();
                        salonKayitForm.ShowDialog();
                        break;
                    case "OYUNCU KAYIT EKRANI":
                        OyuncuKayitForm oyuncuKayitForm = new OyuncuKayitForm();
                        oyuncuKayitForm.ShowDialog();
                        break;
                    case "OYUNCU LİSTE EKRANI":
                        OyuncuListeForm oyuncuListeForm = new OyuncuListeForm();
                        oyuncuListeForm.ShowDialog();
                        break;
                    case "FİLM KAYIT EKRANI":
                        FilmKayitForm filmKayitForm = new FilmKayitForm();
                        filmKayitForm.ShowDialog();
                        break;
                    case "FİLM LİSTE EKRANI":
                        FilmListeForm filmListeForm = new FilmListeForm();
                        filmListeForm.ShowDialog();
                        break;
                    case "BİLET OLUŞTURMA EKRANI":
                        BiletOlusturmaForm biletOlusturmaForm = new BiletOlusturmaForm();
                        biletOlusturmaForm.ShowDialog();
                        break;
                    case "BİLET SORGULAMA EKRANI":
                        BiletSorgulamaForm biletSorgulamaForm = new BiletSorgulamaForm();
                        biletSorgulamaForm.ShowDialog();
                        break;
                    case "SALON ATAMA EKRANI":
                        SalonAtamaForm salonAtamaForm = new SalonAtamaForm();
                        salonAtamaForm.ShowDialog();
                        break;
                    default:
                        // İçerik panelini temizle
                        panelContent.Controls.Clear();

                        // Seçilen menüyü göster
                        Label lblSelected = new Label();
                        lblSelected.Text = btn.Text + " seçildi";
                        lblSelected.Font = new Font("Segoe UI", 14);
                        lblSelected.ForeColor = Color.FromArgb(60, 60, 60);
                        lblSelected.AutoSize = true;
                        lblSelected.Location = new Point(20, 20);
                        panelContent.Controls.Add(lblSelected);
                        break;
                }
            }
        }

        // Form sürükleme için
        private Point mouseOffset;

        private void PanelHeader_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseOffset = new Point(-e.X, -e.Y);
                this.MouseMove += AnaForm_MouseMove;
                this.MouseUp += AnaForm_MouseUp;
                
                if (sender is Panel)
                {
                    ((Panel)sender).MouseMove += AnaForm_MouseMove;
                    ((Panel)sender).MouseUp += AnaForm_MouseUp;
                }
                else if (sender is Label)
                {
                    ((Label)sender).MouseMove += AnaForm_MouseMove;
                    ((Label)sender).MouseUp += AnaForm_MouseUp;
                }
            }
        }

        private void AnaForm_MouseMove(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouseOffset.X, mouseOffset.Y);
                this.Location = mousePos;
            }
        }

        private void AnaForm_MouseUp(object? sender, MouseEventArgs e)
        {
            this.MouseMove -= AnaForm_MouseMove;
            this.MouseUp -= AnaForm_MouseUp;
        }
    }
}
