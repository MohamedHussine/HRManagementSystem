using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.LeaveType
{
    public class UpdateLeaveTypeDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Leave type name is required")]
        [StringLength(50)]
        public string Name { get; set; }

        [Range(1, 365, ErrorMessage = "Default days must be between 1 and 365")]
        public int DefaultDays { get; set; }
    }
}
