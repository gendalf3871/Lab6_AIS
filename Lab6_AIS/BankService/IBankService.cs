using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_AIS
{
    public interface IBankService
    {
        string Name { get; }
        /// <summary>
        /// Метод, расчитывающий зарплату
        /// </summary>
        /// <param name="baseSalary"></param>
        /// <returns></returns>
        double CalculateSalary(double baseSalary);
    }
}
