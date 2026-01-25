using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.LeaveRequest
{
    public class UpdateLeaveRequestDto
    {
        [Required]
        public int Id { get; set; } // معرف الطلب المراد تحديثه

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [RegularExpression("Pending|Accepted|Rejected", ErrorMessage = "Invalid Status")]
        public string Status { get; set; } // للسماح للمدير بتغيير الحالة
    }
}
