using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.LeaveType;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Mapping
{
    public class LeaveTypeProfile : Profile
    {
        public LeaveTypeProfile() {
            //map to get all
            CreateMap<LeaveType, GetAllLeaveTypeDto>().ReverseMap();
            //map to get by id
            CreateMap<LeaveType, GetLeaveTypeByIdDto>()
                .ForMember(dest => dest.TotalRequestsCount,
                       opt => opt.MapFrom(src => src.LeaveRequest != null ? 1 : 0))
                .ReverseMap();
            //map to add
            CreateMap<AddLeaveTypeDto, LeaveType>()
                .ForMember(dest=>dest.Id,opt=>opt.Ignore())
                .ReverseMap();
            //map to update
            CreateMap<UpdateLeaveTypeDto, LeaveType>().ReverseMap();

          
                
             
                
        
        
        
        }
    }
}
