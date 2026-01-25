using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Department;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Mapping
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile() {
            //map to get all departments
            CreateMap<Department, GetAllDepartmentDto>()
                .ForMember(dest => dest.ManagerName, opt =>
                opt.MapFrom(src => src.Employees.FirstOrDefault(e => e.Id == src.ManagerId) != null
                ? $"{src.Employees.FirstOrDefault(e => e.Id == src.ManagerId).FirstName} {src.Employees.FirstOrDefault(e => e.Id == src.ManagerId).LastName}"
                : "No Manager Assigned"))
                .ForMember(dest=>dest.TotalEmployees,opt=>opt.MapFrom(src=>src.Employees.Count))
                .ReverseMap();
            //map to get by id
            CreateMap<Department,GetDpartmentByIdDto>().ForMember(dest => dest.ManagerName, opt =>
                opt.MapFrom(src => src.Employees.FirstOrDefault(e => e.Id == src.ManagerId) != null
                ? $"{src.Employees.FirstOrDefault(e => e.Id == src.ManagerId).FirstName} {src.Employees.FirstOrDefault(e => e.Id == src.ManagerId).LastName}"
                : "No Manager Assigned"))
                .ForMember(dest => dest.TotalEmployees, opt => opt.MapFrom(src => src.Employees.Count))
                .ReverseMap();
            //map to add 
            CreateMap<AddDepartmentDto, Department>().ReverseMap();
            //map to update
            CreateMap<UpdateDepartmentDto, Department>().ReverseMap();









        }
    }
}
