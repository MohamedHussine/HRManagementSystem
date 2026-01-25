using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Payroll
{
    public class UpdatePayrollDto
    {
        [Required]
        public int Id { get; set; } // المعرف الأساسي للسجل المراد تعديله

        [Range(0, double.MaxValue)]
        public decimal BasicSalary { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Allowances { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Deductions { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}
