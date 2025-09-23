using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EducationController : ControllerBase
    {
        private readonly IEducationService service;
        private readonly JobAppContext context;

        public EducationController(IEducationService service, JobAppContext context)
        {
            this.service = service;
            this.context = context;
        }

        [Authorize]
        [HttpGet("All")]
        public async Task<IActionResult> GetAll()
        {
            //var userId = User.FindFirst("id")?.Value;

            var result = await service.GetAllEducationsAsync();
            if (result == null || !result.Any())
                return NotFound("There is No Education");
            return Ok(result);

        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetById(id);
            if (result == null)
                return NotFound($"There is No Education with Id={id}");
                return Ok(result);
        }
        [Authorize]
        [HttpPost("Add")]
        public async Task<IActionResult> AddEducation([FromBody]AddEductionDto addEductionDto)
        {
          
            if (addEductionDto == null)
                return BadRequest("Education data is null");
            await service.AddEducationAsync(addEductionDto);
            return Ok(addEductionDto);
        }
        [Authorize]
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateEducation(int id , UpdateEductionDto updateEductionDto)
        {
            if (updateEductionDto == null)
                return BadRequest("Uupdated Dto should not be Null");
            await service.UpdateEducationAsync(id, updateEductionDto);
            return Ok(updateEductionDto);
        }


        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await service.GetById(id);
            if (entity == null)
                return NotFound($"There is No Education with Id={id}");
            await service.DeleteEducationAsync(id);
            return Ok(new {message="Deleted Success"});
        }

    }
}
