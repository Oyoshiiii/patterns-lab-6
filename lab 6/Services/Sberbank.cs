using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class Sberbank : IBankService
    {
        public string Name { get; set; }
        private double _commissionPercentage;

        /// <summary>
        /// конструктор инициализирующий экземпляр банка СБербанк
        /// </summary>
        public Sberbank()
        {
            Name = "Сбербанк";
            _commissionPercentage = 0.01;
        }

        /// <summary>
        /// метод подсчета зп с учетом комиссии банка
        /// </summary>
        /// <param name="baseSalary">базовая зп</param>
        /// <returns>итоговая зп</returns>
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * (1 - _commissionPercentage);
        }
    }
}
