using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class Register : Page
    {
        public Register()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            using (var context = new MedicalInsuranceEntities())
            {
                var roles = context.UserRoles
                    .Where(r => r.RoleID == 2 || r.RoleID == 3)
                    .ToList();
                cmbRole.ItemsSource = roles;
                cmbRole.SelectedValue = 3;
            }
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = pswPassword.Password;
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string middleName = txtMiddleName.Text.Trim();
            var selectedRole = cmbRole.SelectedItem as UserRoles;

            // 🔹 Валидация
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните email и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("Фамилия и Имя обязательны.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedRole == null)
            {
                MessageBox.Show("Выберите роль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new MedicalInsuranceEntities())
                {
                    if (context.Users.Any(u => u.Email == email))
                    {
                        MessageBox.Show("Пользователь с таким email уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    string hashedPassword = PasswordHasher.HashPassword(password);
                    var user = new Users
                    {
                        Email = email,
                        PasswordHash = hashedPassword,
                        RoleID = selectedRole.RoleID,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    context.Users.Add(user);
                    context.SaveChanges(); // ← Получаем UserID

                    // Сохраняем ФИО в зависимости от роли
                    if (selectedRole.RoleID == 2)
                    {
                        // Инспектор — только ФИО
                        var inspector = new Inspectors
                        {
                            UserID = user.UserID,
                            LastName = lastName,
                            FirstName = firstName,
                            MiddleName = middleName
                        };
                        context.Inspectors.Add(inspector);
                    }
                    else if (selectedRole.RoleID == 3)
                    {
                        // Клиент — ФИО + дата + паспорт
                        var client = new Clients
                        {
                            UserID = user.UserID,
                            LastName = lastName,
                            FirstName = firstName,
                            MiddleName = middleName,
                            BirthDate = DateTime.Now.AddYears(-25), 
                            PassportSeries = "0000",               
                            PassportNumber = "000000"
                        };
                        context.Clients.Add(client);
                    }

                    context.SaveChanges();

                    MessageBox.Show(
                        $"Регистрация успешна!\nФИО: {lastName} {firstName} {middleName}\nРоль: {selectedRole.RoleName}",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    NavigationService?.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при регистрации:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}