using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRManagementSystem.Infrastructure.Configurations
{
    public class DepartmentConfigruations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");
            builder.Property(d =>d.Name).IsRequired().HasMaxLength(100);
            // Seeding 2 Departments
            builder.HasData(
                new Department { Id = 1, Name = "IT", ManagerId = 1 }, // الـ Manager هو موظف رقم 1
                new Department { Id = 2, Name = "HR", ManagerId = 2 }
            );


        }
    }
}
