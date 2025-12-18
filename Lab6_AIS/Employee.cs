using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_AIS
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }

        public abstract string GetInfo();
        public double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }

    }
    public class Engeneer : Employee
    {
        public override string GetInfo()
        {
            return $"Сотрудник: {Name}, должность: Инженер";
        }
    }
    public class Manager : Employee
    {
        public override string GetInfo()
        {
            return $"Сотрудник: {Name}, должность: Менеджер";
        }
    }
    public class Scientist : Employee
    {
        public override string GetInfo()
        {
           return  $"Сотрудник: {Name}, должность: Учёный";
        }
    }
}
