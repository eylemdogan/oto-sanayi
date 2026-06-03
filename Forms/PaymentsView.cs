using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using vrCar.Data;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Ödeme simülasyonu: aktif rezervasyon seçilir, yöntem belirlenir, ödeme kaydedilir.</summary>
    public class PaymentsView : UserControl, IRefreshable
    {
        private readonly ReservationRepository _resRepo = new();
        private readonly PaymentRepository _payRepo = new();
        private readonly CarRepository _carRepo = new();

        private readonly ComboBox _cboReservation = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 320 };
        private readonly ComboBox _cboMethod = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly Label _lblAmount = new() { Text = "Tutar: -", AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold), ForeColor = UiHelpers.Accent, Padding = new Padding(8, 10, 8, 0) };
        private readonly DataGridView _grid = new();

        private List<Reservation> _activeReservations = new();

        /// <summary>Ödeme alındığında (rezervasyon tamamlandı + araç müsait) tetiklenir.</summary>
        public event Action DataChanged;

        public PaymentsView()
        {
            BuildUi();
            ReloadData();
        }

        private void BuildUi()
        {
            _cboMethod.Items.AddRange(new object[] { "Nakit", "Kredi Kartı" });
            _cboMethod.SelectedIndex = 0;

            var btnPay = UiHelpers.PrimaryButton("Öde");
            var btnRefresh = UiHelpers.SecondaryButton("Yenile");
            btnPay.Click += (s, e) => Pay();
            btnRefresh.Click += (s, e) => ReloadData();
            _cboReservation.SelectedIndexChanged += (s, e) => UpdateAmountLabel();

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(10, 10, 10, 10) };
            UiHelpers.StyleToolbar(bar);
            bar.Controls.Add(new Label { Text = "Rezervasyon:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            bar.Controls.Add(_cboReservation);
            bar.Controls.Add(new Label { Text = "Yöntem:", AutoSize = true, Padding = new Padding(8, 6, 0, 0) });
            bar.Controls.Add(_cboMethod);
            bar.Controls.Add(_lblAmount);
            bar.Controls.Add(btnPay);
            bar.Controls.Add(btnRefresh);

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UiHelpers.StyleGrid(_grid);

            Controls.Add(_grid);
            Controls.Add(bar);
        }

        public void ReloadData()
        {
            // Ödeme bekleyen = Aktif rezervasyonlar
            _activeReservations = _resRepo.GetAll(ReservationStatus.Active);
            _cboReservation.DataSource = null;
            _cboReservation.DataSource = _activeReservations
                .Select(r => new ComboItem(r.Id, $"#{r.Id} - {r.CustomerLabel} - {r.CarLabel} - ₺{r.TotalPrice:N2}"))
                .ToList();
            _cboReservation.DisplayMember = nameof(ComboItem.Text);
            _cboReservation.ValueMember = nameof(ComboItem.Id);
            UpdateAmountLabel();

            // Ödeme geçmişi
            var payments = _payRepo.GetAll();
            _grid.DataSource = payments.Select(p => new
            {
                p.Id,
                Rezervasyon = p.ReservationLabel,
                Tutar = p.Amount,
                Yöntem = p.Method == PaymentMethod.Cash ? "Nakit" : "Kredi Kartı",
                Durum = p.Status == PaymentStatus.Paid ? "Ödendi" : "Beklemede",
                Tarih = p.PaidAt.ToString("dd.MM.yyyy HH:mm")
            }).ToList();
        }

        private Reservation SelectedReservation()
        {
            if (_cboReservation.SelectedValue is not int id) return null;
            return _activeReservations.FirstOrDefault(r => r.Id == id);
        }

        private void UpdateAmountLabel()
        {
            var r = SelectedReservation();
            _lblAmount.Text = r == null ? "Tutar: -" : $"Tutar: ₺{r.TotalPrice:N2}";
        }

        private void Pay()
        {
            var res = SelectedReservation();
            if (res == null) { Info("Ödeme bekleyen bir rezervasyon seçin."); return; }

            var method = _cboMethod.SelectedIndex == 0 ? PaymentMethod.Cash : PaymentMethod.CreditCard;

            if (MessageBox.Show($"₺{res.TotalPrice:N2} tutar {_cboMethod.SelectedItem} ile tahsil edilsin mi?",
                "Ödeme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                // Ödeme kaydı (simülasyon: anında 'Ödendi')
                _payRepo.Insert(new Payment
                {
                    ReservationId = res.Id,
                    Amount = res.TotalPrice,
                    Method = method,
                    Status = PaymentStatus.Paid,
                    PaidAt = DateTime.Now
                });

                // Rezervasyon tamamlandı, araç tekrar müsait
                _resRepo.UpdateStatus(res.Id, ReservationStatus.Completed);
                _carRepo.UpdateStatus(res.CarId, CarStatus.Available);

                Info("Ödeme başarıyla alındı. Rezervasyon tamamlandı.");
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
