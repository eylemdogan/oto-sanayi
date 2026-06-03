using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using vrCar.Data;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Araç listesi ve CRUD işlemleri.</summary>
    public class CarsView : UserControl, IRefreshable
    {
        private readonly CarRepository _repo = new();
        private readonly DataGridView _grid = new();
        private List<Car> _cars = new();

        public CarsView()
        {
            BuildUi();
            ReloadData();
        }

        private void BuildUi()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UiHelpers.StyleGrid(_grid);

            var btnAdd = UiHelpers.PrimaryButton("Ekle");
            var btnEdit = UiHelpers.SecondaryButton("Güncelle");
            var btnDelete = UiHelpers.DangerButton("Sil");
            var btnRefresh = UiHelpers.SecondaryButton("Yenile");

            btnAdd.Click += (s, e) => AddCar();
            btnEdit.Click += (s, e) => EditCar();
            btnDelete.Click += (s, e) => DeleteCar();
            btnRefresh.Click += (s, e) => ReloadData();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditCar(); };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(10, 8, 10, 8) };
            UiHelpers.StyleToolbar(bar);
            bar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh });

            Controls.Add(_grid);
            Controls.Add(bar);
        }

        public void ReloadData()
        {
            _cars = _repo.GetAll();
            _grid.DataSource = _cars.Select(c => new
            {
                c.Id,
                Tip = c.Type.ToString(),
                c.Brand,
                c.Model,
                Yıl = c.ModelYear,
                Plaka = c.PlateNumber,
                GünlükÜcret = c.DailyRate,
                Örnek3Gün = c.CalculatePrice(3),   // polimorfizmi gösterir
                Durum = c.Status.ToString()
            }).ToList();
        }

        private Car Selected()
        {
            if (_grid.CurrentRow == null) return null;
            int id = (int)_grid.CurrentRow.Cells["Id"].Value;
            return _cars.FirstOrDefault(c => c.Id == id);
        }

        private void AddCar()
        {
            using var dlg = new CarEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try { _repo.Insert(dlg.Result); ReloadData(); }
                catch (Exception ex) { Error(ex); }
            }
        }

        private void EditCar()
        {
            var car = Selected();
            if (car == null) { Info("Lütfen bir araç seçin."); return; }
            using var dlg = new CarEditDialog(car);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try { _repo.Update(dlg.Result); ReloadData(); }
                catch (Exception ex) { Error(ex); }
            }
        }

        private void DeleteCar()
        {
            var car = Selected();
            if (car == null) { Info("Lütfen bir araç seçin."); return; }
            if (MessageBox.Show($"{car} silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { _repo.Delete(car.Id); ReloadData(); }
            catch (Exception ex) { Error(ex); }
        }

        private static void Info(string m) => MessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void Error(Exception ex) => MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
