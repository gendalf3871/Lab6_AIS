using Lab6_AIS.Decorator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_AIS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Employee employee = null;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Управление сотрудниками");
                if (employee == null)
                {
                    Console.WriteLine("Сотрудник: не создан");
                }
                else
                {
                    Console.WriteLine("Сотрудник создан:");
                    Console.WriteLine(employee.GetInfo());
                    Console.WriteLine($"\nЗарплата: {employee.CalculateSalary():F2} руб. (через {employee.BankService?.Name ?? "не указан"})");
                }

                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Создать сотрудника");
                Console.WriteLine("2. Добавить учёную степень");
                Console.WriteLine("3. Добавить сертификат английского");
                Console.WriteLine("4. Выбрать банк");
                Console.WriteLine("5. Показать информацию и зарплату");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        employee = CreateEmployee();
                        break;
                    case "2":
                        if (employee == null) { Console.WriteLine("Сначала создайте сотрудника!"); Pause(); break; }
                        employee = AddAcademicDegree(employee);
                        break;
                    case "3":
                        if (employee == null) { Console.WriteLine("Сначала создайте сотрудника!"); Pause(); break; }
                        employee = AddEnglishCertificate(employee);
                        break;
                    case "4":
                        if (employee == null) { Console.WriteLine("Сначала создайте сотрудника!"); Pause(); break; }
                        SelectBank(employee);
                        break;
                    case "5":
                        if (employee == null) { Console.WriteLine("Сотрудник не создан!"); Pause(); break; }
                        Console.WriteLine("\n" + employee.GetInfo());
                        Console.WriteLine($"\nИтоговая зарплата: {employee.CalculateSalary():F2} руб.");
                        Pause();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод.");
                        Pause();
                        break;
                }
            }
        }

        public static Employee CreateEmployee()
        {
            Console.Write("Введите имя сотрудника: ");
            string name = Console.ReadLine();
            Console.Write("Введите базовую зарплату: ");
            if (!double.TryParse(Console.ReadLine(), out double salary) || salary <= 0)
            {
                Console.WriteLine("Некорректная зарплата.");
                Pause();
                return null;
            }

            var emp = new Scientist { Name = name, BaseSalary = salary, BankService = new SberbankService() };
            Console.WriteLine("Сотрудник создан (по умолчанию банк: Сбербанк).");
            Pause();
            return emp;
        }

        public static Employee AddAcademicDegree(Employee emp)
        {
            Console.Write("Тема диссертации: ");
            string title = Console.ReadLine();
            Console.Write("Область науки: ");
            string area = Console.ReadLine();
            Console.Write("Год защиты: ");
            if (!int.TryParse(Console.ReadLine(), out int year) || year < 1900 || year > 2030)
            {
                Console.WriteLine("Некорректный год.");
                Pause();
                return emp;
            }

            var decorated = new AcademicDegree(emp)
            {
                DissertationTitle = title,
                ScienceArea = area,
                Year = year
            };
            Console.WriteLine("Учёная степень добавлена.");
            Pause();
            return decorated;
        }

        public static Employee AddEnglishCertificate(Employee emp)
        {
            Console.Write("Название сертификата: ");
            string title = Console.ReadLine();
            Console.Write("Год получения: ");
            if (!int.TryParse(Console.ReadLine(), out int year) || year < 1900 || year > 2030)
            {
                Console.WriteLine("Некорректный год.");
                Pause();
                return emp;
            }

            var decorated = new IntermediateEnglishCertificate(emp)
            {
                ExaminationTitle = title,
                YearOfCertificate = year
            };
            Console.WriteLine("Сертификат добавлен.");
            Pause();
            return decorated;
        }

        public static void SelectBank(Employee emp)
        {
            Console.WriteLine("Выберите банк:");
            Console.WriteLine("1. Сбербанк (-1%)");
            Console.WriteLine("2. Газпромбанк (-1.5%)");
            Console.Write("Ваш выбор: ");
            string bankChoice = Console.ReadLine();

            switch (bankChoice)
            {
                case "1":
                    emp.BankService = new SberbankService();
                    break;
                case "2":
                    emp.BankService = new GazprombankService();
                    break;
                default:
                    Console.WriteLine("Банк не изменён.");
                    Pause();
                    return;
            }
            Console.WriteLine($"Банк изменён на {emp.BankService.Name}.");
            Pause();
        }

        public static void Pause()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
