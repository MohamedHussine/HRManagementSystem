using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Attendance
{
    public class GetAllAttendanceDto
    {
        public int Id { get; set; }
        public string Date { get; set; }
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public string? Status { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeFullName { get; set; }
        public double TotalHours { get; set; }
    }
}
