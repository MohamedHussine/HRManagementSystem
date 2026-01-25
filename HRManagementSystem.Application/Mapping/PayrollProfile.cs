using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Payroll;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Mapping
{
    public class PayrollProfile:Profile
    {
        public PayrollProfile()
        {
            //map to get all
            CreateMap<Payroll, GetAllPayrollDto>()
                .ForMember(dest=>dest.EmployeeName,opt=>opt.MapFrom(src=>$"{src.Employee.FirstName} {src.Employee.LastName}"))
                .ForMember(dest=>dest.PaymentDate,opt=>opt.MapFrom(src=>src.PaymentDate.ToString("dd/MM/yyyy")))
                .ReverseMap();
            //map to get by id
            CreateMap<Payroll,GetPayrollByIdDto>()
                .ForMember(dest=>dest.EmployeeId,opt=>opt.MapFrom(src=>src.Employee.Id))
                .ForMember(dest=>dest.EmployeeFullName,opt=>opt.MapFrom(src=>$"{src.Employee.FirstName} {src.Employee.LastName}"))
                .ForMember(dest=>dest.DepartmentName,opt=>opt.MapFrom(src=>$"{src.Employee.Department.Name}"))
                .ForMember(dest=>dest.JobTitle,opt=>opt.MapFrom(src=>src.Employee.Job.Title))
                .ReverseMap();
            //map to add payroll
            CreateMap<AddPayrollDto, Payroll>()
                .ForMember(dest=>dest.NetSalary,opt=>opt.MapFrom(src=>$"{(src.BasicSalary + src.Allowances)-src.Deductions}"))
                .ReverseMap();
            //map to update
            CreateMap<UpdatePayrollDto, Payroll>()
                .ForMember(dest=>dest.Id,opt=>opt.Ignore())
                .ForMember(dest=>dest.NetSalary,opt=>opt.MapFrom(src=>(src.BasicSalary+src.Allowances-src.Deductions)))
                .ReverseMap();

        }
    }
}
