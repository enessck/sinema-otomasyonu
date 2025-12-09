namespace SinemaOtomasyon
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            // Önce giriş ekranını göster
            GirisForm girisForm = new GirisForm();
            Application.Run(girisForm);
            
            // Giriş başarılıysa ana formu aç
            if (girisForm.GirisBasarili)
            {
                Application.Run(new AnaForm());
            }
        }
    }
}
