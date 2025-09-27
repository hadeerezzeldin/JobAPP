using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using JopApp.Service.ServiceResponse;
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
           
                var result = await service.GetAll();
                if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Experience" });
                }
                if(result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Get All Experiences", deatils = result.Errors });
            }
                   
                return Ok(result.Data);
            
          
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
           
                var result = await service.GetById(id);
            if(!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Experience" });
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Get Experience By Id", deatils = result.Errors });
            }
               
                return Ok(result.Data);

            
           

        }
        [HttpPost("Add")]
        public async Task<IActionResult> AddExperience(AddExperienceDto addExperienceDto)
        {
           
              var result=  await service.AddExperience(addExperienceDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = " Experience Data Should not be null", deatils = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "User Not Found", deatils = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Add Experience", deatils = result.Errors });
            }
                return Ok(result.Data);
            
          
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateExperience(int id, UpdateExperienceDto updateExperienceDto)
        {
         
             var result=   await service.Update(id, updateExperienceDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Experience", deatils = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = " Invalid Data", deatils = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Update Experience", deatils = result.Errors });
            }
                return Ok(result.Data);
            
            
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
