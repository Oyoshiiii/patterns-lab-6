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
        public Engineer(IBankService bankService, double baseSalary) : base(bankService, baseSalary)
        {
            Name = "Инжир инженер";
        }
    }
}
