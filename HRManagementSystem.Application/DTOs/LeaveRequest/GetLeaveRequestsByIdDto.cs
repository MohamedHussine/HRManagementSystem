using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.LeaveRequest
{
    public class GetLeaveRequestsByIdDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }

        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }

        public string Status { get; set; } // Pending, Accepted, Rejected
        public DateTime CreatedAt { get; set; } // موروثة من BaseEntity عادةً
    }
}
