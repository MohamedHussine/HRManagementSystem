using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Application.DTOs.Department
{
    public class UpdateDepartmentDto
    {
        [Required]
        public int Id { get; set; } // ضروري لتحديد القسم المراد تعديله

        [Required(ErrorMessage = "Department name is required")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public int ManagerId { get; set; } // لتغيير مدير القسم
    }
}
