using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EmployeeInfoDecorator : EmployeeInfo
    {
        protected EmployeeInfo EmployeeInfo { get; set; }
        public EmployeeInfoDecorator(EmployeeInfo employeeInfo)
        {
            EmployeeInfo = employeeInfo;
        }
        public override string GetInfo()
        {
            return "";
        }
    }
}
