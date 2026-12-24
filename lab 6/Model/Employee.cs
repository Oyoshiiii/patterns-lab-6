using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Employee : IEmployee
    {
        public string Name { get; protected set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }

        public Employee() { }

        public string GetInfo()
        {
            return Name;
        }

        public double CalculateSalary()
        {
            return 0;
        }
    }
}
