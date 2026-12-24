using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EmployeeDecorator : IEmployee
    {
        protected Employee Employee { get; set; }
        public EmployeeDecorator(Employee employee)
        {
            Employee = employee;
        }

        public string GetInfo()
        {
            return "Информации нет";
        }
    }
}
