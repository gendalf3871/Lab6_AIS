using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_AIS
{
    public abstract class EmployeeDecorator: Employee
    {
        protected Employee _employee;

        protected EmployeeDecorator(Employee employee)
        {
            _employee = employee;
            Name = employee.Name;
            BaseSalary = employee.BaseSalary;
            BankService = employee.BankService;
        }

        public override string GetInfo()
        {
            return _employee.GetInfo();
        }
    }
}
