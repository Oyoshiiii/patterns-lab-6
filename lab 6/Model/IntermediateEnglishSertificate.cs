using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class IntermediateEnglishSertificate : EmployeeDecorator
    {
        public string ExaminationTitle { get; private set; }
        public int YearOfSertificate {  get; private set; }

        public IntermediateEnglishSertificate(Employee employee, string examinationTitle, int yearOfSertificate) : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfSertificate = yearOfSertificate;
        }

        public new string GetInfo()
        {
            string intermediateEnglishSertificateInfo = $"\n\tЗнание английского на уровне Intermediate\n" +
                $"Наименование сертификата: {ExaminationTitle}\nДата: {YearOfSertificate}\n";

            return Employee.GetInfo() + intermediateEnglishSertificateInfo;
        }
    }
}
