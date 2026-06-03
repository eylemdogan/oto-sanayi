using System.Drawing;
using System.Windows.Forms;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Sekmeli ana ekran: Araçlar, Müşteriler, Rezervasyonlar, Ödemeler (+ admin: Kullanıcılar).</summary>
    public class MainForm : Form
    {
        /// <summary>Kullanıcı "Çıkış" yaptıysa true; Program tekrar giriş ekranını açar.</summary>
        public bool LogoutRequested { get; private set; }

        public MainForm(User user)
        {
            Text = "vrCar — Araç Kiralama Otomasyon Sistemi";
            Width = 1200;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 580);
            BackColor = UiHelpers.PanelBg;
            Font = UiHelpers.BaseFont;

            // Üst bilgi şeridi: oturum bilgisi + çıkış
            var header = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = UiHelpers.Accent };
            header.Controls.Add(new Label
            {
                Text = $"Oturum: {user.FullName}  •  {user.Role}",
                ForeColor = Color.White,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(14, 11)
            });
            var btnLogout = new Button
            {
                Text = "Çıkış",
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = UiHelpers.Accent,
                Cursor = Cursors.Hand,
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                Padding = new Padding(10, 4, 10, 4)
            };
            btnLogout.FlatAppearance.BorderColor = Color.White;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.Click += (s, e) => { LogoutRequested = true; Close(); };
            header.Controls.Add(btnLogout);
            header.Resize += (s, e) => btnLogout.Location = new Point(header.Width - btnLogout.Width - 14, 7);

            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(16, 8) };

            var carsView = new CarsView();
            var customersView = new CustomersView();
            var reservationsView = new ReservationsView();
            var paymentsView = new PaymentsView();

            // Sekme açıldıkça veriyi tazele (örn. rezervasyon sonrası araç durumu değişir).
            reservationsView.DataChanged += () => carsView.ReloadData();
            paymentsView.DataChanged += () =>
            {
                reservationsView.ReloadData();
                carsView.ReloadData();
            };

            tabs.TabPages.Add(WrapTab("Araçlar", carsView));
            tabs.TabPages.Add(WrapTab("Müşteriler", customersView));
            tabs.TabPages.Add(WrapTab("Rezervasyonlar", reservationsView));
            tabs.TabPages.Add(WrapTab("Ödemeler", paymentsView));

            // Kullanıcı yönetimi yalnızca yöneticilerde görünür.
            if (user.IsAdmin)
                tabs.TabPages.Add(WrapTab("Kullanıcılar", new UsersView(user)));

            tabs.Selected += (s, e) =>
            {
                if (e.TabPage?.Controls.Count > 0 && e.TabPage.Controls[0] is IRefreshable v)
                    v.ReloadData();
            };

            Controls.Add(tabs);
            Controls.Add(header);
        }

        private static TabPage WrapTab(string title, Control content)
        {
            var page = new TabPage(title);
            content.Dock = DockStyle.Fill;
            page.Controls.Add(content);
            return page;
        }
    }

    /// <summary>Sekme seçildiğinde verisini tazeleyebilen görünümler için.</summary>
    public interface IRefreshable
    {
        void ReloadData();
    }
}
