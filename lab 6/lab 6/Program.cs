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
            List<Employee> employees = new List<Employee>() { new Scientist(new Sberbank(), 50000), new Engineer(new Sberbank(), 67000), new Manager(new GazpromBank(), 60000) };
            Logic logic = new Logic(employees);

            int choice = 0;
            
            bool runProg = true;
            bool validate = false;

            while(runProg)
            {
                employees = logic.GetEmployees();
                validate = false;

                Console.Clear();
                Console.Write("\u001b[2J\u001b[3J\u001b[H");

                Console.WriteLine("\t\t\tСотрудники\n[1.] Вывести сотрудников\n[2.] Добавить сотрудника\n[3.] Добавить данные сотруднику\n[4.] Удалить сотрудника\n" +
                    "[5.] Переход в другой банк\n[6.] Выйти");

                while (!validate)
                {
                    try
                    {
                        Console.Write("Ввод: ");
                        choice = Convert.ToInt32(Console.ReadLine());

                        if (choice < 1 || choice > 6)
                        {
                            Console.WriteLine("\n\t\t!!! Ошибка ввода, такого варианта нет, попробуйте снова");
                        }
                        else validate = true;
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                    }
                }

                Console.Clear();
                Console.Write("\u001b[2J\u001b[3J\u001b[H");

                switch (choice)
                {
                    case 1:
                        employees = logic.GetEmployees();
                        
                        if(employees.Count > 0)
                        {
                            for(int i = 0; i < employees.Count; i++)
                            {
                                Console.WriteLine("======================================");
                                Console.WriteLine($"\t\tСотрудник IND: {i + 1}");
                                Console.WriteLine(employees[i].GetInfo());
                                Console.WriteLine("Зарплата: " + employees[i].CalculateSalary());
                                Console.WriteLine("Банк: " + employees[i].GetBankService());
                                Console.WriteLine();
                            }
                        }
                        else Console.WriteLine("Сотрудников нет");
                        break;

                    case 2:
                        Console.WriteLine("\t\tДобавление сотрудника\nВыберите должность:\n[1.] Ученый\n[2.] Инженер\n[3.] Менеджер");
                        validate = false;
                        int employeeTypeChoice = 0;

                        while (!validate)
                        {
                            try
                            {
                                Console.Write("Ввод: ");
                                employeeTypeChoice = Convert.ToInt32(Console.ReadLine());

                                if (employeeTypeChoice < 1 || employeeTypeChoice > 3)
                                {
                                    Console.WriteLine("\n\t\t!!! Ошибка ввода, такого варианта нет, попробуйте снова");
                                }
                                else validate = true;
                            }
                            catch (FormatException ex)
                            {
                                Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                            }
                        }
                        
                        Console.WriteLine("\nБазовая зарплата: ");
                        int baseSalary = 0;
                        validate = false;

                        while (!validate)
                        {
                            try
                            {
                                Console.Write("Ввод: ");
                                baseSalary = Convert.ToInt32(Console.ReadLine());

                                if (baseSalary < 30000)
                                {
                                    Console.WriteLine("\n\t\t!!! Ошибка ввода, мин зп = 30к, попробуйте снова");
                                }
                                else validate = true;
                            }
                            catch (FormatException ex)
                            {
                                Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                            }
                        }

                        Console.WriteLine("\nБанк сотрудника:\n[1.] Сбербанк\n[2.] Газпромбак");
                        validate = false;
                        int bankTypeChoice = 0;

                        while (!validate)
                        {
                            try
                            {
                                Console.Write("Ввод: ");
                                bankTypeChoice = Convert.ToInt32(Console.ReadLine());

                                if (bankTypeChoice < 1 || bankTypeChoice > 2)
                                {
                                    Console.WriteLine("\n\t\t!!! Ошибка ввода, такого варианта нет, попробуйте снова");
                                }
                                else validate = true;
                            }
                            catch (FormatException ex)
                            {
                                Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                            }
                        }

                        IBankService bank;
                        if (bankTypeChoice == 1) bank = new Sberbank();
                        else bank = new GazpromBank();

                        Employee employee = null;

                        switch (employeeTypeChoice)
                        {
                            case 1:
                                employee = new Scientist(bank, baseSalary);
                                break;
                            case 2:
                                employee = new Engineer(bank, baseSalary);
                                break;
                            case 3:
                                employee = new Manager(bank, baseSalary);
                                break;
                        }
                        
                        logic.AddEmployee(employee);
                        Console.WriteLine("\n\t\tСотрудник добавлен");
                        break;

                    case 3:
                        int empInd = 0;
                        if (employees.Count > 0)
                        {
                            for (int i = 0; i < employees.Count; i++)
                            {
                                Console.WriteLine("======================================");
                                Console.WriteLine($"\t\tСотрудник IND: {i + 1}");
                                Console.WriteLine(employees[i].GetInfo());
                                Console.WriteLine("Зарплата: " + employees[i].CalculateSalary());
                                Console.WriteLine("Банк: " + employees[i].GetBankService());
                                Console.WriteLine();
                            }
                        }
                        else
                        {
                            Console.WriteLine("Сотрудников нет");
                            continue;
                        }

                        Console.Write("Введите номер сотрудника, которому добавляются данные: ");
                        validate = false;

                        while (!validate)
                        {
                            try
                            {
                                Console.Write("Ввод: ");
                                empInd = Convert.ToInt32(Console.ReadLine());

                                if (empInd < 1 || empInd > employees.Count)
                                {
                                    Console.WriteLine("\n\t\t!!! Ошибка ввода, такого номера нет, попробуйте снова");
                                }
                                else validate = true;
                            }
                            catch (FormatException ex)
                            {
                                Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                            }
                        }

                        Console.Clear();
                        Console.Write("\u001b[2J\u001b[3J\u001b[H");

                        Console.WriteLine("\t\tДобавляемые данные:\n[1.] Добавить ученую степень\n[2.] Добавить инф-цию о знании английского уровня Intermediate");
                        validate = false;

                        while (!validate)
                        {
                            try
                            {
                                Console.Write("Ввод: ");
                                choice = Convert.ToInt32(Console.ReadLine());

                                if (choice < 1 || choice > 2)
                                {
                                    Console.WriteLine("\n\t\t!!! Ошибка ввода, такого варианта нет, попробуйте снова");
                                }
                                else validate = true;
                            }
                            catch (FormatException ex)
                            {
                                Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                            }
                        }

                        Console.Clear();
                        Console.Write("\u001b[2J\u001b[3J\u001b[H");

                        switch (choice)
                        {
                            case 1:
                                Console.Write("Введите область наук: ");
                                string scienceArea = Console.ReadLine();

                                Console.Write("Введите название диссертации: ");
                                string dissertationTitle = Console.ReadLine();

                                Console.Write("Введите год защиты: ");
                                validate = false;
                                int year = 0;

                                while (!validate)
                                {
                                    try
                                    {
                                        year = Convert.ToInt32(Console.ReadLine());

                                        if (year < 1965 || year > 2026)
                                        {
                                            Console.WriteLine("\n\t\t!!! Ошибка ввода, попробуйте снова");
                                        }
                                        else validate = true;
                                    }
                                    catch (FormatException ex)
                                    {
                                        Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                                    }
                                }

                                logic.ChangeAddEmployeeAcademicDegree(empInd - 1, scienceArea, dissertationTitle, year);

                                Console.WriteLine("\n\t\tДанные сохранены");
                                break;

                            case 2:
                                Console.Write("Введите название сертификата: ");
                                string examinationTitle = Console.ReadLine();

                                Console.Write("Введите получения (не позже 2024): ");
                                validate = false;
                                year = 0;

                                while (!validate)
                                {
                                    try
                                    {
                                        year = Convert.ToInt32(Console.ReadLine());

                                        if (year < 2024 || year > 2026)
                                        {
                                            Console.WriteLine("\n\t\t!!! Ошибка ввода, попробуйте снова");
                                        }
                                        else validate = true;
                                    }
                                    catch (FormatException ex)
                                    {
                                        Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                                    }
                                }

                                logic.ChangeAddEmployeeEnglishSertificate(empInd - 1, examinationTitle, year);

                                Console.WriteLine("\n\t\tДанные сохранены");
                                break;
                        }
                        break;

                    case 4:
                        if (employees.Count > 0)
                        {
                            for (int i = 0; i < employees.Count; i++)
                            {
                                Console.WriteLine("======================================");
                                Console.WriteLine($"\t\tСотрудник IND: {i + 1}");
                                Console.WriteLine(employees[i].GetInfo());
                                Console.WriteLine("Зарплата: " + employees[i].CalculateSalary());
                                Console.WriteLine("Банк: " + employees[i].GetBankService());
                                Console.WriteLine();
                            }
                        }
                        else
                        {
                            Console.WriteLine("Сотрудников нет");
                            continue;
                        }

                        Console.Write("Введите номер сотрудника, которого собираетесь удалить: ");
                        validate = false;

                        while (!validate)
                        {
                            try
                            {
                                Console.Write("Ввод: ");
                                choice = Convert.ToInt32(Console.ReadLine());

                                if (choice < 1 || choice > employees.Count)
                                {
                                    Console.WriteLine("\n\t\t!!! Ошибка ввода, такого номера нет, попробуйте снова");
                                }
                                else validate = true;
                            }
                            catch (FormatException ex)
                            {
                                Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                            }
                        }

                        logic.DeleteEmployee(choice - 1);
                        Console.WriteLine("\n\t\tСотрудник удален");
                        break;

                    case 5:
                        empInd = 0;

                        if (employees.Count > 0)
                        {
                            for (int i = 0; i < employees.Count; i++)
                            {
                                Console.WriteLine("======================================");
                                Console.WriteLine($"\t\tСотрудник IND: {i + 1}");
                                Console.WriteLine(employees[i].GetInfo());
                                Console.WriteLine("Зарплата: " + employees[i].CalculateSalary());
                                Console.WriteLine("Банк: " + employees[i].GetBankService());
                                Console.WriteLine();
                            }

                            Console.Write("Введите номер сотрудника, которому меняете банк: ");
                            validate = false;

                            while (!validate)
                            {
                                try
                                {
                                    Console.Write("Ввод: ");
                                    empInd = Convert.ToInt32(Console.ReadLine());

                                    if (empInd < 1 || empInd > employees.Count)
                                    {
                                        Console.WriteLine("\n\t\t!!! Ошибка ввода, такого номера нет, попробуйте снова");
                                    }
                                    else validate = true;
                                }
                                catch (FormatException ex)
                                {
                                    Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                                }
                            }

                            Console.Clear();
                            Console.Write("\u001b[2J\u001b[3J\u001b[H");

                            Console.WriteLine("\t\tДоступные для перевода банки\n[1.] Сбербанк\n[2.] Газпромбанк");
                            validate = false;

                            while (!validate)
                            {
                                try
                                {
                                    Console.Write("Ввод: ");
                                    choice = Convert.ToInt32(Console.ReadLine());

                                    if (choice < 1 || choice > 2)
                                    {
                                        Console.WriteLine("\n\t\t!!! Ошибка ввода, такого варианта нет, попробуйте снова");
                                    }
                                    else validate = true;
                                }
                                catch (FormatException ex)
                                {
                                    Console.WriteLine("\n\t\t!!! Ошибка формата ввода, попробуйте снова");
                                }
                            }

                            bank = null;

                            switch (choice)
                            {
                                case 1:
                                    bank = new Sberbank();
                                    break;

                                case 2:
                                    bank = new GazpromBank();
                                    break;
                            }

                            logic.ChangeEmployeeBankService(empInd - 1, bank);
                            Console.WriteLine("\n\t\tДанные сохранены");
                        }
                        else
                        {
                            Console.WriteLine("Сотрудников нет");
                        }
                        break;

                    default:
                        runProg = false;
                        break;
                }

                validate = false;

                Console.WriteLine("\n\t\tНажмите клавишу, чтобы продолжить ->");
                Console.ReadKey();

                Console.Clear();
                Console.Write("\u001b[2J\u001b[3J\u001b[H");
            }

            Console.WriteLine("\n\t\tВыход из программы");
            Console.WriteLine("\n\t\tНажмите клавишу, чтобы продолжить ->");

            Console.ReadKey();
        }
    }
}
