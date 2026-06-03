using System;
using System.Drawing;
using System.Windows.Forms;
using vrCar.Data;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Kullanıcı giriş ekranı. Başarılı girişte LoggedInUser dolar.</summary>
    public class LoginForm : Form
    {
        private readonly UserRepository _users = new();
        private readonly TextBox _txtUser = new();
        private readonly TextBox _txtPass = new();

        public User LoggedInUser { get; private set; }

        public LoginForm()
        {
            Text = "vrCar — Giriş";
            Width = 470;
            Height = 380;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = UiHelpers.BaseFont;

            // Üst başlık şeridi
            var header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = UiHelpers.Accent };
            header.Controls.Add(new Label
            {
                Text = "vrCar",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 16)
            });

            var lblSub = new Label
            {
                Text = "Araç Kiralama Otomasyon Sistemi",
                ForeColor = UiHelpers.TextDark,
                AutoSize = true,
                Location = new Point(26, 86)
            };

            var lblUser = new Label { Text = "Kullanıcı Adı", AutoSize = true, Location = new Point(26, 120) };
            _txtUser.SetBounds(26, 142, 400, 28);
            _txtUser.Font = UiHelpers.BaseFont;

            var lblPass = new Label { Text = "Parola", AutoSize = true, Location = new Point(26, 178) };
            _txtPass.SetBounds(26, 200, 400, 28);
            _txtPass.Font = UiHelpers.BaseFont;
            _txtPass.UseSystemPasswordChar = true;

            var btnLogin = UiHelpers.PrimaryButton("Giriş Yap");
            btnLogin.SetBounds(26, 244, 400, 40);
            btnLogin.AutoSize = false;
            btnLogin.Click += (s, e) => TryLogin();

            var lblHint = new Label
            {
                Text = "Varsayılan: admin / admin123",
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(26, 294)
            };

            Controls.Add(lblHint);
            Controls.Add(btnLogin);
            Controls.Add(_txtPass);
            Controls.Add(lblPass);
            Controls.Add(_txtUser);
            Controls.Add(lblUser);
            Controls.Add(lblSub);
            Controls.Add(header);

            AcceptButton = btnLogin; // Enter ile giriş
            ActiveControl = _txtUser;
        }

        private void TryLogin()
        {
            string u = _txtUser.Text.Trim();
            string p = _txtPass.Text;

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                MessageBox.Show("Kullanıcı adı ve parolayı girin.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = _users.ValidateLogin(u, p);
                if (user == null)
                {
                    MessageBox.Show("Kullanıcı adı veya parola hatalı.", "Giriş Başarısız",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _txtPass.Clear();
                    _txtPass.Focus();
                    return;
                }

                LoggedInUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
