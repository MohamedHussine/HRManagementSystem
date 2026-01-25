using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.LeaveRequest;
using HRManagementSystem.Application.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        LeaveRequestService _requestService;
        IMapper _mapper;
        public LeaveRequestController(LeaveRequestService leaveRequest,IMapper mapper)
        {
            _requestService = leaveRequest; 
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult LeaveRequests()
        {
            var res = _requestService.leaveRequests();
            return Ok(res);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> LeaveRequest(int id)
        {
            var res =await _requestService.LeaveRequest(id);
            if (res == null) NotFound();
            return Ok(res);

        }
        [HttpPost]
        public async Task<IActionResult> LeaveRequest(AddLeaveRequestDto dto)
        {
            if (!ModelState.IsValid) BadRequest(ModelState);
            await _requestService.AddLeaveRequest(dto);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> LeaveRequest(int id,[FromBody] UpdateLeaveRequestDto dto)
        {
            if (!ModelState.IsValid) BadRequest(ModelState);
            await _requestService.UpdateLeaveRequest(id, dto);
            return Ok("Updated is success");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteLeaveRequest(int id)
        {
            await _requestService.DeleteLeaveRequest(id);
            return Ok();

        }


    }
}
