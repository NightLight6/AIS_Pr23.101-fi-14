using AIS.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using Path = System.IO.Path;

namespace AIS
{
    public partial class EmployeeEditPage : Page
    {
        private Entities db;
        private Employees currentEmployee;
        private bool isEditMode;

        public event EventHandler DataSaved;

        public EmployeeEditPage(Employees employee)
        {
            InitializeComponent();
            db = new Entities();
            currentEmployee = employee;
            isEditMode = employee != null;

            LoadComboBoxes();

            if (isEditMode)
            {
                TxtTitle.Text = "Редактирование сотрудника";
                FillEmployeeData();
            }
        }

        private void LoadComboBoxes()
        {
            CmbStatus.ItemsSource = db.Statuses.ToList();
            CmbSpecialty.ItemsSource = db.Specialties.ToList();
            CmbRole.ItemsSource = db.Roles.ToList();
        }

        private void FillEmployeeData()
        {
            TxtLastName.Text = currentEmployee.LastName;
            TxtFirstName.Text = currentEmployee.FirstName;
            TxtMiddleName.Text = currentEmployee.MiddleName;
            TxtEmail.Text = currentEmployee.Email;
            CmbStatus.SelectedValue = currentEmployee.StatusID;
            CmbSpecialty.SelectedValue = currentEmployee.SpecialtyID;
            TxtLogin.Text = currentEmployee.Login;
            TxtPhotoPath.Text = currentEmployee.PhotoPath;
            CmbRole.SelectedValue = currentEmployee.Role;
        }

        private void BtnBrowsePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "Выберите фотографию"
            };

            if (dialog.ShowDialog() == true)
            {
                string photosFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos");
                if (!Directory.Exists(photosFolder))
                    Directory.CreateDirectory(photosFolder);

                string fileName = Path.GetFileName(dialog.FileName);
                string newPath = Path.Combine(photosFolder, fileName);
                File.Copy(dialog.FileName, newPath, true);

                TxtPhotoPath.Text = newPath;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtLastName.Text))
            {
                MessageBox.Show("Введите фамилию!", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtFirstName.Text))
            {
                MessageBox.Show("Введите имя!", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                MessageBox.Show("Введите Email!", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtLogin.Text))
            {
                MessageBox.Show("Введите логин!", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!isEditMode && string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (isEditMode)
                {
                    currentEmployee.LastName = TxtLastName.Text.Trim();
                    currentEmployee.FirstName = TxtFirstName.Text.Trim();
                    currentEmployee.MiddleName = TxtMiddleName.Text.Trim();
                    currentEmployee.Email = TxtEmail.Text.Trim();
                    currentEmployee.StatusID = (int?)CmbStatus.SelectedValue;
                    currentEmployee.SpecialtyID = (int?)CmbSpecialty.SelectedValue;
                    currentEmployee.Login = TxtLogin.Text.Trim();

                    if (!string.IsNullOrWhiteSpace(TxtPassword.Password))
                        currentEmployee.Password = TxtPassword.Password;

                    currentEmployee.PhotoPath = TxtPhotoPath.Text.Trim();
                    currentEmployee.Role = (int?)CmbRole.SelectedValue;
                }
                else
                {
                    var newEmployee = new Employees
                    {
                        LastName = TxtLastName.Text.Trim(),
                        FirstName = TxtFirstName.Text.Trim(),
                        MiddleName = TxtMiddleName.Text.Trim(),
                        Email = TxtEmail.Text.Trim(),
                        StatusID = (int?)CmbStatus.SelectedValue,
                        SpecialtyID = (int?)CmbSpecialty.SelectedValue,
                        Login = TxtLogin.Text.Trim(),
                        Password = TxtPassword.Password,
                        PhotoPath = TxtPhotoPath.Text.Trim(),
                        Role = (int?)CmbRole.SelectedValue
                    };

                    db.Employees.Add(newEmployee);
                }

                db.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                DataSaved?.Invoke(this, EventArgs.Empty);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            db?.Dispose();
        }
    }
}
