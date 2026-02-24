using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp1.Validators
{
    public class EmployeeValidator
    {
        /// <summary>
        /// Проверяет модель Employee на соответствие правилам валидации.
        /// </summary>
        /// <param name="employee">Модель сотрудника</param>
        /// <returns>Список ошибок (пустой — если всё OK)</returns>
        public List<ValidationResult> Validate(Employee employee)
        {
            var context = new ValidationContext(employee);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(employee, context, results, true);
            return results;
        }
    }
}
