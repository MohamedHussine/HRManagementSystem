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
    public class LeaveRequestConfigruations : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> builder)
        {
            builder.ToTable("LeaveRequests");
            builder.Property(le => le.Status).HasMaxLength(20).IsRequired();

            //Relationships
            builder.HasOne(le => le.LeaveType)
                .WithMany()
                .HasForeignKey(le => le.LeaveTypeId);
            //Seeding data
            builder.HasData(
            new LeaveRequest { Id = 1, EmployeeId = 3, LeaveTypeId = 1, StartDate = DateTime.Now.AddDays(5), EndDate = DateTime.Now.AddDays(10), Status = "Pending" }
             );
        }
    }
}
