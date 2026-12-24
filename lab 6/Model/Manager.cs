using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Manager : Employee
    {
        /// <summary>
        /// конструктор инициализирующий дочерний класс рабочего - менеджер
        /// </summary>
        /// <param name="bankService">банк менеджера</param>
        /// <param name="baseSalary">базовая зарплата менеджера</param>
        public Manager(IBankService bankService, double baseSalary) : base(bankService, baseSalary)
        {
            Name = "Крутой менеджер";
        }
    }
}
