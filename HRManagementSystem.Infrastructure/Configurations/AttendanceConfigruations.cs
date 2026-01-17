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
    public class AttendanceConfigruations : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.ToTable("Attendances");
            builder.Property(a =>a.Status).IsRequired().HasMaxLength(20);
            //Relations
            builder.HasOne(a =>a.Employee)
                   .WithMany(a =>a.Attendances)
                   .HasForeignKey(a => a.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
            // Seeding Data
            builder.HasData(
                new Attendance { Id = 1, EmployeeId = 1, Date = DateTime.Today, CheckIn = DateTime.Today.AddHours(8), CheckOut = DateTime.Today.AddHours(16), Status = "Present" },
                new Attendance { Id = 2, EmployeeId = 2, Date = DateTime.Today, CheckIn = DateTime.Today.AddHours(9), CheckOut = DateTime.Today.AddHours(17), Status = "Late" }
            );
        }
    }
}
