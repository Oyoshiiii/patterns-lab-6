using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class Sberbank : IBankService
    {
        //саммари надо
        public string Name { get; set; }
        private double _commissionPercentage;

        public Sberbank()
        {
            Name = "Сбербанк";
            _commissionPercentage = 0.01;
        }

        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * (1 - _commissionPercentage);
        }
    }
}
