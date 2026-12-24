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

        public IntermediateEnglishSertificate(EmployeeInfo employeeInfo, string examinationTitle, int yearOfSertificate) : base(employeeInfo)
        {
            ExaminationTitle = examinationTitle;
            YearOfSertificate = yearOfSertificate;
        }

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
