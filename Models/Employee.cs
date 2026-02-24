using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    public class Employee
    {
        [Required(ErrorMessage = "Фамилия обязательна.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна быть от 2 до 50 символов.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Имя обязательно.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 50 символов.")]
        public string FirstName { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Отчество должно быть от 2 до 50 символов.")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Email обязателен.")]
        [EmailAddress(ErrorMessage = "Некорректный формат email.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль обязателен.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать от 6 до 100 символов.")]
        public string Password { get; set; }

        [Range(2, 3, ErrorMessage = "Роль должна быть: 2 (Инспектор) или 3 (Клиент).")]
        public int RoleID { get; set; }
    }
}
