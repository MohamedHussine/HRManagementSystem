
using System.Diagnostics;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Infrastructure.Data;
using HRManagementSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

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
                option.UseSqlServer(builder.Configuration.GetConnectionString("CS"))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                .LogTo(log => Debug.WriteLine(log), LogLevel.Information)
                .EnableSensitiveDataLogging(true);
            });
            //====================================
            //============ Register repository for  Models ========
            builder.Services.AddScoped(typeof(IGeneralRepository<>),typeof(GeneralRepository<>));
            //===================================
            //==================Using Automapper =======
            
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
