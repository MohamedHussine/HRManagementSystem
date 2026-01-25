using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRManagementSystem.Application.DTOs.Attendance;

namespace HRManagementSystem.Application.DTOs.Employee
{
    public class GetByIdlEmployeeDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public string JobTitle { get; set; }
        public string DepartmentName { get; set; }
        public string ManagerName { get; set; }

        // عرض قوائم فرعية (اختياري حسب حاجتك)
        public List<AttendanceDto> RecentAttendances { get; set; }
    }
}
