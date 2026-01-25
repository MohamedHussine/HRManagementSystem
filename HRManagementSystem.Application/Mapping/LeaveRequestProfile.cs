using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.LeaveRequest;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Mapping
{
    public class LeaveRequestProfile :Profile
    {
        public LeaveRequestProfile()
        {
            //map to get all
            CreateMap<LeaveRequest, GetAllLeaveRequestsDto>()
                .ForMember(dest=>dest.EmployeeName,opt=>opt.MapFrom(src=>$"{src.Employee.FirstName} {src.Employee.LastName}"))
                .ForMember(dest=>dest.LeaveTypeName,opt=>opt.MapFrom(src=>src.LeaveType.Name))
                .ForMember(dest=>dest.StartDate,opt=>opt.MapFrom(src=>src.StartDate.ToString("ddd/MM/yyyy")))
                .ForMember(dest=>dest.EndDate,opt=>opt.MapFrom(src=>src.EndDate.ToString("ddd/MM/yyyy")))
                .ForMember(dest=>dest.TotalDays,opt=>opt.MapFrom(src=>(src.EndDate-src.StartDate).Days+1))
                .ReverseMap();
            //map to get by id
            CreateMap<LeaveRequest, GetLeaveRequestsByIdDto>()
                .ForMember(dest=>dest.EmployeeId,opt=>opt.MapFrom(src=>src.Employee.Id))
                .ForMember(dest=>dest.EmployeeName,opt=>opt.MapFrom(src=>$"{src.Employee.FirstName} {src.Employee.LastName}"))
                .ForMember(dest=>dest.DepartmentName,opt=>opt.MapFrom(src=>src.Employee.Department.Name))
                .ForMember(dest=>dest.LeaveTypeName,opt=>opt.MapFrom(src=>src.LeaveType.Name))
                .ForMember(dest=>dest.TotalDays,opt=>opt.MapFrom(src=>(src.EndDate-src.StartDate).Days+1))
                .ReverseMap();
            //map to add
            CreateMap<AddLeaveRequestDto, LeaveRequest>()
                .ForMember(dest=>dest.Status,opt=>opt.MapFrom(src=>"Pending"))
                .ReverseMap();
            //map to update
            CreateMap<UpdateLeaveRequestDto, LeaveRequest>()
                .ForMember(dest=>dest.Id,opt=>opt.Ignore())
                .ReverseMap();
        }

    }
}
