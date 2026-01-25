using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Payroll;
using HRManagementSystem.Application.Service;
using HRManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollController : ControllerBase
    {
        PayrollService _payrollService;
        IMapper _mapper;
        public PayrollController(PayrollService payrollService, IMapper mapper)
        {
            _payrollService = payrollService;
            _mapper = mapper;
        }
        [HttpGet]
        public  IActionResult Payroll()
        {
            var res = _payrollService.Payrolls();
            if(res == null) NotFound();
            return Ok(res);
        }
        [HttpGet("{id}")]
        public IActionResult Payroll(int id)
        {
            var res = _payrollService.Payroll(id);
            if(res == null) NotFound();
            return Ok(res);
        }
        [HttpPost]
        public async Task<IActionResult> Payroll(AddPayrollDto dto)
        {
            if (!ModelState.IsValid) BadRequest(ModelState);
            await _payrollService.AddPayroll(dto);
            return Ok("Add success");
        }
        [HttpPut]
        public async Task<IActionResult> Payroll([FromBody] UpdatePayrollDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _payrollService.UpdatePayroll(dto);
            return Ok("Payroll is updated");
        }
        [HttpDelete]
        public async Task<IActionResult> DeletePayroll(int id)
        {
            await _payrollService.DeletePayroll(id);
            return Ok("Deleted is success");
        }


    }
}
