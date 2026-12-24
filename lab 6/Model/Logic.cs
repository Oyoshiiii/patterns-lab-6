using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Logic
    {
        private List<Employee> employees;

        public Logic(List<Employee> employees)
        {
            this.employees = employees;
        }

        public List<Employee> GetEmployees()
        {
            return employees;
        }

        public Employee GetEmployeeByInd(int index)
        {
            return employees[index] != null ? employees[index] : null;
        }

        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }

        public void ChangeEmployeeAcademicDegree(int index, string scienceArea, string dissertationTitle, int year)
        {
            employees[index].EmployeeInfo = new AcademicDegree(employees[index].EmployeeInfo, dissertationTitle, year, scienceArea);
        }

        public void ChangeEmployeeEnglishSertificate(int index, string examinationTitle,int year)
        {
            employees[index].EmployeeInfo = new IntermediateEnglishSertificate(employees[index].EmployeeInfo, examinationTitle, year);
        }

        public void ChangeEmployeeBankService(int index, IBankService bankService)
        {
            employees[index].BankService = bankService;
        }

        public void DeleteEmployee(int index)
        {
            if (employees[index] != null)
            {
                employees.RemoveAt(index);
            }
        }
    }
}
