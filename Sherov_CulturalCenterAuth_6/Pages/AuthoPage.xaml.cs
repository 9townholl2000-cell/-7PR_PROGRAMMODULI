using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Sherov_CulturalCenterAuth_6.Models;
using Sherov_CulturalCenterAuth_6.Properties;
using Sherov_CulturalCenterAuth_6.Services;

namespace Sherov_CulturalCenterAuth_6.Pages
{
    public partial class AuthoPage : Page
    {
        private const int MaxAttempts = 3;
        private const int LockoutSeconds = 30;

        // static: счётчик не сбрасывается при переходе на страницу гостя и обратно
        private static int _failCount;
        private bool _isCaptchaRequired;
        private readonly DispatcherTimer _lockoutTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

        public AuthoPage()
        {
            InitializeComponent();
            _lockoutTimer.Tick += (s, e) => UpdateLockout();
            // Время окончания блокировки хранится в Settings (вариант А), поэтому
            // ни возврат со страницы гостя, ни перезапуск программы не сбрасывают таймер.
            Loaded += (s, e) => UpdateLockout();
            Unloaded += (s, e) => _lockoutTimer.Stop();
        }

        private void btnGuestLoginClick(object sender, RoutedEventArgs e)
        {
            ClearInputs();
            NavigationService.Navigate(new ClientPage(null, "Guest"));
        }

        private void btnRefreshCaptchaClick(object sender, RoutedEventArgs e)
        {
            GenerateNewCaptcha();
        }

        private void cbShowPasswordChanged(object sender, RoutedEventArgs e)
        {
            bool show = cbShowPassword.IsChecked == true;
            if (show)
                tbPasswordVisible.Text = pbPassword.Password;
            else
                pbPassword.Password = tbPasswordVisible.Text;

            tbPasswordVisible.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            pbPassword.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
        }

        private void btnLoginClick(object sender, RoutedEventArgs e)
        {
            string enteredLogin = tbLogin.Text.Trim();
            string enteredPassword = cbShowPassword.IsChecked == true ? tbPasswordVisible.Text : pbPassword.Password;

            if (string.IsNullOrEmpty(enteredLogin) || string.IsNullOrEmpty(enteredPassword))
            {
                RegisterFailure(enteredLogin, "Не введён логин или пароль");
                return;
            }

            if (_isCaptchaRequired && tbCaptchaInput.Text.Trim() != tblCaptchaCode.Text)
            {
                RegisterFailure(enteredLogin, "Капча введена неверно");
                return;
            }

            string passwordHash = PasswordHashService.ComputeSha256Hash(enteredPassword);
            var dbContext = DatabaseContextService.GetContext();

            Users foundUser = dbContext.Users.FirstOrDefault(
                u => u.LoginName == enteredLogin && u.PasswordHash == passwordHash);

            if (foundUser == null)
            {
                RegisterFailure(enteredLogin, "Неверный логин или пароль");
                return;
            }

            if (!foundUser.IsActive)
            {
                LogAttempt(enteredLogin, false, "Учётная запись заблокирована");
                MessageBox.Show("Учётная запись заблокирована.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                ClearInputs();
                return;
            }

            LogAttempt(enteredLogin, true, null);

            string roleName = foundUser.Roles != null ? foundUser.Roles.RoleName : "Client";

            MessageBox.Show($"Вы вошли под ролью: {roleName}", "Успешный вход",
                MessageBoxButton.OK, MessageBoxImage.Information);

            ResetFormState();
            NavigateByRole(roleName, foundUser);
        }

        private void RegisterFailure(string login, string reason)
        {
            LogAttempt(login, false, reason);
            pbPassword.Clear();
            tbPasswordVisible.Clear();
            tbCaptchaInput.Clear();
            ActivateCaptcha();

            if (++_failCount >= MaxAttempts)
            {
                // После блокировки счётчик обнуляется, но CAPTCHA остаётся обязательной.
                _failCount = 0;
                tblAttempts.Visibility = Visibility.Collapsed;
                Settings.Default.LockoutEndTime = DateTime.Now.AddSeconds(LockoutSeconds);
                Settings.Default.Save();
                UpdateLockout();
                return;
            }

            tblAttempts.Text = $"Осталось попыток: {MaxAttempts - _failCount}";
            tblAttempts.Visibility = Visibility.Visible;
            MessageBox.Show(reason + ".", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // Вызывается при загрузке страницы и каждую секунду таймером.
        private void UpdateLockout()
        {
            TimeSpan remaining = Settings.Default.LockoutEndTime - DateTime.Now;
            int secondsLeft = (int)Math.Ceiling(remaining.TotalSeconds);
            bool locked = secondsLeft > 0;

            spForm.IsEnabled = !locked;
            btnLogin.IsEnabled = !locked;
            tblLockout.Visibility = locked ? Visibility.Visible : Visibility.Collapsed;

            if (locked)
            {
                tblLockout.Text = $"Превышено число попыток. Повторный ввод доступен через: {secondsLeft} сек.";
                _lockoutTimer.Start();
            }
            else
            {
                _lockoutTimer.Stop();
            }
        }

        private static void LogAttempt(string login, bool isSuccess, string failReason)
        {
            var dbContext = DatabaseContextService.GetContext();
            dbContext.LoginHistory.Add(new LoginHistory
            {
                UserLogin = login.Length > 60 ? login.Substring(0, 60) : login, // длина столбца nvarchar(60)
                AttemptTime = DateTime.Now,
                IsSuccess = isSuccess,
                FailReason = failReason
            });
            dbContext.SaveChanges();
        }

        private void ActivateCaptcha()
        {
            _isCaptchaRequired = true;
            spCaptcha.Visibility = Visibility.Visible;
            GenerateNewCaptcha();
        }

        private void GenerateNewCaptcha()
        {
            tblCaptchaCode.Text = CaptchaService.GenerateCaptchaCode(6);
        }

        private void ClearInputs()
        {
            tbLogin.Clear();
            pbPassword.Clear();
            tbPasswordVisible.Clear();
            tbCaptchaInput.Clear();
        }

        private void ResetFormState()
        {
            ClearInputs();
            _failCount = 0;
            _isCaptchaRequired = false;
            tblCaptchaCode.Text = string.Empty;
            spCaptcha.Visibility = Visibility.Collapsed;
            tblAttempts.Visibility = Visibility.Collapsed;
        }

        private void NavigateByRole(string roleName, Users currentUser)
        {
            switch (roleName)
            {
                case "Admin":
                    NavigationService.Navigate(new AdminPage(currentUser, roleName));
                    break;
                default:
                    NavigationService.Navigate(new ClientPage(currentUser, roleName));
                    break;
            }
        }
    }
}
