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
            try
            {
                var result = await service.GetAll();
                if (result == null || result.Count == 0)
                {
                    return NotFound(new { message = "There is No Resumes For This User" });
                }
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {

               return StatusCode(500, new { message = "Error Occured During Get All Resumes", deatils = ex.Message });
            }
        }

        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await service.GetById(id);
                if (result == null)
                {
                    return NotFound(new { message = "There is No Resume With this  Id " });
                }
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Get All Resumes", deatils = ex.Message });
            }
        }


        [HttpPost("Add")]
        public async Task<IActionResult> Add(AddResumeDto addResumeDto)
        {
            if (addResumeDto == null)
            {
                return BadRequest();
            }
            var result = await service.AddResume(addResumeDto);
            return Ok(result);
        }


        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id ,[FromBody] UpdateResumeDto updateResumeDto)
        {
            try
            {
                var result = await service.Update(id, updateResumeDto);
                if(id== null || updateResumeDto == null)
                {
                    return BadRequest(new { message = " Resume Data Should not be null" });
                }
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Update Resume", deatils = ex.Message });
            }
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
