using System;
using System.Drawing;
using System.Windows.Forms;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Araç ekleme/güncelleme penceresi. Tip seçimine göre ek alan gösterir.</summary>
    public class CarEditDialog : Form
    {
        private readonly ComboBox _cboType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox _txtBrand = new();
        private readonly TextBox _txtModel = new();
        private readonly NumericUpDown _numYear = new() { Minimum = 1990, Maximum = DateTime.Now.Year + 1, Value = DateTime.Now.Year };
        private readonly TextBox _txtPlate = new();
        private readonly NumericUpDown _numRate = new() { Minimum = 1, Maximum = 100000, DecimalPlaces = 0, Increment = 50, Value = 1000 };
        private readonly ComboBox _cboStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };

        // Tip-özel alanlar
        private readonly NumericUpDown _numSeat = new() { Minimum = 2, Maximum = 9, Value = 5 };
        private readonly CheckBox _chkFwd = new() { Text = "4x4 (Dört çeker)" };
        private readonly NumericUpDown _numCargo = new() { Minimum = 0, Maximum = 50, DecimalPlaces = 1, Increment = 0.5M, Value = 3 };
        private readonly Label _lblSeat = new() { Text = "Koltuk Sayısı:" };
        private readonly Label _lblCargo = new() { Text = "Yük Kapasitesi (ton):" };

        public Car Result { get; private set; }

        private readonly bool _isEdit;
        private readonly int _editId;

        public CarEditDialog(Car existing = null)
        {
            _isEdit = existing != null;
            _editId = existing?.Id ?? 0;

            Text = _isEdit ? "Araç Güncelle" : "Yeni Araç";
            Width = 520;
            Height = 480;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = UiHelpers.BaseFont;

            _cboType.Items.AddRange(new object[] { "Sedan", "SUV", "Truck" });
            _cboStatus.Items.AddRange(new object[] { "Available", "Rented", "Maintenance" });
            _cboStatus.SelectedIndex = 0;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                Padding = new Padding(12),
                AutoSize = true,
                ColumnStyles = { new ColumnStyle(SizeType.Absolute, 160), new ColumnStyle(SizeType.Percent, 100) }
            };

            void Row(string label, Control c)
            {
                c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                c.Width = 300;
                layout.Controls.Add(new Label { Text = label, Anchor = AnchorStyles.Left, AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
                layout.Controls.Add(c);
            }

            Row("Araç Tipi:", _cboType);
            Row("Marka:", _txtBrand);
            Row("Model:", _txtModel);
            Row("Model Yılı:", _numYear);
            Row("Plaka:", _txtPlate);
            Row("Günlük Ücret (₺):", _numRate);
            Row("Durum:", _cboStatus);
            // Tip-özel satırlar
            _lblSeat.Anchor = AnchorStyles.Left; _lblSeat.AutoSize = true;
            layout.Controls.Add(_lblSeat); layout.Controls.Add(_numSeat);
            layout.Controls.Add(new Label()); layout.Controls.Add(_chkFwd);
            _lblCargo.Anchor = AnchorStyles.Left; _lblCargo.AutoSize = true;
            layout.Controls.Add(_lblCargo); layout.Controls.Add(_numCargo);

            var btnSave = UiHelpers.PrimaryButton("Kaydet");
            btnSave.DialogResult = DialogResult.None;
            var btnCancel = UiHelpers.SecondaryButton("İptal");
            btnCancel.DialogResult = DialogResult.Cancel;
            btnSave.Click += OnSave;

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12),
                Height = 64,
                BackColor = UiHelpers.PanelBg
            };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnSave);

            Controls.Add(layout);
            Controls.Add(buttons);
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            _cboType.SelectedIndexChanged += (s, e) => UpdateTypeFields();

            if (_isEdit) LoadExisting(existing);
            else _cboType.SelectedIndex = 0;
            UpdateTypeFields();
        }

        private void LoadExisting(Car c)
        {
            _cboType.SelectedItem = c.Type.ToString();
            _cboType.Enabled = false; // tip değişimi düzenlemede kapalı
            _txtBrand.Text = c.Brand;
            _txtModel.Text = c.Model;
            _numYear.Value = c.ModelYear;
            _txtPlate.Text = c.PlateNumber;
            _numRate.Value = c.DailyRate;
            _cboStatus.SelectedItem = c.Status.ToString();
            switch (c)
            {
                case Sedan s: _numSeat.Value = s.SeatCount; break;
                case SUV u: _chkFwd.Checked = u.HasFourWheelDrive; break;
                case Truck t: _numCargo.Value = t.CargoCapacity; break;
            }
        }

        private void UpdateTypeFields()
        {
            string type = _cboType.SelectedItem?.ToString() ?? "Sedan";
            bool isSedan = type == "Sedan", isSuv = type == "SUV", isTruck = type == "Truck";
            _lblSeat.Visible = _numSeat.Visible = isSedan;
            _chkFwd.Visible = isSuv;
            _lblCargo.Visible = _numCargo.Visible = isTruck;
        }

        private void OnSave(object sender, EventArgs e)
        {
            try
            {
                string type = _cboType.SelectedItem.ToString();
                Car car = type switch
                {
                    "Sedan" => new Sedan { SeatCount = (int)_numSeat.Value },
                    "SUV" => new SUV { HasFourWheelDrive = _chkFwd.Checked },
                    "Truck" => new Truck { CargoCapacity = _numCargo.Value },
                    _ => throw new InvalidOperationException()
                };

                car.Id = _editId;
                car.Brand = _txtBrand.Text;            // property set'leri doğrulama yapar (encapsulation)
                car.Model = _txtModel.Text;
                car.ModelYear = (int)_numYear.Value;
                car.PlateNumber = _txtPlate.Text;
                car.DailyRate = _numRate.Value;
                car.Status = Enum.Parse<CarStatus>(_cboStatus.SelectedItem.ToString());

                Result = car;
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
