using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using vrCar.Data;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Müşteri listesi ve CRUD işlemleri.</summary>
    public class CustomersView : UserControl, IRefreshable
    {
        private readonly CustomerRepository _repo = new();
        private readonly DataGridView _grid = new();
        private List<Customer> _items = new();

        public CustomersView()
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

            btnAdd.Click += (s, e) => AddItem();
            btnEdit.Click += (s, e) => EditItem();
            btnDelete.Click += (s, e) => DeleteItem();
            btnRefresh.Click += (s, e) => ReloadData();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditItem(); };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(10, 8, 10, 8) };
            UiHelpers.StyleToolbar(bar);
            bar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh });

            Controls.Add(_grid);
            Controls.Add(bar);
        }

        public void ReloadData()
        {
            _items = _repo.GetAll();
            _grid.DataSource = _items.Select(c => new
            {
                c.Id,
                AdSoyad = c.FullName,
                TCNo = c.NationalId,
                Telefon = c.Phone,
                Eposta = c.Email,
                EhliyetNo = c.LicenseNumber
            }).ToList();
        }

        private Customer Selected()
        {
            if (_grid.CurrentRow == null) return null;
            int id = (int)_grid.CurrentRow.Cells["Id"].Value;
            return _items.FirstOrDefault(c => c.Id == id);
        }

        private void AddItem()
        {
            using var dlg = new CustomerEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try { _repo.Insert(dlg.Result); ReloadData(); }
                catch (Exception ex) { Error(ex); }
            }
        }

        private void EditItem()
        {
            var c = Selected();
            if (c == null) { Info("Lütfen bir müşteri seçin."); return; }
            using var dlg = new CustomerEditDialog(c);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try { _repo.Update(dlg.Result); ReloadData(); }
                catch (Exception ex) { Error(ex); }
            }
        }

        private void DeleteItem()
        {
            var c = Selected();
            if (c == null) { Info("Lütfen bir müşteri seçin."); return; }
            if (MessageBox.Show($"{c.FullName} silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { _repo.Delete(c.Id); ReloadData(); }
            catch (Exception ex) { Error(ex); }
        }

        private static void Info(string m) => MessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void Error(Exception ex) => MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
