using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public int JobId { get; set; }
        public virtual Job Job { get; set; }
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        public int? ManagerId { get; set; }
        public virtual Employee? Manager { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }
        public virtual ICollection<Payroll> Payrolls { get; set; }
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; }
        
         
        
     
      


    }
}
