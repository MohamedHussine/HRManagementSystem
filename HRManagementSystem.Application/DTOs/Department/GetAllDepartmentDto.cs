using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Department
{
    public class GetAllDepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // اسم مدير القسم (يُجلب من جدول الموظفين)
        public string ManagerName { get; set; }

        // عدد الموظفين في هذا القسم
        public int TotalEmployees { get; set; }

        // تاريخ الإنشاء من الـ BaseEntity
        public DateTime CreateAt { get; set; }
    }
}
