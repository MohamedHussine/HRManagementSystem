 using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Department;
using HRManagementSystem.Application.Service;
using HRManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HRManagementSystem.API.Controllers
{
    [Route("api/{controller}/{Action}")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        DepartmentService _departmentService;
        IMapper _mapper;
        public DepartmentController(DepartmentService departmentService,IMapper mapper)
        {
            _departmentService = departmentService;
            _mapper = mapper;

        }
        [HttpGet]
        public IActionResult Departments() { 
            var res = _departmentService.GetAllDepartments();
            if (res == null) return BadRequest("No Departments");
            return Ok(res);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Department(int id)
        {
            var res =await _departmentService.GetDepartment(id);
            if (res == null) return BadRequest("Department not found");
            return Ok(res);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id) {
            
           await _departmentService.DelateDepartment(id);
            return Ok("Delated is successfullay");
        }
        [HttpPost]
        public async Task<IActionResult> Department(AddDepartmentDto dto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            await _departmentService.AddDepartment(dto);
            return Ok($"Successfullay");
        }
        [HttpPut]
        public async Task<IActionResult> Department(int id, [FromBody] UpdateDepartmentDto dto)
        {
            var depIsExist = _departmentService.IsExist(id);
            if (!depIsExist) return Content($"Employee With {id} not found");
            await _departmentService.UpdateDepartment(id,dto);
            return Ok();
        }


            


        
    }
}
