using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using vrCar.Data;
using vrCar.Models;

namespace vrCar.Forms
{
    /// <summary>Kullanıcı yönetimi (yalnızca yöneticiler için): ekle/sil.</summary>
    public class UsersView : UserControl, IRefreshable
    {
        private readonly UserRepository _repo = new();
        private readonly DataGridView _grid = new();
        private readonly User _currentUser;
        private List<User> _items = new();

        public UsersView(User currentUser)
        {
            _currentUser = currentUser;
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

            var btnAdd = UiHelpers.PrimaryButton("Kullanıcı Ekle");
            var btnDelete = UiHelpers.DangerButton("Sil");
            var btnRefresh = UiHelpers.SecondaryButton("Yenile");

            btnAdd.Click += (s, e) => AddUser();
            btnDelete.Click += (s, e) => DeleteUser();
            btnRefresh.Click += (s, e) => ReloadData();

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(10, 8, 10, 8) };
            UiHelpers.StyleToolbar(bar);
            bar.Controls.AddRange(new Control[] { btnAdd, btnDelete, btnRefresh });

            Controls.Add(_grid);
            Controls.Add(bar);
        }

        public void ReloadData()
        {
            _items = _repo.GetAll();
            _grid.DataSource = _items.Select(u => new
            {
                u.Id,
                KullanıcıAdı = u.Username,
                AdSoyad = u.FullName,
                Rol = u.Role
            }).ToList();
        }

        private User Selected()
        {
            if (_grid.CurrentRow == null) return null;
            int id = (int)_grid.CurrentRow.Cells["Id"].Value;
            return _items.FirstOrDefault(u => u.Id == id);
        }

        private void AddUser()
        {
            using var dlg = new UserEditDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try { _repo.Insert(dlg.Result, dlg.PlainPassword); ReloadData(); }
                catch (Exception ex) { Error(ex); }
            }
        }

        private void DeleteUser()
        {
            var u = Selected();
            if (u == null) { Info("Lütfen bir kullanıcı seçin."); return; }
            if (u.Id == _currentUser.Id) { Info("Oturum açtığınız kullanıcıyı silemezsiniz."); return; }
            if (_items.Count(x => x.IsAdmin) <= 1 && u.IsAdmin)
            {
                Info("Son yönetici hesabı silinemez.");
                return;
            }
            if (MessageBox.Show($"{u.FullName} ({u.Username}) silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { _repo.Delete(u.Id); ReloadData(); }
            catch (Exception ex) { Error(ex); }
        }

        private static void Info(string m) => MessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void Error(Exception ex) => MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
