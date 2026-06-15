using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AIS_23._101_fi_14.Models
{
    public class EmployeeViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        public int EmployeeID { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна")]
        [StringLength(50, ErrorMessage = "Максимум 50 символов")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(50, ErrorMessage = "Максимум 50 символов")]
        public string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Максимум 50 символов")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Неверный формат Email")]
        public string Email { get; set; }

        public Nullable<int> StatusID { get; set; }
        public Nullable<int> SpecialtyID { get; set; }

        [Required(ErrorMessage = "Логин обязателен")]
        [StringLength(50, ErrorMessage = "Максимум 50 символов")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Минимум 6 символов")]
        public string Password { get; set; }

        public string PhotoPath { get; set; }
        public byte[] PhotoData { get; set; }
        public Nullable<int> Role { get; set; }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                var context = new ValidationContext(this) { MemberName = columnName };
                var results = new System.Collections.Generic.List<ValidationResult>();
                Validator.TryValidateProperty(GetType().GetProperty(columnName).GetValue(this), context, results);
                return results.Count > 0 ? results[0].ErrorMessage : null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}