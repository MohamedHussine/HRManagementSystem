using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Job;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Mapping
{
    public class JobProfile : Profile
    {
        public JobProfile() {
            //map to get all
            CreateMap<Job,GetAllJobsDto>()
                .ForMember(dest=>dest.SalaryRange,opt=>opt.MapFrom(src=> $"{src.MinSalery:n0}-{src.MaxSalery:n0}"))
                .ReverseMap();
            //map to get by id
            CreateMap<Job, GetByIdJobDto>()
                .ForMember(dest=>dest.AverageSalary,opt=>opt.MapFrom(src=>$"{((src.MaxSalery)+(src.MaxSalery))/2}"))
                .ReverseMap();
            //map to add new job
            CreateMap<AddJobDto, Job>().ReverseMap();
            //map to update 
            CreateMap<UpdateJobDto,Job>().ReverseMap();
                
                
        
        
        
        }
    }
}
