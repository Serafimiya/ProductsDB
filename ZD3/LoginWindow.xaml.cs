using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using ZD3.ModelsDB;

namespace ZD3.Views
{
    public partial class LoginWindow : Window
    {
        private DishesContext _context;
        private int _failedAttempts = 0;
        private string _currentCaptcha;
        private DispatcherTimer _blockTimer;
        private int _blockSeconds = 10;

        private const int AttemptsBeforeCaptcha = 3;

        public LoginWindow()
        {
            InitializeComponent();
            _context = new DishesContext();
            captchaPanel.Visibility = Visibility.Collapsed;
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtError.Text = "Введите логин и пароль";
                return;
            }

            var user = _context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                _failedAttempts = 0;

                // Сохраняем данные пользователя в Data
                Data.CurrentUser = user;
                Data.IsGuest = false;

                string roleName = _context.Roles.FirstOrDefault(r => r.Idrole == user.Idrole)?.NameRole ?? "Пользователь";

                MainWindow mainWindow = new MainWindow(user, roleName, false);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                _failedAttempts++;
                txtError.Text = "Неверный логин или пароль";
                if (_failedAttempts >= 2) ShowCaptcha();
            }
        }

        private void ShowCaptcha()
        {
            captchaPanel.Visibility = Visibility.Visible;
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            _currentCaptcha = CaptchaGenerator.Generate(4);
            txtCaptcha.Text = _currentCaptcha;

            // Визуальный шум
            txtCaptcha.RenderTransform = new RotateTransform(new Random().Next(-15, 15));
        }

        private void btnLoginWithCaptcha_Click(object sender, RoutedEventArgs e)
        {
            string input = txtCaptchaInput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                txtError.Text = "Введите символы капчи";
                return;
            }

            if (!input.Equals(_currentCaptcha, StringComparison.OrdinalIgnoreCase))
            {
                txtError.Text = "Неверная капча";
                GenerateCaptcha();
                txtCaptchaInput.Clear();
                BlockLogin();
                return;
            }

            // Сброс капчи и повторная проверка
            _failedAttempts = 0;
            captchaPanel.Visibility = Visibility.Collapsed;
            btnLogin_Click(sender, e);
        }

        private void BlockLogin()
        {
            if (_blockTimer != null && _blockTimer.IsEnabled) return;

            btnLogin.IsEnabled = false;
            btnLoginWithCaptcha.IsEnabled = false;
            _blockSeconds = 10;

            _blockTimer = new DispatcherTimer();
            _blockTimer.Interval = TimeSpan.FromSeconds(1);
            _blockTimer.Tick += (s, e) =>
            {
                _blockSeconds--;
                txtError.Text = $"Попробуйте снова через {_blockSeconds} сек.";

                if (_blockSeconds <= 0)
                {
                    _blockTimer.Stop();
                    btnLogin.IsEnabled = true;
                    btnLoginWithCaptcha.IsEnabled = true;
                    txtError.Text = "";
                }
            };
            _blockTimer.Start();
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Устанавливаем гость
                Data.CurrentUser = null;
                Data.IsGuest = true;

                User guestUser = new User
                {
                    Fio = "Гость",
                    Login = "guest",
                    Idrole = null,
                    IdroleNavigation = null
                };

                MainWindow mainWindow = new MainWindow(guestUser, "Гость", true);
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе гостя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public static class CaptchaGenerator
        {
            private static readonly Random random = new Random();
            private const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            public static string Generate(int length)
            {
                return new string(Enumerable.Repeat(chars, length)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
            }
        }
    }
}