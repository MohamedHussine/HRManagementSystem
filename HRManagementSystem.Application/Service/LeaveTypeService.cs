using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.LeaveType;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Service
{
    public class LeaveTypeService
    {
        ILeaveTypeRepository _leaveTypeRepository;
        IMapper _mapper;
        public LeaveTypeService(ILeaveTypeRepository leaveTypeRepository, IMapper mapper)
        {
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }
        //get all
        public IEnumerable<GetAllLeaveTypeDto> LeaveTypes()
        {
            var leavTypes = _leaveTypeRepository.GetAll();
            if(leavTypes == null)  return Enumerable.Empty<GetAllLeaveTypeDto>();
            var leaveTypesDto = _mapper.Map<IEnumerable<GetAllLeaveTypeDto>>(leavTypes);
            return leaveTypesDto;

        }
        //get by id
        public async Task<GetLeaveTypeByIdDto> LeaveType(int id)
        {
            if (id <= 0) new Exception("Not valid");
            var res =await _leaveTypeRepository.GetById(id);
            var leaveTypeDto = _mapper.Map<GetLeaveTypeByIdDto>(res);
            return leaveTypeDto;

        }
        //add leavType
        public async Task<int> AddLeaveType(AddLeaveTypeDto dto)
        {
            var newLeaveType = _mapper.Map<LeaveType>(dto);
            await _leaveTypeRepository.Add(newLeaveType);
            return newLeaveType.Id;
        }
        //update leaveType
        public async Task<bool> UpdateLeaveType(int id,UpdateLeaveTypeDto dto)
        {
            var leaveTypeExist =await _leaveTypeRepository.IsExist(id);
            if(!leaveTypeExist) return false;
            var newLeaveType = _mapper.Map<LeaveType>(dto);
            await _leaveTypeRepository.Update(newLeaveType);
            return true;
        }
        //delete leaveType
        public async Task<bool> DeleteLeaveType(int id)
        {
            var leavTypeExist =await _leaveTypeRepository.IsExist(id);
            if(!leavTypeExist) return false;
            await _leaveTypeRepository.Delete(id);
            return true;
        }


    }
}
