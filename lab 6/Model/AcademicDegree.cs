using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AcademicDegree : EmployeeDecorator
    {
        public string DissertationTitle { get; private set; }
        public int Year { get; private set; }
        public string ScienceArea { get; private set; }

        public AcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea) : base(employee)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }

        public new string GetInfo()
        {
            string academicDegreeInfo = $"\n\tУченая степень\nОбласть наук: {ScienceArea}\n" +
                $"Тема диссертационной работы: {DissertationTitle}\nГод защиты: {Year}\n";

            return Employee.GetInfo() + academicDegreeInfo;
        } 
    }
}
