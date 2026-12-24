using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Engineer : Employee
    {
        /// <summary>
        /// конструктор инициализирующий дочерний класс рабочего - инженер
        /// </summary>
        /// <param name="bankService">банк инженера</param>
        /// <param name="baseSalary">базовая зарплата инженера</param>
        public Engineer(IBankService bankService, double baseSalary) : base(bankService, baseSalary)
        {
            Name = "Инжир инженер";
        }
    }
}
