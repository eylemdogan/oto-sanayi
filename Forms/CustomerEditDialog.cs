using System;
using System.Windows.Forms;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Müşteri ekleme/güncelleme penceresi.</summary>
    public class CustomerEditDialog : Form
    {
        private readonly TextBox _txtName = new();
        private readonly TextBox _txtTc = new();
        private readonly TextBox _txtPhone = new();
        private readonly TextBox _txtEmail = new();
        private readonly TextBox _txtLicense = new();

        public Customer Result { get; private set; }
        private readonly int _editId;

        public CustomerEditDialog(Customer existing = null)
        {
            _editId = existing?.Id ?? 0;
            Text = existing != null ? "Müşteri Güncelle" : "Yeni Müşteri";
            Width = 500;
            Height = 360;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = UiHelpers.PanelBg;
            Font = UiHelpers.BaseFont;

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
            Row("Ad Soyad:", _txtName);
            Row("TC Kimlik No:", _txtTc);
            Row("Telefon:", _txtPhone);
            Row("E-posta:", _txtEmail);
            Row("Ehliyet No:", _txtLicense);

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

            if (existing != null)
            {
                _txtName.Text = existing.FullName;
                _txtTc.Text = existing.NationalId;
                _txtPhone.Text = existing.Phone;
                _txtEmail.Text = existing.Email;
                _txtLicense.Text = existing.LicenseNumber;
            }
        }

        private void OnSave(object sender, EventArgs e)
        {
            try
            {
                Result = new Customer
                {
                    Id = _editId,
                    FullName = _txtName.Text,
                    NationalId = _txtTc.Text,
                    Phone = _txtPhone.Text,
                    Email = _txtEmail.Text,
                    LicenseNumber = _txtLicense.Text
                };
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
