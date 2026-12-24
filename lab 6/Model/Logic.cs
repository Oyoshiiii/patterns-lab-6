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

        /// <summary>
        /// конструктор инициализирующий бизнес-логику
        /// </summary>
        /// <param name="employees">лист рабочих</param>
        public Logic(List<Employee> employees)
        {
            this.employees = employees;
        }

        /// <summary>
        /// метод получения всех рабочих
        /// </summary>
        /// <returns>список рабочих</returns>
        public List<Employee> GetEmployees()
        {
            return employees;
        }

        /// <summary>
        /// метод получения рабочего по индексу
        /// </summary>
        /// <param name="index">индекс рабочего в списке</param>
        /// <returns>рабочий</returns>
        public Employee GetEmployeeByInd(int index)
        {
            return employees[index] != null ? employees[index] : null;
        }

        /// <summary>
        /// метод добавления рабочего в список
        /// </summary>
        /// <param name="employee">добавляемый рабочий</param>
        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }

        /// <summary>
        /// метод изменения данных рабочего добавляющих информацию об ученой степени
        /// </summary>
        /// <param name="index">индекс рабочего с изменением-добавлением данных</param>
        /// <param name="scienceArea">область науки</param>
        /// <param name="dissertationTitle">тема диссертации</param>
        /// <param name="year">год защиты</param>
        public void ChangeAddEmployeeAcademicDegree(int index, string scienceArea, string dissertationTitle, int year)
        {
            employees[index].EmployeeInfo = new AcademicDegree(employees[index].EmployeeInfo, dissertationTitle, year, scienceArea);
        }

        /// <summary>
        /// метод изменения данных рабочего добавляющих информацию о сертификате английского уровня Intermediate
        /// </summary>
        /// <param name="index">индекс рабочего с изменением-добавлением данных</param>
        /// <param name="examinationTitle">название сертификата</param>
        /// <param name="year">год получения</param>
        public void ChangeAddEmployeeEnglishSertificate(int index, string examinationTitle,int year)
        {
            employees[index].EmployeeInfo = new IntermediateEnglishSertificate(employees[index].EmployeeInfo, examinationTitle, year);
        }

        /// <summary>
        /// метод изменения данных о банковском сервисе (банке) рабочего
        /// </summary>
        /// <param name="index">индекс рабочего с изменением данных</param>
        /// <param name="bankService">новый банковский сервис</param>
        public void ChangeEmployeeBankService(int index, IBankService bankService)
        {
            employees[index].BankService = bankService;
        }

        /// <summary>
        /// метод удаления рабочего из списка
        /// </summary>
        /// <param name="index">индекс удаляемого рабочего</param>
        public void DeleteEmployee(int index)
        {
            if (employees[index] != null)
            {
                employees.RemoveAt(index);
            }
        }
    }
}
