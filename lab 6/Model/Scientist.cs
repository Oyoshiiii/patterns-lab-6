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
        public Scientist(IBankService bankService, double baseSalary) : base(bankService, baseSalary)
        {
            Name = "Гига умный типок ученый";
        }

        //для проверки
        public void MakeExperiment() { }
    }
}
