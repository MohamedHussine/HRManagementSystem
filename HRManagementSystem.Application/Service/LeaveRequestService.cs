using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.LeaveRequest;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Service
{
    public class LeaveRequestService
    {
        ILeaveRequestRepository _leaveRequestRepository;
        IMapper _mapper;
        public LeaveRequestService(ILeaveRequestRepository leaveRequestRepository, IMapper mapper)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _mapper = mapper;
        }
        //get all
        public IEnumerable<GetAllLeaveRequestsDto> leaveRequests()
        {
            var leaveRequests = _leaveRequestRepository.GetAll();
            if(leaveRequests == null) return Enumerable.Empty<GetAllLeaveRequestsDto>();
            var leaveRequestsDto = _mapper.Map<IEnumerable<GetAllLeaveRequestsDto>>(leaveRequests);
            return leaveRequestsDto;
        }
        //get by id
        public async Task<GetLeaveRequestsByIdDto> LeaveRequest(int id)
        {
            if (id <= 0) new Exception("Not valid");
            var leaveRequest =await _leaveRequestRepository.GetById(id);
            if (leaveRequest == null) return null;
            var leaveRequestDto = _mapper.Map<GetLeaveRequestsByIdDto>(leaveRequest);
            return leaveRequestDto;
        }
        //add new leaveRequest
        public async Task<int> AddLeaveRequest(AddLeaveRequestDto dto)
        {
            var newLeaveRequest = _mapper.Map<LeaveRequest>(dto);
            await _leaveRequestRepository.Add(newLeaveRequest);
            return newLeaveRequest.Id;
        }
        //update leaveRequest
        public async Task<bool> UpdateLeaveRequest(int id,UpdateLeaveRequestDto dto)
        {
            var leaveRequest =await _leaveRequestRepository.IsExist(id);
            if(!leaveRequest) return false;
            var newLeavRequest = _mapper.Map<LeaveRequest>(dto);
            await _leaveRequestRepository.Update(newLeavRequest);
            return true;

        }
        //delete
        public async Task<bool> DeleteLeaveRequest(int id)
        {
            var leaveRequestExist =await _leaveRequestRepository.IsExist(id);
            if(!leaveRequestExist) return false;
            await _leaveRequestRepository.Delete(id);
            return true;
        }

    }
}
