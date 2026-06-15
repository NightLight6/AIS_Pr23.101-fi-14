using AIS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Drawing;
using System.IO;

namespace AIS
{
    public partial class AdminPage : Page
    {
        private Entities db;

        public AdminPage()
        {
            InitializeComponent();
            db = new Entities();
            LoadData();
        }

        private void LoadData()
        {
            DataGridEmployees.ItemsSource = db.Employees
                .Include("Statuses")
                .Include("Specialties")
                .Include("Roles")
                .OrderBy(e => e.LastName)
                .ToList();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string searchText = TxtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadData();
                return;
            }

            var result = db.Employees
                .Include("Statuses")
                .Include("Specialties")
                .Include("Roles")
                .Where(emp => emp.LastName.ToLower().Contains(searchText) ||
                             emp.FirstName.ToLower().Contains(searchText) ||
                             (emp.MiddleName != null && emp.MiddleName.ToLower().Contains(searchText)))
                .ToList();

            if (result.Count == 0)
            {
                MessageBox.Show("Результаты не найдены.", "Поиск",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }

            DataGridEmployees.ItemsSource = result;
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            LoadData();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editPage = new EmployeeEditPage(null);
            editPage.DataSaved += (s, args) => LoadData();
            NavigationService.Navigate(editPage);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridEmployees.SelectedItem is Employees selectedEmployee)
            {
                var editPage = new EmployeeEditPage(selectedEmployee);
                editPage.DataSaved += (s, args) => LoadData();
                NavigationService.Navigate(editPage);
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для редактирования.",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridEmployees.SelectedItem is Employees selectedEmployee)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить сотрудника {selectedEmployee.LastName} {selectedEmployee.FirstName}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.Employees.Remove(selectedEmployee);
                        db.SaveChanges();
                        LoadData();
                        MessageBox.Show("Сотрудник успешно удален.", "Удаление",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления.",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var employees = DataGridEmployees.ItemsSource as List<Employees>;
                if (employees == null || employees.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта.", "Экспорт",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                StringBuilder csv = new StringBuilder();

                csv.AppendLine("ID;Фамилия;Имя;Отчество;Email;Статус;Специальность;Роль");

                foreach (var emp in employees)
                {
                    csv.AppendLine($"{emp.EmployeeID};" +
                                  $"{emp.LastName};" +
                                  $"{emp.FirstName};" +
                                  $"{emp.MiddleName ?? ""};" +
                                  $"{emp.Email};" +
                                  $"{emp.Statuses?.StatusName ?? ""};" +
                                  $"{emp.Specialties?.SpecialtyName ?? ""};" +
                                  $"{emp.Roles?.RoleName ?? ""}");
                }

                string fileName = $"Сотрудники_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                string filePath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    fileName);

                File.WriteAllText(filePath, csv.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show($"Файл сохранён:\n{filePath}", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            db?.Dispose();
        }
    }
}
