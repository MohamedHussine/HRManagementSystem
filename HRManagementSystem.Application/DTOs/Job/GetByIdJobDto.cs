using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Job
{
    public class GetByIdJobDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }

        // حقل إضافي محسوب لبيانات أكثر دقة
        public decimal AverageSalary { get; set; }

    }
}
