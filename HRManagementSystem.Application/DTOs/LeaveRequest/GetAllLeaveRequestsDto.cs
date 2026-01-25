using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.LeaveRequest
{
    public class GetAllLeaveRequestsDto
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public string LeaveTypeName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int TotalDays { get; set; } // حقل محسوب للمدة
        public string Status { get; set; }
    }
}
