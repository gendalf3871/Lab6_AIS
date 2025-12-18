using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_AIS.Decorator
{
    public class IntermediateEnglishCertificate: EmployeeDecorator
    {
        public string ExaminationTitle { get; set; }
        public int YearOfCertificate { get; set; }

        public IntermediateEnglishCertificate(Employee employee): base(employee) { }

        public override string GetInfo()
        {
            return _employee.GetInfo() + $"\nСертификат: {ExaminationTitle} ({YearOfCertificate} г.)";
        }
    }
}
