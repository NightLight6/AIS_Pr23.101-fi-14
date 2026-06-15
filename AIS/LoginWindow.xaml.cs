using AIS;
using AIS.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AIS
{
    public partial class LoginWindow : Window
    {
        private int failedAttempts = 0;
        private string currentCaptcha = "";
        private bool isBlocked = false;
        private Entities db;

        public LoginWindow()
        {
            InitializeComponent();
            db = new Entities();
            GenerateCaptcha();
        }

        private void ChkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            TxtPasswordVisible.Text = TxtPassword.Password;
            TxtPasswordVisible.Visibility = Visibility.Visible;
            TxtPassword.Visibility = Visibility.Collapsed;
        }

        private void ChkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            TxtPassword.Password = TxtPasswordVisible.Text;
            TxtPassword.Visibility = Visibility.Visible;
            TxtPasswordVisible.Visibility = Visibility.Collapsed;
        }

        private void GenerateCaptcha()
        {
            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            currentCaptcha = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            TxtCaptcha.Text = currentCaptcha;
            TxtCaptcha.FontSize = 20 + random.Next(-3, 4);
            TxtCaptcha.RenderTransform = new RotateTransform(random.Next(-15, 15));
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (isBlocked)
            {
                MessageBox.Show("Попытки входа заблокированы на 10 секунд.",
                    "Блокировка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string login = TxtLogin.Text.Trim();
            string password = ChkShowPassword.IsChecked == true
                ? TxtPasswordVisible.Text
                : TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите логин и пароль!");
                return;
            }

            if (failedAttempts >= 1)
            {
                if (TxtCaptchaInput.Text.Trim().ToUpper() != currentCaptcha)
                {
                    ShowError("Неверная CAPTCHA!");
                    isBlocked = true;
                    BtnLogin.IsEnabled = false;
                    await Task.Delay(10000);
                    isBlocked = false;
                    BtnLogin.IsEnabled = true;
                    failedAttempts = 0;
                    PnlCaptcha.Visibility = Visibility.Collapsed;
                    GenerateCaptcha();
                    TxtCaptchaInput.Clear();
                    return;
                }
            }

            var user = db.Employees
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                var mainWindow = new MainWindow();
                mainWindow.InitializeWithUser(user);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                failedAttempts++;

                if (failedAttempts >= 1)
                {
                    ShowError("Неверный логин или пароль!\nВведите CAPTCHA");
                    PnlCaptcha.Visibility = Visibility.Visible;
                    GenerateCaptcha();
                }
                else
                {
                    ShowError("Неверный логин или пароль!");
                }

                TxtPassword.Clear();
                TxtCaptchaInput.Clear();
            }
        }

        private void ShowError(string message)
        {
            TxtErrorMessage.Text = message;
            TxtErrorMessage.Visibility = Visibility.Visible;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            db?.Dispose();
        }
    }
}