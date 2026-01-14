using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Domain.Entities
{
    public class Payroll : BaseEntity
    {
        public int EmployeeId { get; set; }
        public double BasicSalary { get; set; }
        public double Allowances { get; set; }
        public double Deductions { get; set; }
        public double NetSalary { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
