using System.Threading.Tasks;
using HRManagementSystem.Application.DTOs.Employee;
using HRManagementSystem.Application.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRManagementSystem.API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        EmployeeService _employeeService;
        public EmployeeController(EmployeeService employeeService) {
            _employeeService = employeeService;
        }
        [HttpPost]
        public async Task<IActionResult> Employee(AddEmployeeDto dto)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            await _employeeService.AddEmployee(dto);
            return Ok("Successfullay");
        }
        [HttpGet]
        public async Task<IActionResult> Employees()
        {
            var res = _employeeService.GetEmployees();
            return Ok(res);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Employee(int id) {
            
            var res =await _employeeService.GetEmployee(id);
            return Ok(res);
        }
        [HttpPut]
        public async Task<IActionResult> Update(int id,[FromBody] UpdateEmployeeDto dto)
        {
           var empIsExist =await _employeeService.EmployeeExisting(id);
           if (!empIsExist) return Content($"Employee With {id} not found");
           await _employeeService.UpdateEmployee(dto);
           return Ok();
        }
    }
}
