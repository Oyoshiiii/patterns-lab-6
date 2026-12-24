using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IBankService
    {
        /// <summary>
        /// Имя банка
        /// </summary>
        string Name { get; set; }
        /// <summary>
        /// Метод подсчета зарплаты
        /// </summary>
        /// <param name="baseSalary">Сумма базовой зарплаты</param>
        /// <returns>Итоговая посчитанная зарплата</returns>
        double CalculateSalary(double baseSalary);
    }
}
