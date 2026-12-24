using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public abstract class EmployeeInfoDecorator : EmployeeInfo
    {
        protected EmployeeInfo EmployeeInfo { get; set; }
        /// <summary>
        /// конструктор инициализирующий декоратор информации рабочего
        /// </summary>
        /// <param name="employeeInfo">объект класса информации рабочего</param>
        public EmployeeInfoDecorator(EmployeeInfo employeeInfo)
        {
            EmployeeInfo = employeeInfo;
        }
    }
}
