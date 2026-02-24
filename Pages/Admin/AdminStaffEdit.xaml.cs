// Pages/Admin/AdminStaffEdit.xaml.cs
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages.Admin
{
    public partial class AdminStaffEdit : Page
    {
        private MedicalInsuranceEntities _context = new MedicalInsuranceEntities();
        private int? _userId = null;
        private Users _user = null;

        public AdminStaffEdit(int? userId)
        {
            InitializeComponent();
            _userId = userId;

            if (_userId.HasValue)
            {
                _user = _context.Users.Find(_userId.Value);
                if (_user != null && _user.RoleID == 2)
                {
                    txtTitle.Text = "Редактирование инспектора";
                    txtEmail.Text = _user.Email;
                    var inspector = _context.Inspectors.FirstOrDefault(i => i.UserID == _userId.Value);
                    if (inspector != null)
                    {
                        txtLastName.Text = inspector.LastName;
                        txtFirstName.Text = inspector.FirstName;
                        txtMiddleName.Text = inspector.MiddleName;
                    }
                    cmbRole.SelectedIndex = 1; // Инспектор
                }
                else if (_user != null && _user.RoleID == 3)
                {
                    txtTitle.Text = "Редактирование клиента";
                    txtEmail.Text = _user.Email;
                    var client = _context.Clients.FirstOrDefault(c => c.UserID == _userId.Value);
                    if (client != null)
                    {
                        txtLastName.Text = client.LastName;
                        txtFirstName.Text = client.FirstName;
                        txtMiddleName.Text = client.MiddleName;
                    }
                    cmbRole.SelectedIndex = 0; // Клиент
                }
                else
                {
                    MessageBox.Show("Пользователь не найден или роль не поддерживается.");
                    NavigationService?.GoBack();
                    return;
                }
            }
            else
            {
                txtTitle.Text = "Добавление нового сотрудника";
                cmbRole.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = pswPassword.Password; // ✅ Теперь работает!
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string middleName = txtMiddleName.Text.Trim();
            int roleId = GetSelectedRoleId(); // ✅ Метод существует!

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Email, Фамилия и Имя обязательны.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_user == null)
                {
                    // Новый пользователь
                    _user = new Users
                    {
                        Email = email,
                        PasswordHash = PasswordHasher.HashPassword(password),
                        RoleID = roleId,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    _context.Users.Add(_user);
                    _context.SaveChanges();

                    SaveProfile(roleId, lastName, firstName, middleName);
                }
                else
                {
                    // Обновление
                    _user.Email = email;
                    if (!string.IsNullOrWhiteSpace(password))
                        _user.PasswordHash = PasswordHasher.HashPassword(password);

                    _user.RoleID = roleId;
                    SaveProfile(roleId, lastName, firstName, middleName);
                }

                _context.SaveChanges();
                MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int GetSelectedRoleId()
        {
            var selectedItem = cmbRole.SelectedItem as ComboBoxItem;
            if (selectedItem?.Tag.ToString() == "2")
                return 2;
            else if (selectedItem?.Tag.ToString() == "3")
                return 3;
            return 3; // По умолчанию — клиент
        }

        private void SaveProfile(int roleId, string lastName, string firstName, string middleName)
        {
            if (roleId == 2)
            {
                var inspector = _context.Inspectors.FirstOrDefault(i => i.UserID == _user.UserID);
                if (inspector == null)
                {
                    _context.Inspectors.Add(new Inspectors
                    {
                        UserID = _user.UserID,
                        LastName = lastName,
                        FirstName = firstName,
                        MiddleName = middleName
                    });
                }
                else
                {
                    inspector.LastName = lastName;
                    inspector.FirstName = firstName;
                    inspector.MiddleName = middleName;
                }
            }
            else if (roleId == 3)
            {
                var client = _context.Clients.FirstOrDefault(c => c.UserID == _user.UserID);
                if (client == null)
                {
                    _context.Clients.Add(new Clients
                    {
                        UserID = _user.UserID,
                        LastName = lastName,
                        FirstName = firstName,
                        MiddleName = middleName,
                        BirthDate = DateTime.Now.AddYears(-25),
                        PassportSeries = "0000",
                        PassportNumber = "000000"
                    });
                }
                else
                {
                    client.LastName = lastName;
                    client.FirstName = firstName;
                    client.MiddleName = middleName;
                }
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}