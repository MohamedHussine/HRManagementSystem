using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Attendance
{
    public class GetAttendanceByIdDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string? Status { get; set; }

        // تفاصيل الموظف المرتبطة
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; } // معلومة إضافية للعمق

        // حقول محسوبة (Calculated Fields)
        public double WorkDurationMinutes { get; set; }
        public bool IsLate { get; set; }

    }
}
