using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Attendance;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Service
{
    public class AttendanceService
    {
        IAttendanceRepository _attendanceRepository;
        IMapper _mapper;
        
        public AttendanceService(IAttendanceRepository attendanceRepository, IMapper mapper)
        {
            _attendanceRepository = attendanceRepository;
            _mapper = mapper;
        }
        //all attendances 
        public IEnumerable<GetAllAttendanceDto> Attendances()
        {
            var attendance = _attendanceRepository.GetAll();
            var res =_mapper.Map<IEnumerable<GetAllAttendanceDto>>(attendance);
            return res;
        }
        //get by id
        public async Task<GetAttendanceByIdDto> Attendance(int id)
        {
            if (id >= 0) new Exception("Not valid");
            var attendance =await _attendanceRepository.GetById(id);
            if(attendance == null) return null;
            var res = _mapper.Map<GetAttendanceByIdDto>(attendance);
            return res;

        }
        //add new attendance 
        public async Task<int> AddAttendance(AddAttendanceDto dto)
        {
            var newAttendance = _mapper.Map<Attendance>(dto);
            if (newAttendance == null) new Exception("Not found");
            await _attendanceRepository.Add(newAttendance);
            return newAttendance.Id;
        }
        public async Task Delate(int id)
        {
            if (id <= 0) new Exception("Not valid");
            await _attendanceRepository.Delete(id);
        }
        public async Task<bool> Update(UpdateAttendanceDto dto)
        {
            var attendanceExisting = _attendanceRepository.IsExist(dto.Id);
            if (attendanceExisting == null) return false;
            var newAttendance = _mapper.Map<Attendance>(dto);
            await _attendanceRepository.Update(newAttendance);
            return true;
        }

    }
}
