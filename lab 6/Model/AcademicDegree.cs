using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AcademicDegree : EmployeeInfoDecorator
    {
        public string DissertationTitle { get; private set; }
        public int Year { get; private set; }
        public string ScienceArea { get; private set; }

        /// <summary>
        /// Конструктор инициализирующий экземпляр класса ученая степень
        /// </summary>
        /// <param name="employeeInfo">Объект класса информация рабочего для получения предыдущих данных об информации рабочего</param>
        /// <param name="dissertationTitle">название диссертации</param>
        /// <param name="year">год защиты</param>
        /// <param name="scienceArea">область науки</param>
        public AcademicDegree(EmployeeInfo employeeInfo, string dissertationTitle, int year, string scienceArea) : base(employeeInfo)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }

        /// <summary>
        /// переопределенный метод получения информации вместе с добавленной ученой степенью
        /// </summary>
        /// <returns>строка информации вместе с добавленной ученой степенью</returns>
        public override string GetInfo()
        {
            string academicDegreeInfo = $"\n\tУченая степень\nОбласть наук: {ScienceArea}\n" +
                $"Тема диссертационной работы: {DissertationTitle}\nГод защиты: {Year}\n";

            if(EmployeeInfo != null)
            {
                academicDegreeInfo += EmployeeInfo.GetInfo();
            }

            return academicDegreeInfo;
        } 
    }
}
