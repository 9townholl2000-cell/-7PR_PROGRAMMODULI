using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Sherov_CulturalCenterAuth_6.Models;
using Sherov_CulturalCenterAuth_6.Services;

namespace Sherov_CulturalCenterAuth_6.Pages
{
    public partial class AuthoPage : Page
    {
        private bool _isCaptchaRequired;

        public AuthoPage()
        {
            InitializeComponent();
            ResetFormState();
        }

        private void btnGuestLoginClick(object sender, RoutedEventArgs e)
        {
            ResetFormState();
            NavigationService.Navigate(new ClientPage(null, "Guest"));
        }

        private void btnLoginClick(object sender, RoutedEventArgs e)
        {
            string enteredLogin = tbLogin.Text.Trim();
            string enteredPassword = pbPassword.Password;

            if (string.IsNullOrEmpty(enteredLogin) || string.IsNullOrEmpty(enteredPassword))
            {
                MessageBox.Show(
                    "Введите логин и пароль.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                ActivateCaptcha();
                return;
            }

            if (_isCaptchaRequired && tbCaptchaInput.Text.Trim() != tblCaptchaCode.Text)
            {
                MessageBox.Show(
                    "Капча введена неверно. Попробуйте снова.",
                    "Ошибка проверки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                pbPassword.Clear();
                tbCaptchaInput.Clear();
                GenerateNewCaptcha();
                return;
            }

            string passwordHash = PasswordHashService.ComputeSha256Hash(enteredPassword);
            var dbContext = DatabaseContextService.GetContext();

            Users foundUser = dbContext.Users.FirstOrDefault(
                u => u.LoginName == enteredLogin && u.PasswordHash == passwordHash);

            if (foundUser == null)
            {
                MessageBox.Show(
                    "Неверный логин или пароль.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                pbPassword.Clear();
                tbCaptchaInput.Clear();
                ActivateCaptcha();
                return;
            }

            if (!foundUser.IsActive)
            {
                MessageBox.Show(
                    "Учётная запись заблокирована.",
                    "Доступ запрещён",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                ResetFormState();
                return;
            }

            string roleName = foundUser.Roles != null
                ? foundUser.Roles.RoleName
                : "Client";

            MessageBox.Show(
                $"Вы вошли под ролью: {roleName}",
                "Успешный вход",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            ResetFormState();
            NavigateByRole(roleName, foundUser);
        }

        private void ActivateCaptcha()
        {
            _isCaptchaRequired = true;
            tblCaptchaLabel.Visibility = Visibility.Visible;
            tblCaptchaCode.Visibility = Visibility.Visible;
            tbCaptchaInput.Visibility = Visibility.Visible;
            GenerateNewCaptcha();
        }

        private void GenerateNewCaptcha()
        {
            tblCaptchaCode.Text = CaptchaService.GenerateCaptchaCode(6);
        }

        private void ResetFormState()
        {
            _isCaptchaRequired = false;
            tbLogin.Clear();
            pbPassword.Clear();
            tbCaptchaInput.Clear();
            tblCaptchaCode.Text = string.Empty;

            tblCaptchaLabel.Visibility = Visibility.Collapsed;
            tblCaptchaCode.Visibility = Visibility.Collapsed;
            tbCaptchaInput.Visibility = Visibility.Collapsed;
        }

        private void NavigateByRole(string roleName, Users currentUser)
        {
            switch (roleName)
            {
                case "Admin":
                    NavigationService.Navigate(new AdminPage(currentUser, roleName));
                    break;
                case "Client":
                    NavigationService.Navigate(new ClientPage(currentUser, roleName));
                    break;
                default:
                    NavigationService.Navigate(new ClientPage(currentUser, roleName));
                    break;
            }
        }
    }
}