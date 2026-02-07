using System.Diagnostics;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Application.Mapping;
using HRManagementSystem.Application.Service;
using HRManagementSystem.Infrastructure.Data;
using HRManagementSystem.Infrastructure.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace HRManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //============ Register DB=============
            builder.Services.AddDbContext<Context>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("CS"),
                    b => b.MigrationsAssembly("HRManagementSystem.Infrastructure"))    
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
                .LogTo(log => Debug.WriteLine(log), LogLevel.Information)
                .EnableSensitiveDataLogging(true);
            });



            //====================================
            //============ Register repository for  Models ========
            builder.Services.AddScoped(typeof(IGeneralRepository<>),typeof(GeneralRepository<>));
            builder.Services.AddScoped<IJobRepository, JobRepository>();
            builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            builder.Services.AddScoped<IPayrollRepository, PayrollRepository>();
            builder.Services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
            builder.Services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            //===================================
            //==================Using Automapper =======
            builder.Services.AddAutoMapper(typeof(Program));
            builder.Services.AddAutoMapper(typeof(DepartmentProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(EmployeeProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(PayrollProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(LeaveTypeProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(LeaveRequestProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(JobProfile).Assembly);
            // Add services to the container.
            builder.Services.AddScoped<EmployeeService>();
            builder.Services.AddScoped<DepartmentService>();
            builder.Services.AddScoped<JobService>();
            builder.Services.AddScoped<AttendanceService>();
            builder.Services.AddScoped<PayrollService>();
            builder.Services.AddScoped<LeaveRequestService>();
            builder.Services.AddScoped<LeaveTypeService>();
            //=============================================

            builder.Services.AddControllers();
            // ضيف السطر ده كمان عشان Swagger يشتغل مع الـ Endpoints
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            // تفعيل الـ Middleware
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }



            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
