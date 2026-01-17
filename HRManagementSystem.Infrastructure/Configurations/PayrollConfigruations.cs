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
    public class PayrollConfigruations : IEntityTypeConfiguration<Payroll>
    {
        public void Configure(EntityTypeBuilder<Payroll> builder)
        {
            builder.ToTable("Payrolls");
            builder.Property(p => p.BasicSalary).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Allowances).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Deductions).HasColumnType("decimal(18,2)");
            builder.Property(p => p.NetSalary).HasColumnType("decimal(18,2)");
            //Relationship
            builder.HasOne(p => p.Employee)
                  .WithMany(e => e.Payrolls)
                  .HasForeignKey(p => p.EmployeeId);
           // Seeding Data
            builder.HasData(
             new Payroll { Id = 1, EmployeeId = 1, BasicSalary = 10000, Allowances = 1000, Deductions = 500, NetSalary = 10500, PaymentDate = DateTime.Now }
            );

        }
    }
}
