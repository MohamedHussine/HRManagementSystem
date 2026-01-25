using System.Threading.Tasks;
using AutoMapper;
using HRManagementSystem.Application.DTOs.Job;
using HRManagementSystem.Application.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        JobService _jobService;
        IMapper _mapper;
        public JobController(JobService jobService, IMapper mapper)
        {
            _jobService = jobService;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult Jobs()
        {
            var res = _jobService.Jobs();
            if(res == null) NotFound();
            return Ok(res);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Job(int id)
        {
            var res =await _jobService.Job(id);
            if(res == null) NotFound();
            return Ok(res);
        }
        [HttpPost]
        public async Task<IActionResult> Job([FromBody] AddJobDto dto)
        {
            if (!ModelState.IsValid) BadRequest(ModelState);
            await _jobService.AddJob(dto);
            return Ok("Job Add Successfullay");
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
           await _jobService.DeleteJob(id);
            return Ok("Deleted Success");
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateJobDto dto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            await _jobService.Update(dto);
            return Ok("Success ");
        }

    }
}
