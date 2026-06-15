using AIS.Models;
using System;
using System.Windows;

namespace AIS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        public void InitializeWithUser(Employees user)
        {
            TxtUserInfo.Text = $"{user.LastName} {user.FirstName} {user.MiddleName}";
            UpdateGreeting(user);
            NavigateToPage(user.Role);
        }

        private void UpdateGreeting(Employees user)
        {
            var now = DateTime.Now;
            var time = now.Hour + now.Minute / 60.0;
            string greeting;

            if (time >= 8.5 && time < 12.0)
                greeting = "Доброе утро";
            else if (time >= 12.0 && time < 18.0)
                greeting = "Добрый день";
            else if (time >= 18.0 && time < 19.83)
                greeting = "Добрый вечер";
            else
                greeting = "Здравствуйте";

            TxtGreeting.Text = $"{greeting}, {user.FirstName}!";
        }

        private void NavigateToPage(int? roleId)
        {
            switch (roleId)
            {
                case 1:
                    MainFrame.Navigate(new AdminPage());
                    break;
                case 2:
                case 3:
                    MainFrame.Navigate(new StubPage(roleId));
                    break;
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}