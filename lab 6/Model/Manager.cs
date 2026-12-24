using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Manager : Employee
    {
        public Manager(double baseSalary)
        {
            Name = "Крутой менеджер";
            BaseSalary = baseSalary;
        }
    }
}
