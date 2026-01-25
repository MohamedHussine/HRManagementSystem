using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Attendance;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Mapping
{
    public class AttendanceProfile : Profile
    {
        public AttendanceProfile() {
            //map to get all
            CreateMap<Attendance, GetAllAttendanceDto>()
                .ForMember(dest =>dest.EmployeeFullName,opt=>
                 opt.MapFrom(src=>$"{src.Employee.FirstName} {src.Employee.LastName}"))
                .ForMember(dest=>dest.Date,opt=>opt.MapFrom(src=>src.Date.ToString("yyyy-MM-dd")))
                .ForMember(dest=>dest.TotalHours,opt=>opt.MapFrom(src=>(src.CheckOut - src.CheckIn).TotalHours))
                .ReverseMap();
            //map to get one
            CreateMap<Attendance, GetAttendanceByIdDto>()
                .ForMember(dest =>dest.EmployeeName,opt=>opt.MapFrom(src=>$"{src.Employee.FirstName} {src.Employee.LastName}"))
                .ForMember(dest=>dest.DepartmentName,opt=>opt.MapFrom(src=>src.Employee.Department.Name))
                .ForMember(dest=>dest.WorkDurationMinutes,opt=>opt.MapFrom(src=>(src.CheckOut-src.CheckIn).TotalMinutes))
                .ForMember(dest=>dest.IsLate,opt=>opt.MapFrom(src=>src.CheckIn.TimeOfDay>new TimeSpan(9,0,0)))
                .ReverseMap();
            //map to add attendance
            CreateMap<AddAttendanceDto, Attendance>()
                .ForMember(dest=>dest.Employee,opt=>opt.Ignore())
                .ReverseMap();
            //map to update
            CreateMap<UpdateAttendanceDto, Attendance>()
                .ForMember(dest=>dest.Id,opt=>opt.Ignore())
                .ReverseMap();
                

        
        
        
        
        }
    }
}
