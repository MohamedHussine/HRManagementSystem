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
    public class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            //Cofigruations on tables
            builder.ToTable("Employees");
            builder.Property(e =>e.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(e=>e.LastName).IsRequired().HasMaxLength(50);
            builder.Property(e=>e.Email).IsRequired().HasMaxLength(150);
            builder.HasIndex(e =>e.Email).IsUnique();
            // Relationship  
            
            builder.HasOne(e=>e.Department)
                   .WithMany(e => e.Employees)
                   .HasForeignKey(e => e.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Job)
                   .WithMany()
                   .HasForeignKey(e => e.JobId);
            builder.HasOne(e=>e.Manager)
                   .WithMany()
                   .HasForeignKey(e=>e.ManagerId)
                   .OnDelete(DeleteBehavior.NoAction);
            // Seeding 10 Employees
            builder.HasData(
                new Employee { Id = 1, FirstName = "Ahmed", LastName = "Ali", Email = "ahmed@dev.com", Phone = "0101", JobId = 1, DepartmentId = 1, HireDate = DateTime.Now },
                new Employee { Id = 2, FirstName = "Sara", LastName = "Nader", Email = "sara@hr.com", Phone = "0102", JobId = 2, DepartmentId = 2, HireDate = DateTime.Now },
                new Employee { Id = 3, FirstName = "Mona", LastName = "Zaki", Email = "mona@dev.com", Phone = "0103", JobId = 1, DepartmentId = 1, ManagerId = 1, HireDate = DateTime.Now },
                new Employee { Id = 4, FirstName = "Hany", LastName = "Saad", Email = "hany@dev.com", Phone = "0104", JobId = 1, DepartmentId = 1, ManagerId = 1, HireDate = DateTime.Now },
                new Employee { Id = 5, FirstName = "Omar", LastName = "Fady", Email = "omar@acc.com", Phone = "0105", JobId = 3, DepartmentId = 1, ManagerId = 1, HireDate = DateTime.Now },
                new Employee { Id = 6, FirstName = "Laila", LastName = "Kamal", Email = "laila@hr.com", Phone = "0106", JobId = 2, DepartmentId = 2, ManagerId = 2, HireDate = DateTime.Now },
                new Employee { Id = 7, FirstName = "Ziad", LastName = "Amr", Email = "ziad@dev.com", Phone = "0107", JobId = 1, DepartmentId = 1, ManagerId = 1, HireDate = DateTime.Now },
                new Employee { Id = 8, FirstName = "Nour", LastName = "Ehab", Email = "nour@dev.com", Phone = "0108", JobId = 1, DepartmentId = 1, ManagerId = 1, HireDate = DateTime.Now },
                new Employee { Id = 9, FirstName = "Fadi", LastName = "Samy", Email = "fadi@acc.com", Phone = "0109", JobId = 3, DepartmentId = 1, ManagerId = 1, HireDate = DateTime.Now },
                new Employee { Id = 10, FirstName = "Maya", LastName = "Ramy", Email = "maya@dev.com", Phone = "0110", JobId = 1, DepartmentId = 1, ManagerId = 1, HireDate = DateTime.Now }
            );


        }
    }
}
