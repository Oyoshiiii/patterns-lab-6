using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class IntermediateEnglishSertificate : EmployeeInfoDecorator
    {
        public string ExaminationTitle { get; private set; }
        public int YearOfSertificate {  get; private set; }

        /// <summary>
        /// конструктор инициализирующий экземпляр класса сертификат английского уровня Intermediate
        /// </summary>
        /// <param name="employeeInfo">Объект класса информация рабочего для получения предыдущих данных об информации рабочего</param>
        /// <param name="examinationTitle">название сертификата</param>
        /// <param name="yearOfSertificate">год получения</param>
        public IntermediateEnglishSertificate(EmployeeInfo employeeInfo, string examinationTitle, int yearOfSertificate) : base(employeeInfo)
        {
            ExaminationTitle = examinationTitle;
            YearOfSertificate = yearOfSertificate;
        }

        /// <summary>
        /// переопределенный метод получения информации вместе с добавленной ученой степенью
        /// </summary>
        /// <returns>строка информации вместе с добавленным сертификатом о знании английского уровня Intermediate</returns>
        public override string GetInfo()
        {
            string intermediateEnglishSertificateInfo = $"\n\tЗнание английского на уровне Intermediate\n" +
                $"Наименование сертификата: {ExaminationTitle}\nДата: {YearOfSertificate}\n";

            if (EmployeeInfo != null)
            {
                intermediateEnglishSertificateInfo += EmployeeInfo.GetInfo();
            }

            return intermediateEnglishSertificateInfo;
        }
    }
}
