using Model;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //для проверки
            Scientist scientist = new Scientist(new Sberbank(), 100000);

            Console.WriteLine("====== зпшк =======");
            Console.WriteLine(scientist.BankService.Name + " " + scientist.CalculateSalary());
            Console.WriteLine("===================");

            scientist.MakeExperiment(); //ошибок при вызове нет

            Console.WriteLine(scientist.GetInfo());

            scientist.EmployeeInfo = new AcademicDegree(scientist.EmployeeInfo, "теория сиксевена", 2025, "Основы основных основ");

            Console.WriteLine(scientist.GetInfo());

            scientist.EmployeeInfo = new IntermediateEnglishSertificate(scientist.EmployeeInfo, "IELTS", 2026);

            Console.WriteLine(scientist.GetInfo());

            scientist.BankService = new GazpromBank();

            Console.WriteLine("====== зпшк =======");
            Console.WriteLine(scientist.BankService.Name + " " + scientist.CalculateSalary());
            Console.WriteLine("===================");

            Console.ReadKey();
        }
    }
}
