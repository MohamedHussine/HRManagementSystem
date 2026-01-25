using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Job
{
    public class UpdateJobDto
    {
        [Required]
        public int Id { get; set; } // ضروري لتحديد السجل المراد تعديله

        [Required(ErrorMessage = "Job title is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MinSalary { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MaxSalary { get; set; }
    }
}
