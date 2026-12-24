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

        public Employee(IBankService bankService, double baseSalary = 67000)
        {
            Name = "Дефолт работяга мощный";
            BaseSalary = baseSalary;
            BankService = bankService;
        }

        public string GetInfo()
        {
            string info = $"\nДолжность: {Name}\n";

            if(EmployeeInfo != null)
            {
                info += EmployeeInfo.GetInfo();
            }

            return info;
        }

        public string GetBankService()
        {
            return BankService.Name;
        }

        public double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
