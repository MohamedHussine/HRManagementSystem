using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagementSystem.Domain.Entities
{
    public class Job : BaseEntity
    {
        public string Title { get; set; }
        public decimal MinSalery { get; set; }
        public decimal MaxSalery { get; set; }
    }
}
