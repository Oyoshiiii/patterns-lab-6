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
        public Manager(IBankService bankService, double baseSalary) : base(bankService, baseSalary)
        {
            Name = "Крутой менеджер";
        }
    }
}
