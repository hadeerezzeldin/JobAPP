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
    public class ExperienceController : ControllerBase
    {
        private readonly IExperienceService service;

        public ExperienceController(IExperienceService service)
        {
            this.service = service;
        }
        [HttpGet("All")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await service.GetAll();
                if (result == null || !result.Any())
                    return NotFound();
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Get All Experiences", deatils = ex.Message });
            }
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var experience = await service.GetById(id);
                if (experience == null) return NotFound();
                return Ok(experience);

            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Get Experience By Id", deatils = ex.Message });
            }

        }
        [HttpPost("Add")]
        public async Task<IActionResult> AddExperience(AddExperienceDto addExperienceDto)
        {
            try
            {
                if (addExperienceDto == null)
                    return BadRequest("Experience data is null");
                await service.AddExperience(addExperienceDto);
                return Ok(addExperienceDto);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Add Experience", deatils = ex.Message });
            }
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateExperience(int id, UpdateExperienceDto updateExperienceDto)
        {
            try
            {
                if (updateExperienceDto == null)
                    return BadRequest("Updated Dto should not be Null");
                await service.Update(id, updateExperienceDto);
                return Ok(updateExperienceDto);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Add Experience", deatils = ex.Message });
            }
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await service.DeleteExperience(id);
                return Ok(new { message = "Deleted Success" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Delete Experience", deatils = ex.Message });
            }
        }
    }
}
