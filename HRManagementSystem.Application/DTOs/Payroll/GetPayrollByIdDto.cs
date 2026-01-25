using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Payroll
{
    public class GetPayrollByIdDto
    {
        public int Id { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime PaymentDate { get; set; }

        // بيانات الموظف التفصيلية
        public int EmployeeId { get; set; }
        public string EmployeeFullName { get; set; }
        public string JobTitle { get; set; }
        public string DepartmentName { get; set; }

    }
}
