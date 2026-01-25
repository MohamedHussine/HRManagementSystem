using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Attendance;
using HRManagementSystem.Application.DTOs.Payroll;
using HRManagementSystem.Application.Interfaces;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Service
{
    public class PayrollService
    {
        IPayrollRepository _payrollRepository;
        IMapper _mapper;
        public PayrollService(IPayrollRepository payrollRepository, IMapper mapper)
        {
            _payrollRepository = payrollRepository;
            _mapper = mapper;
        }
        //get all
        public IEnumerable<GetAllPayrollDto> Payrolls()
        {
            var payrolls = _payrollRepository.GetAll();
            if(payrolls == null) return Enumerable.Empty<GetAllPayrollDto>();
            var payrollsDto = _mapper.Map<IEnumerable<GetAllPayrollDto>>(payrolls);
            return payrollsDto;
        }
        //get by id
        public async Task<GetPayrollByIdDto> Payroll(int id)
        {
            if (id <= 0) new Exception("Not valid");
            var payroll =await _payrollRepository.GetById(id);
            if (payroll == null) return null;
            var payrollDto = _mapper.Map<GetPayrollByIdDto>(payroll);
            return payrollDto;
        }
        //add payroll
        public async Task<int> AddPayroll(AddPayrollDto dto)
        {
            if(dto == null) return 0;
            var newPayroll = _mapper.Map<Payroll>(dto);
            await _payrollRepository.Add(newPayroll);
            return newPayroll.Id;
        }
        //update payroll
        public async Task<bool> UpdatePayroll(UpdatePayrollDto dto)
        {
            var payroll = _payrollRepository.GetById(dto.Id);
            if (payroll == null) return false;
            var newPayroll = _mapper.Map<Payroll>(payroll);
            await _payrollRepository.Update(newPayroll);
            return true;
        }
        //delete 
        public async Task<bool> DeletePayroll(int id)
        {
            if (id <= 0) new Exception("Not valid");
            var payrollExist =await _payrollRepository.IsExist(id);
            if(!payrollExist) return false;
            await _payrollRepository.Delete(id);
            return true;  

        }


    }
}
