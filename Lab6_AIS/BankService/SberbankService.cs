using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_AIS
{
    public class SberbankService : IBankService
    {
        public string Name => "Сбербанк";

        public double CalculateSalary(double baseSalary)
        {
            baseSalary = baseSalary * 0.99;
            return baseSalary;
        }

    }
}
