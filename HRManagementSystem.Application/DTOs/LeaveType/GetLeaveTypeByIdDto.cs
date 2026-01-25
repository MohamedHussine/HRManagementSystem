using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.LeaveType
{
    public class GetLeaveTypeByIdDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DefaultDays { get; set; }

        // حقل إضافي يعطي تقريراً بسيطاً
        public int TotalRequestsCount { get; set; }
    }
}
