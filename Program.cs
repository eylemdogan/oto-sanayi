using System;
using System.Windows.Forms;
using vrCar.Data;
using vrCar.Forms;

namespace vrCar
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı başlatılamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Giriş → Ana ekran. "Çıkış" yapılırsa tekrar giriş ekranına dön.
            while (true)
            {
                using var login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK)
                    return; // giriş iptal edildi → uygulamayı kapat

                var main = new MainForm(login.LoggedInUser);
                Application.Run(main);

                if (!main.LogoutRequested)
                    return; // pencere normal kapatıldı → uygulamayı kapat
            }
        }
    }
}
