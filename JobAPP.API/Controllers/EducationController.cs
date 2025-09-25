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
          

            var result = await service.GetAllEducationsAsync();
            if (result == null || !result.Any())
                return NotFound("There is No Education");
            return Ok(result);

        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await service.GetById(id);
                if (result == null)
                    return NotFound($"There is No Education with Id={id}");
                return Ok(result);
            }
            catch (UnauthorizedAccessException exx)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error Occured During GetByID", deatils = ex.Message });


            }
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
            try
            {
                if (updateEductionDto == null)
                    return BadRequest("Uupdated Request should not be Null");
                await service.UpdateEducationAsync(id, updateEductionDto);
                return Ok(updateEductionDto);

            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error Occured During Update", deatils = ex.Message });


            }
        }


        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                //var entity = await service.GetById(id);
                //if (entity == null)
                //    return NotFound($"There is No Education with Id={id}");
                await service.DeleteEducationAsync(id);
                return Ok(new { message = "Deleted Success" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error Occured During Delete", deatils = ex.Message });


            }
        }

    }
}
