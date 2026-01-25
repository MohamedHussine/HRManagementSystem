using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Attendance;
using HRManagementSystem.Application.DTOs.Employee;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Mapping
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile() {
            //map to get all
            CreateMap<Employee, GetAllEmployeeDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src =>$"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.DepartmentName,opt=>opt.MapFrom(src=>src.Department.Name))
                .ForMember(dest => dest.JobTitle,opt =>opt.MapFrom(src=>src.Job.Title)).ReverseMap();
            //map to get one Employee
            CreateMap<Employee,GetByIdlEmployeeDto>()
                .ForMember(dest =>dest.FullName,opt=>opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest =>dest.JobTitle,opt=>opt.MapFrom(src=>src.Job.Title))
                .ForMember(dest =>dest.DepartmentName,opt=>opt.MapFrom(src=>src.Department.Name))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src =>
                src.Manager!=null? $"{src.Manager.FirstName} {src.Manager.LastName}" : "Manager Not found"))
                .ForMember(dest =>dest.RecentAttendances,opt =>opt.MapFrom(src=>src.Attendances.Take(5))).ReverseMap();
            CreateMap<Attendance, AttendanceDto>();
            //map to add new employee
            CreateMap<AddEmployeeDto,Employee>().ReverseMap();
            //map to update employee 
            CreateMap<UpdateEmployeeDto,Employee>().ReverseMap();

              
        
        
        }
    }
}
