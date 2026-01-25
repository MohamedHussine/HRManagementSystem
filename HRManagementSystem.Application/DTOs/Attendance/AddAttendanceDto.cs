using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Attendance
{
    public class AddAttendanceDto
    {
        public DateTime Date { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime? CheckOut { get; set; } // جعلناه اختياري لأن الموظف قد يسجل دخول فقط
        public int EmployeeId { get; set; }
        public string? Status { get; set; }
    }
}
