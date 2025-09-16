using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EducationController : ControllerBase
    {
        private readonly IEducationService service;

        public EducationController(IEducationService service)
        {
            this.service = service;
        }


        [HttpGet("All")]
        public async Task<IActionResult> GetAll()
        {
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

        [HttpPost("Add")]
        public async Task<IActionResult> AddEducation(AddEductionDto addEductionDto)
        {
            if (addEductionDto == null)
                return BadRequest("Education data is null");
            await service.AddEducationAsync(addEductionDto);
            return Ok(addEductionDto);
        }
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
            await service.DeleteEducationAsync(id);
            return Ok(new {message="Deleted Success"});
        }

    }
}
