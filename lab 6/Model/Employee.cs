using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Employee
    {
        public string Name { get; protected set; }
        public double BaseSalary { get; protected set; }
        public IBankService BankService { get; set; }
        public EmployeeInfoDecorator EmployeeInfo { get; set; }

        /// <summary>
        /// конструктор инициализирующий рабочего
        /// </summary>
        /// <param name="bankService">банк рабочего</param>
        /// <param name="baseSalary">базовая зарплата</param>
        public Employee(IBankService bankService, double baseSalary = 67000)
        {
            Name = "Дефолт работяга мощный";
            BaseSalary = baseSalary;
            BankService = bankService;
        }

        /// <summary>
        /// метод получения информации рабочего
        /// </summary>
        /// <returns>строка с информацией рабочего</returns>
        public string GetInfo()
        {
            string info = $"\nДолжность: {Name}\n";

            if(EmployeeInfo != null)
            {
                info += EmployeeInfo.GetInfo();
            }

            return info;
        }

        /// <summary>
        /// метод получения информации о банке рабочего
        /// </summary>
        /// <returns>строка с информацией о банке рабочего</returns>
        public string GetBankService()
        {
            return BankService.Name;
        }

        /// <summary>
        /// метод подсчета зп
        /// </summary>
        /// <returns>зп рабочего</returns>
        public double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
