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
    public class ResumeController : ControllerBase
    {
        private readonly IResumeService service;

        public ResumeController(IResumeService service)
        {
            this.service = service;
        }

        [HttpGet("All")]
        public async Task<IActionResult> GetAll()
        {
           
                var result = await service.GetAll();
            if (!result.IsSuccess)
            {
               if(result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
               if(result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Resumes For This User" });
                }
                return StatusCode(500, new { message = "Error Occured During Get All Resumes", deatils = result.Errors });
            }
                return Ok(result.Data);
            
           
        }

        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {

                var result = await service.GetById(id);
            if (!result.IsSuccess)
            {
                if(result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Resume With this  Id " });
                }
            }
                return Ok(result.Data);
          
        }


        [HttpPost("Add")]
        public async Task<IActionResult> Add(AddResumeDto addResumeDto)
        {
            
            var result = await service.AddResume(addResumeDto);
            if (!result.IsSuccess)
            {
               
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = " Resume Data Should not be null", deatils = result.Errors });
                }
                return StatusCode(500, new { message = "Error Occured During Add Resume", deatils = result.Errors });
            }
            return Ok(result.Data);
        }


        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id ,[FromBody] UpdateResumeDto updateResumeDto)
        {
             var result = await service.Update(id, updateResumeDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = " Resume Data Should not be null", deatils = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Resume With this  Id " });
                }
                if(result.Errors.Contains(ErrorTypes.InternalServerError))
                {
                    return BadRequest("Id is not match");
                }
                return StatusCode(500, new { message = "Error Occured During Update Resume, id is not correct", deatils = result.Errors });
            }
                return Ok(result.Data);
          
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id == null)
                {
                    return NotFound(new { message = $"There is No Resume With this {id}" });
                }
                await service.Delete(id);
               
                return Ok(new { message = "Resume Deleted Successfully" });
            }
          
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Delete Resume", deatils = ex.Message });
            }
        }
    }
}
