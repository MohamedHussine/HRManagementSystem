using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Department;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Service
{
    public class DepartmentService
    {
        IGeneralRepository<Department> _departmentRepository;
        IMapper _mapper;
        public DepartmentService(IGeneralRepository<Department> departmentRepository,IMapper mapper) {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }
        //Get departments
        public IEnumerable<GetAllDepartmentDto> GetAllDepartments() {

            var departments = _departmentRepository.GetAll().ToList();
            var res = _mapper.Map<IEnumerable<GetAllDepartmentDto>>(departments);
            return res;
        }
        //get department by id
        public async Task<GetDpartmentByIdDto> GetDepartment(int id)
        {
            if (id <= 0) throw new Exception("Id not valid");
            var department =await _departmentRepository.GetById(id);
            var res = _mapper.Map<GetDpartmentByIdDto>(department);
            return res;
        }
        public async Task<int> AddDepartment(AddDepartmentDto dto)
        {
            if (dto == null) throw new Exception("Not valid");
            var NewDepartment = _mapper.Map<Department>(dto);
            await _departmentRepository.Add(NewDepartment);
            return NewDepartment.Id;
        }
        //update
        public async Task UpdateDepartment(int id,UpdateDepartmentDto dto)
        {
            if (id <= 0) throw new Exception("Not valid");
            var existDepartment = _departmentRepository.GetById(id);
            if (existDepartment == null) throw new Exception(null);
            var res = await _mapper.Map(dto, existDepartment);
            res.UpdateAt = DateTime.Now;

        }
        //delate
        public async Task<bool> DelateDepartment(int id)
        {
            var depIsExist =await _departmentRepository.IsExist(id);
            if (!depIsExist) return false;
            await _departmentRepository.Delete(id);
            return true;

        }
        public bool IsExist(int id)
        {
            var res = _departmentRepository.IsExist(id);
            if (res != null) return true;
            return false;
        }
        
    }
}
