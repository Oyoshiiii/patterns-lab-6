using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Scientist : Employee
    {
        /// <summary>
        /// конструктор инициализирующий дочерний класс рабочего - ученый
        /// </summary>
        /// <param name="bankService">банк ученого</param>
        /// <param name="baseSalary">базовая зарплата ученого</param>
        public Scientist(IBankService bankService, double baseSalary) : base(bankService, baseSalary)
        {
            Name = "Гига умный типок ученый";
        }
    }
}
