using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Job;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Service
{    
   public  class JobService
   {
        IJobRepository _jobRepository;
        IMapper _mapper;
        public JobService(IJobRepository jobRepository, IMapper mapper)
        {
            _jobRepository = jobRepository;
            _mapper = mapper;
        }
        //get all
        public IEnumerable<GetAllJobsDto> Jobs()
        {
            var jobs = _jobRepository.GetAll();
            if (jobs == null) return Enumerable.Empty<GetAllJobsDto>();
            var res = _mapper.Map<IEnumerable<GetAllJobsDto>>(jobs);
            return res;
        }
        //get job
        public async Task<GetByIdJobDto> Job(int id)
        {
            if (id <= 0) new Exception("Not valid");
            var job =await _jobRepository.GetById(id);
            if (job == null) return null;
            var res = _mapper.Map<GetByIdJobDto>(job);
            return res;
        }
        //add job
        public async Task<int> AddJob(AddJobDto dto)
        {
            var newJob = _mapper.Map<Job>(dto);
            await _jobRepository.Add(newJob);
          
            return newJob.Id;
        }
        //delete job
        public async Task<bool> DeleteJob(int id)
        {
            var job = _jobRepository.IsExist(id);
            if (job == null) return false;
            await _jobRepository.Delete(id);
            return true;
        }
        public async Task<bool> Update(UpdateJobDto dto)
        {
            var jobExist =await _jobRepository.IsExist(dto.Id);
            if(!jobExist) return false;
            var newJob =  _mapper.Map<Job>(dto);
            await _jobRepository.Update(newJob);
            return true;

        }
   }
}
