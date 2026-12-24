using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Scientist : Employee
    {
        public Scientist(double baseSalary)
        {
            Name = "Гига умный типок ученый";
            BaseSalary = baseSalary;
        }

        //для проверки
        public void MakeExperiment() { }
    }
}
