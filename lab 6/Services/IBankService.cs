using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IBankService
    {
        /// <summary>
        /// Имя банка
        /// </summary>
        string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseSalary"></param>
        /// <returns></returns>
        double CalculateSalary(double baseSalary);
    }
}
