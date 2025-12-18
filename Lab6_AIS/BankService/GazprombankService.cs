using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_AIS
{
    public class GazprombankService : IBankService
    {
        public string Name => "Газпромбанк";

        public double CalculateSalary(double baseSalary)
        {
            baseSalary = baseSalary * 0.985;
            return baseSalary;
        }
    }
}
