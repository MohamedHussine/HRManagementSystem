using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Employee;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Service
{
    public class EmployeeService
    {
        IGeneralRepository<Employee> _employeeRepository;
        IMapper _mapper;
        public EmployeeService(IGeneralRepository<Employee> employeeRepository,IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }
        //get all
        public IEnumerable<GetAllEmployeeDto> GetEmployees()
        {
            var employees = _employeeRepository.GetAll().ToList();
            var res = _mapper.Map<IEnumerable<GetAllEmployeeDto>>(employees);
            return res;
        }
        //get by id 
        public async Task<GetByIdlEmployeeDto> GetEmployee(int id) {
            if (id <= 0) throw new Exception("Not valid");
            var employee =await  _employeeRepository.GetById(id);
            if (employee == null) return null;
            var res = _mapper.Map<GetByIdlEmployeeDto>(employee);
            return res; 
        }
        //insert new empolyee
        public async Task<int> AddEmployee(AddEmployeeDto dto)
        {
            var newEmpoyee = _mapper.Map<Employee>(dto);
            await _employeeRepository.Add(newEmpoyee);
            return newEmpoyee.Id;
           
        }
        //delate employee
        public async Task DeleteEmployee(int id) {
            if (id <= 0) throw new Exception("Not valid id");
            await _employeeRepository.Delete(id);

        }
        //update employee
        public async Task UpdateEmployee(UpdateEmployeeDto dto)
        {
            if(dto == null) throw new Exception("Not valid");
            var employee = _mapper.Map<Employee>(dto);
            if (employee == null) throw new Exception("Null");
            await _employeeRepository.Update(employee);
        }
        //is exist 
        public async Task<bool> EmployeeExisting(int id)
        {
            if (id <= 0) throw new Exception("Not valid");
            var res =await _employeeRepository.IsExist(id);
            return res;
        }
    }
}
