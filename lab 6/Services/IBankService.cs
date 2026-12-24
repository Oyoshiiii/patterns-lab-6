using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IBankService
    {
        string Name { get; set; }

        /// <summary>
        /// метод подсчета зп с учетом комиссии банка
        /// </summary>
        /// <param name="baseSalary">базовая зп</param>
        /// <returns>итоговая зп</returns>
        double CalculateSalary(double baseSalary);
    }
}
