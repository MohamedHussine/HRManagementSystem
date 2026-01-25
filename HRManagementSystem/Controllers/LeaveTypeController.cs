using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.LeaveType;
using HRManagementSystem.Application.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveTypeController : ControllerBase
    {
        LeaveTypeService _typeService;
        public LeaveTypeController(LeaveTypeService typeService)
        {
            _typeService = typeService;
        }
        [HttpGet]
        public IActionResult LeaveTypes()
        {
            var res = _typeService.LeaveTypes();
            if (res == null) NotFound();
            return Ok(res);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> LeaveType(int id)
        {
            var res =await  _typeService.LeaveType(id);
            if (res == null) NotFound();
            return Ok(res);
        }
        [HttpPost]
        public  async Task<IActionResult> LeaveType(AddLeaveTypeDto dto)
        {
            if (!ModelState.IsValid) BadRequest(ModelState);
            await _typeService.AddLeaveType(dto);
            return Ok("Successfullay");
        }
        [HttpPut] 
        public async Task<IActionResult> LeaveType(int id, [FromBody]UpdateLeaveTypeDto dto)
        {
            if (!ModelState.IsValid) BadRequest(ModelState);
            await _typeService.UpdateLeaveType(id, dto);
            return Ok("Updated is success");

        }
        [HttpDelete]
        public async Task<IActionResult> DeleteLeaveType(int id)
        {
            await _typeService.DeleteLeaveType(id);
            return Ok();
        }


        
        
    }
}
