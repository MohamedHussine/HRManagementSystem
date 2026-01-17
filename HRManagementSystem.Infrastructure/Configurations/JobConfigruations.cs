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
    public class JobConfigruations : IEntityTypeConfiguration<Job>
    {
        public void Configure(EntityTypeBuilder<Job> builder)
        {
            builder.ToTable("Jobs");
            builder.Property(j => j.Title).IsRequired().HasMaxLength(100);
            // Seeding 3 Jobs
            builder.HasData(
                new Job { Id = 1, Title = "Software Engineer", MinSalery = 8000, MaxSalery = 20000 },
                new Job { Id = 2, Title = "HR Manager", MinSalery = 6000, MaxSalery = 15000 },
                new Job { Id = 3, Title = "Accountant", MinSalery = 5000, MaxSalery = 12000 }
            );
        }
    }
}
