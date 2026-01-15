using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Domain.Entities
{
    public class Attendance :BaseEntity
    {
        public DateTime Date {get; set; }
        public DateTime CheckIn {get; set; }
        public DateTime CheckOut{get; set; }
        public int EmployeeId { get; set; }
        public string? Status { get; set; }
        public virtual Employee Employee { get; set; }

    }
}
