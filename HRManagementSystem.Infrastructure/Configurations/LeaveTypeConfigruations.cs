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
    public class LeaveTypeConfigruations : IEntityTypeConfiguration<LeaveType>
    {
        public void Configure(EntityTypeBuilder<LeaveType> builder)
        {
            builder.ToTable("LeaveTypes");
            builder.Property(lt => lt.Name).HasMaxLength(50).IsRequired();


            //Seeding builder.HasData(

            builder.HasData(
             
            new LeaveType { Id = 1, Name = "Annual Leave", DefaultDays = 21 },
            new LeaveType { Id = 2, Name = "Sick Leave", DefaultDays = 15 }
        
                
             );
            
     


        }
    }
}
  