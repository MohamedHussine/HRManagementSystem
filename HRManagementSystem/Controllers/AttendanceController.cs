using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Attendance;
using HRManagementSystem.Application.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace HRManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        AttendanceService _attendanceService;
        IMapper _mapper;
        public AttendanceController(AttendanceService attendanceService, IMapper mapper)
        {
            _attendanceService = attendanceService;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult Attendances() {

            var res = _attendanceService.Attendances();
            if (res == null) BadRequest("Not found data");
            return Ok(res);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Attendance(int id)
        {
            var res =await _attendanceService.Attendance(id);
            if (res == null) NotFound();
            return Ok(res);
        }
        [HttpPost]
        public async Task<IActionResult> Attendance(AddAttendanceDto dto)
        {
            if (!ModelState.IsValid) BadRequest(ModelState);
            await _attendanceService.AddAttendance(dto);
            return Ok("Add Successfullay");
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
           await _attendanceService.Delate(id);
            return Ok("Attendance is deleted");
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateAttendanceDto dto)
        {
            if (!ModelState.IsValid) BadRequest(ModelState);
            await _attendanceService.Update(dto);
            return Ok("Updated is Sucess");
        }


    }
}
