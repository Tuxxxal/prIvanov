// Pages/Admin/AdminStaffList.xaml.cs
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages.Admin
{
    public partial class AdminStaffList : Page
    {
        private MedicalInsuranceEntities _context;

        public AdminStaffList()
        {
            InitializeComponent();
            _context = new MedicalInsuranceEntities(); 
            LoadUsers(); 
        }

        private void LoadUsers(int? roleId = null, string search = "")
        {
            if (_context == null)
                _context = new MedicalInsuranceEntities();

            string searchLower = search?.ToLower() ?? "";

            var users = _context.Users
                .Where(u => roleId == null || u.RoleID == roleId)
                .ToList()
                .Select(u => new
                {
                    UserID = u.UserID,
                    Email = u.Email,
                    RoleName = u.RoleID == 2 ? "Инспектор" :
                               u.RoleID == 3 ? "Клиент" : "—",
                    FullName = GetFullName(u.UserID, u.RoleID)
                })
                .Where(u => string.IsNullOrEmpty(search) ||
                           u.FullName.ToLower().Contains(searchLower) ||
                           u.Email.ToLower().Contains(searchLower))
                .ToList();

            if (dgUsers != null)
                dgUsers.ItemsSource = users;
            else
                MessageBox.Show("Ошибка: DataGrid 'dgUsers' не найден. Проверьте XAML.");
        }

        private string GetFullName(int userId, int roleId)
        {
            if (roleId == 2)
            {
                var i = _context.Inspectors.FirstOrDefault(x => x.UserID == userId);
                return i != null ? $"{i.LastName} {i.FirstName} {i.MiddleName}" : "—";
            }
            else if (roleId == 3)
            {
                var c = _context.Clients.FirstOrDefault(x => x.UserID == userId);
                return c != null ? $"{c.LastName} {c.FirstName} {c.MiddleName}" : "—";
            }
            return "—";
        }

        // === ФИЛЬТР ПО РОЛИ ===
        private void cmbRoleFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbRoleFilter.SelectedIndex < 0) return;

            int? filter;
            if (cmbRoleFilter.SelectedIndex == 1)
                filter = 3;
            else if (cmbRoleFilter.SelectedIndex == 2)
                filter = 2;
            else
                filter = null;

            string searchText = txtSearch?.Text?.Trim() ?? "";
            LoadUsers(filter, searchText);
        }

        // === ПОИСК ===
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            int? currentFilter;
            if (cmbRoleFilter.SelectedIndex == 1)
                currentFilter = 3;
            else if (cmbRoleFilter.SelectedIndex == 2)
                currentFilter = 2;
            else
                currentFilter = null;

            string searchText = txtSearch?.Text?.Trim() ?? "";
            LoadUsers(currentFilter, searchText);
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch?.Text))
                txtSearchHint.Visibility = Visibility.Collapsed;
        }

        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch?.Text))
                txtSearchHint.Visibility = Visibility.Visible;
        }

        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            if (txtSearch != null)
                txtSearch.Clear();

            int? currentFilter;
            if (cmbRoleFilter.SelectedIndex == 1)
                currentFilter = 3;
            else if (cmbRoleFilter.SelectedIndex == 2)
                currentFilter = 2;
            else
                currentFilter = null;

            LoadUsers(currentFilter, "");
        }

        // === НАВИГАЦИЯ ===
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AdminStaffEdit(null));
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            EditSelected();
        }

        private void dgUsers_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            EditSelected();
        }

        private void EditSelected()
        {
            var sel = dgUsers.SelectedItem as dynamic;
            if (sel != null)
            {
                NavigationService?.Navigate(new AdminStaffEdit((int)sel.UserID));
            }
        }

        // === УДАЛЕНИЕ ===
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var sel = dgUsers.SelectedItem as dynamic;
            if (sel == null)
            {
                MessageBox.Show("Выберите пользователя для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить пользователя\n{sel.Email}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var user = _context.Users.Find((int)sel.UserID);
                    if (user != null)
                    {
                        if (user.RoleID == 2)
                            _context.Inspectors.RemoveRange(_context.Inspectors.Where(i => i.UserID == user.UserID));
                        else if (user.RoleID == 3)
                            _context.Clients.RemoveRange(_context.Clients.Where(c => c.UserID == user.UserID));

                        _context.Users.Remove(user);
                        _context.SaveChanges();
                        LoadUsers(GetCurrentFilter(), txtSearch?.Text?.Trim() ?? "");
                        MessageBox.Show("Пользователь удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private int? GetCurrentFilter()
        {
            if (cmbRoleFilter.SelectedIndex == 1)
                return 3;
            else if (cmbRoleFilter.SelectedIndex == 2)
                return 2;
            else
                return null;
        }
    }
}