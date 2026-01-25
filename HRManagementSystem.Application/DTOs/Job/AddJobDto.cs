using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Job
{
    public class AddJobDto
    {
        [Required(ErrorMessage = "Job title is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Minimum salary must be a positive number")]
        public decimal MinSalary { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Maximum salary must be a positive number")]
        public decimal MaxSalary { get; set; }
    }
}
