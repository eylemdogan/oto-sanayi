using System;
using System.Windows.Forms;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Yeni kullanıcı ekleme penceresi.</summary>
    public class UserEditDialog : Form
    {
        private readonly TextBox _txtUser = new();
        private readonly TextBox _txtName = new();
        private readonly TextBox _txtPass = new() { UseSystemPasswordChar = true };
        private readonly ComboBox _cboRole = new() { DropDownStyle = ComboBoxStyle.DropDownList };

        public User Result { get; private set; }
        public string PlainPassword { get; private set; }

        public UserEditDialog()
        {
            Text = "Yeni Kullanıcı";
            Width = 480;
            Height = 340;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = UiHelpers.PanelBg;
            Font = UiHelpers.BaseFont;

            _cboRole.Items.AddRange(new object[] { "Personel", "Admin" });
            _cboRole.SelectedIndex = 0;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                Padding = new Padding(12),
                AutoSize = true,
                ColumnStyles = { new ColumnStyle(SizeType.Absolute, 140), new ColumnStyle(SizeType.Percent, 100) }
            };
            void Row(string label, Control c)
            {
                c.Anchor = AnchorStyles.Left | AnchorStyles.Right; c.Width = 290;
                layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 6, 0, 0) });
                layout.Controls.Add(c);
            }
            Row("Kullanıcı Adı:", _txtUser);
            Row("Ad Soyad:", _txtName);
            Row("Parola:", _txtPass);
            Row("Rol:", _cboRole);

            var btnSave = UiHelpers.PrimaryButton("Kaydet");
            var btnCancel = UiHelpers.SecondaryButton("İptal");
            btnCancel.DialogResult = DialogResult.Cancel;
            btnSave.Click += OnSave;
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(12), Height = 64, BackColor = UiHelpers.PanelBg };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnSave);

            Controls.Add(layout);
            Controls.Add(buttons);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void OnSave(object sender, EventArgs e)
        {
            try
            {
                Result = new User
                {
                    Username = _txtUser.Text,
                    FullName = _txtName.Text,
                    Role = _cboRole.SelectedItem.ToString()
                };
                PlainPassword = _txtPass.Text;
                if (string.IsNullOrWhiteSpace(PlainPassword) || PlainPassword.Length < 4)
                    throw new ArgumentException("Parola en az 4 karakter olmalı.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Geçersiz Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
