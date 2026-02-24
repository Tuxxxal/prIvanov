using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class Autho : Page
    {
        private string _currentCaptcha = "";
        private int _failedAttempts = 0;
        private bool _isLocked = false;
        private DispatcherTimer _lockTimer;
        private int _remainingSeconds = 0;

        public Autho()
        {
            InitializeComponent();
            regPanel.Visibility = Visibility.Collapsed;
            tblCaptcha.Visibility = Visibility.Collapsed;
            tbCaptcha.Visibility = Visibility.Collapsed;
            txtBlockTimer.Visibility = Visibility.Collapsed;

            _lockTimer = new DispatcherTimer();
            _lockTimer.Interval = TimeSpan.FromSeconds(1);
            _lockTimer.Tick += OnTimerTick;
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (_isLocked)
            {
                MessageBox.Show("Окно заблокировано. Подождите.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка капчи, если она видна
            if (tblCaptcha.Visibility == Visibility.Visible)
            {
                if (string.IsNullOrWhiteSpace(tbCaptcha.Text))
                {
                    MessageBox.Show("Введите капчу.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    HandleFailedAttempt();
                    return;
                }

                if (!tbCaptcha.Text.Equals(_currentCaptcha, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Неверная капча.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    GenerateCaptcha();
                    HandleFailedAttempt();
                    return;
                }

                // Капча верна — скрываем
                tblCaptcha.Visibility = Visibility.Collapsed;
                tbCaptcha.Visibility = Visibility.Collapsed;
            }

            string email = txtbLogin.Text.Trim();
            string password = pswbPassword.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                HandleFailedAttempt();
                return;
            }

            try
            {
                using (var context = new MedicalInsuranceEntities())
                {
                    var user = context.Users.FirstOrDefault(u => u.Email == email);
                    if (user == null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
                    {
                        HandleFailedAttempt();
                        return;
                    }

                    if (!user.IsActive)
                    {
                        HandleFailedAttempt();
                        return;
                    }

                    // ПРОВЕРКА РАБОЧЕГО ВРЕМЕНИ (10:00–19:00)
                    if (!IsWorkTime())
                    {
                        MessageBox.Show(
                            "Доступ к системе возможен только в рабочее время:\n" +
                            "• Утро: 10:00–12:00\n" +
                            "• День: 12:01–17:00\n" +
                            "• Вечер: 17:01–19:00",
                            "Доступ запрещён",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning
                        );
                        return;
                    }

                    // УСПЕШНЫЙ ВХОД
                    _failedAttempts = 0;

                    //Получаем ФИО из профиля (Clients или Inspectors)
                    string fullName = GetFullName(user.UserID, context);

                    // Приветствие по времени суток
                    string greeting = GetGreetingMessage();

                    // Формируем сообщение
                    string message = $"{greeting}\n{fullName}\nВы вошли как: {(user.RoleID == 2 ? "Инспектор" : user.RoleID == 3 ? "Клиент" : "Пользователь")}";

                    MessageBox.Show(message, "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);

                    // ПЕРЕХОД ПО РОЛИ
                    if (user.RoleID == 2) // Инспектор → админка
                    {
                        NavigationService?.Navigate(new WpfApp1.Pages.Admin.AdminStaffList());
                    }
                    else // Клиент или другие → страница клиента
                    {
                        NavigationService?.Navigate(new Client());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                HandleFailedAttempt();
            }
        }

        private void HandleFailedAttempt()
        {
            _failedAttempts++;
            if (_failedAttempts >= 3)
            {
                LockUI();
            }
            else
            {
                // Показываем капчу после первой ошибки
                if (tblCaptcha.Visibility == Visibility.Collapsed)
                {
                    GenerateCaptcha();
                }
            }
        }

        private void GenerateCaptcha()
        {
            _currentCaptcha = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = _currentCaptcha;
            tblCaptcha.TextDecorations = System.Windows.TextDecorations.Strikethrough;
            tblCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Text = "";
        }

        private void LockUI()
        {
            _isLocked = true;
            _remainingSeconds = 10;

            // Блокируем ВСЕ элементы ввода и кнопки
            txtbLogin.IsEnabled = false;
            pswbPassword.IsEnabled = false;
            tbCaptcha.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnEnterGuests.IsEnabled = false;
            btnRegister.IsEnabled = false;

            // Показываем таймер
            txtBlockTimer.Visibility = Visibility.Visible;
            txtBlockTimer.Text = $"Ожидание: {_remainingSeconds} сек.";
            _lockTimer.Start();
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            _remainingSeconds--;
            txtBlockTimer.Text = $"Ожидание: {_remainingSeconds} сек.";

            if (_remainingSeconds <= 0)
            {
                _lockTimer.Stop();
                _isLocked = false;
                _failedAttempts = 0;

                // Разблокируем всё
                txtbLogin.IsEnabled = true;
                pswbPassword.IsEnabled = true;
                tbCaptcha.IsEnabled = true;
                btnEnter.IsEnabled = true;
                btnEnterGuests.IsEnabled = true;
                btnRegister.IsEnabled = true;

                // Скрываем капчу и таймер
                tblCaptcha.Visibility = Visibility.Collapsed;
                tbCaptcha.Visibility = Visibility.Collapsed;
                txtBlockTimer.Visibility = Visibility.Collapsed;

                MessageBox.Show("Блокировка снята. Можете попробовать снова.", "Инфо", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Кнопки — с проверкой блокировки
        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            if (!_isLocked)
                NavigationService?.Navigate(new Client());
        }
        // Метод для определения приветствия по времени суток
        private string GetGreetingMessage()
        {
            int hour = DateTime.Now.Hour;
            if (hour >= 5 && hour < 12)
                return "Доброе утро!";
            else if (hour >= 12 && hour < 17)
                return "Добрый день!";
            else if (hour >= 17 && hour < 20)
                return "Добрый вечер!";
            else
                return "Здравствуйте!";
        }

        private bool IsWorkTime()
        {
            DateTime now = DateTime.Now;
            TimeSpan currentTime = now.TimeOfDay;

            TimeSpan startMorning = new TimeSpan(10, 0, 0);
            TimeSpan endMorning = new TimeSpan(12, 0, 0);
            TimeSpan startDay = new TimeSpan(12, 1, 0);
            TimeSpan endDay = new TimeSpan(17, 0, 0);
            TimeSpan startEvening = new TimeSpan(17, 1, 0);
            TimeSpan endEvening = new TimeSpan(19, 0, 0);

            return (currentTime >= startMorning && currentTime <= endMorning) ||
                   (currentTime >= startDay && currentTime <= endDay) ||
                   (currentTime >= startEvening && currentTime <= endEvening);
        }

        private string GetFullName(int userId, MedicalInsuranceEntities context)
        {
            // Проверяем, есть ли профиль Инспектора
            var inspector = context.Inspectors.FirstOrDefault(i => i.UserID == userId);
            if (inspector != null)
                return $"{inspector.LastName} {inspector.FirstName} {inspector.MiddleName}";

            // Проверяем, есть ли профиль Клиента
            var client = context.Clients.FirstOrDefault(c => c.UserID == userId);
            if (client != null)
                return $"{client.LastName} {client.FirstName} {client.MiddleName}";

            // Если нет ни того, ни другого — возвращаем Email или "Пользователь"
            return $"Пользователь ({userId})";
        }


        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (!_isLocked)
                NavigationService?.Navigate(new Register());
        }

        // Старая логика регистрации
        private void btnConfirmRegister_Click(object sender, RoutedEventArgs e)
        {
            if (_isLocked) return;

            string email = txtbLogin.Text.Trim();
            string password = pswbPassword.Password;
            var selectedRole = cmbRole.SelectedItem as UserRoles;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните email и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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

                    string hash = PasswordHasher.HashPassword(password);
                    var user = new Users
                    {
                        Email = email,
                        PasswordHash = hash,
                        RoleID = selectedRole.RoleID,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    context.Users.Add(user);
                    context.SaveChanges();

                    if (selectedRole.RoleID == 2)
                    {
                        context.Inspectors.Add(new Inspectors { UserID = user.UserID, LastName = "Инспектор", FirstName = "Инспекторович", MiddleName = "Инспекторов" });
                    }
                    else if (selectedRole.RoleID == 3)
                    {
                        context.Clients.Add(new Clients
                        {
                            UserID = user.UserID,
                            LastName = "Клиент",
                            FirstName = "Клиентович",
                            MiddleName = "Клиентов",
                            BirthDate = DateTime.Now.AddYears(-25),
                            PassportSeries = "0000",
                            PassportNumber = "000000"
                        });
                    }

                    context.SaveChanges();
                    MessageBox.Show($"Регистрация успешна!\nРоль: {selectedRole.RoleName}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    regPanel.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}