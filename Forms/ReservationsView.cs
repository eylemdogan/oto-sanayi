using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using vrCar.Data;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Rezervasyon oluşturma + listeleme. Fiyat polimorfik CalculatePrice ile hesaplanır.</summary>
    public class ReservationsView : UserControl, IRefreshable
    {
        private readonly CarRepository _carRepo = new();
        private readonly CustomerRepository _custRepo = new();
        private readonly ReservationRepository _resRepo = new();

        private readonly ComboBox _cboCar = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        private readonly ComboBox _cboCustomer = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        private readonly DateTimePicker _dtStart = new() { Format = DateTimePickerFormat.Short, Width = 110 };
        private readonly DateTimePicker _dtEnd = new() { Format = DateTimePickerFormat.Short, Width = 110 };
        private readonly Label _lblPrice = new() { Text = "Tutar: -", AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold), ForeColor = UiHelpers.Accent, Padding = new Padding(8, 8, 8, 0) };
        private readonly DataGridView _grid = new();

        private List<Car> _availableCars = new();
        private List<Customer> _customers = new();

        /// <summary>Rezervasyon kaydedildiğinde (araç durumu değişince) tetiklenir.</summary>
        public event Action DataChanged;

        public ReservationsView()
        {
            BuildUi();
            ReloadData();
        }

        private void BuildUi()
        {
            _dtEnd.Value = DateTime.Today.AddDays(3);

            var btnCalc = UiHelpers.SecondaryButton("Hesapla");
            var btnReserve = UiHelpers.PrimaryButton("Rezervasyon Yap");
            var btnCancel = UiHelpers.DangerButton("Seçili Rez. İptal");
            var btnRefresh = UiHelpers.SecondaryButton("Yenile");

            btnCalc.Click += (s, e) => Calculate();
            btnReserve.Click += (s, e) => Reserve();
            btnCancel.Click += (s, e) => CancelSelected();
            btnRefresh.Click += (s, e) => ReloadData();
            _cboCar.SelectedIndexChanged += (s, e) => _lblPrice.Text = "Tutar: -";
            _dtStart.ValueChanged += (s, e) => _lblPrice.Text = "Tutar: -";
            _dtEnd.ValueChanged += (s, e) => _lblPrice.Text = "Tutar: -";

            var form = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 110, Padding = new Padding(10, 10, 10, 10), WrapContents = true };
            UiHelpers.StyleToolbar(form);
            form.Controls.Add(new Label { Text = "Araç:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            form.Controls.Add(_cboCar);
            form.Controls.Add(new Label { Text = "Müşteri:", AutoSize = true, Padding = new Padding(8, 6, 0, 0) });
            form.Controls.Add(_cboCustomer);
            form.Controls.Add(new Label { Text = "Başlangıç:", AutoSize = true, Padding = new Padding(8, 6, 0, 0) });
            form.Controls.Add(_dtStart);
            form.Controls.Add(new Label { Text = "Bitiş:", AutoSize = true, Padding = new Padding(8, 6, 0, 0) });
            form.Controls.Add(_dtEnd);
            form.Controls.Add(btnCalc);
            form.Controls.Add(_lblPrice);
            form.Controls.Add(btnReserve);
            form.Controls.Add(btnCancel);
            form.Controls.Add(btnRefresh);

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UiHelpers.StyleGrid(_grid);

            Controls.Add(_grid);
            Controls.Add(form);
        }

        public void ReloadData()
        {
            // Açılır listeler
            _availableCars = _carRepo.GetAll(onlyAvailable: true);
            _customers = _custRepo.GetAll();

            _cboCar.DataSource = null;
            _cboCar.DataSource = _availableCars
                .Select(c => new ComboItem(c.Id, $"{c} — {c.Type} — ₺{c.DailyRate}/gün")).ToList();
            _cboCar.DisplayMember = nameof(ComboItem.Text);
            _cboCar.ValueMember = nameof(ComboItem.Id);

            _cboCustomer.DataSource = null;
            _cboCustomer.DataSource = _customers
                .Select(c => new ComboItem(c.Id, c.FullName)).ToList();
            _cboCustomer.DisplayMember = nameof(ComboItem.Text);
            _cboCustomer.ValueMember = nameof(ComboItem.Id);

            _lblPrice.Text = "Tutar: -";

            // Liste
            var all = _resRepo.GetAll();
            _grid.DataSource = all.Select(r => new
            {
                r.Id,
                Araç = r.CarLabel,
                Müşteri = r.CustomerLabel,
                Başlangıç = r.StartDate.ToString("dd.MM.yyyy"),
                Bitiş = r.EndDate.ToString("dd.MM.yyyy"),
                Gün = r.TotalDays,
                Tutar = r.TotalPrice,
                Durum = r.Status.ToString()
            }).ToList();
        }

        private Car SelectedCar()
        {
            if (_cboCar.SelectedValue is not int id) return null;
            return _availableCars.FirstOrDefault(c => c.Id == id);
        }

        private Reservation BuildDraft()
        {
            var car = SelectedCar();
            if (car == null) { Info("Lütfen müsait bir araç seçin."); return null; }
            if (_cboCustomer.SelectedValue is not int custId) { Info("Lütfen müşteri seçin."); return null; }
            if (_dtEnd.Value.Date <= _dtStart.Value.Date) { Info("Bitiş tarihi başlangıçtan sonra olmalı."); return null; }

            var res = new Reservation
            {
                CarId = car.Id,
                CustomerId = custId,
                StartDate = _dtStart.Value.Date,
                EndDate = _dtEnd.Value.Date,
                Status = ReservationStatus.Active
            };
            res.ApplyPrice(car); // POLİMORFİZM: araç tipine göre fiyat
            return res;
        }

        private void Calculate()
        {
            var draft = BuildDraft();
            if (draft == null) return;
            _lblPrice.Text = $"Tutar: ₺{draft.TotalPrice:N2}  ({draft.TotalDays} gün)";
        }

        private void Reserve()
        {
            var draft = BuildDraft();
            if (draft == null) return;
            try
            {
                _resRepo.Insert(draft);
                _carRepo.UpdateStatus(draft.CarId, CarStatus.Rented); // araç artık kirada
                Info($"Rezervasyon oluşturuldu. Tutar: ₺{draft.TotalPrice:N2}");
                ReloadData();
                DataChanged?.Invoke();
            }
            catch (Exception ex) { Error(ex); }
        }

        private void CancelSelected()
        {
            if (_grid.CurrentRow == null) { Info("Lütfen bir rezervasyon seçin."); return; }
            int id = (int)_grid.CurrentRow.Cells["Id"].Value;
            string durum = _grid.CurrentRow.Cells["Durum"].Value?.ToString();
            if (durum != ReservationStatus.Active.ToString())
            {
                Info("Sadece aktif rezervasyonlar iptal edilebilir.");
                return;
            }
            if (MessageBox.Show("Rezervasyon iptal edilsin mi? Araç tekrar müsait olacak.", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var res = _resRepo.GetAll().FirstOrDefault(r => r.Id == id);
            try
            {
                _resRepo.UpdateStatus(id, ReservationStatus.Cancelled);
                if (res != null) _carRepo.UpdateStatus(res.CarId, CarStatus.Available);
                ReloadData();
                DataChanged?.Invoke();
            }
            catch (Exception ex) { Error(ex); }
        }

        private static void Info(string m) => MessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void Error(Exception ex) => MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private record ComboItem(int Id, string Text);
    }
}
