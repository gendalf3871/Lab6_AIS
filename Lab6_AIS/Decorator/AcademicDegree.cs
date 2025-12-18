using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_AIS.Decorator
{
    public class AcademicDegree: EmployeeDecorator
    {
        public string DissertationTitle { get; set; }
        public string ScienceArea { get; set; }
        public int Year { get; set; }

        public AcademicDegree(Employee employee) : base(employee) { }

        public override string GetInfo()
        {
            return _employee.GetInfo() + $"\nУчёная степень: {ScienceArea}, диссертация «{DissertationTitle}» ({Year} г.)";
        }
    }
}
