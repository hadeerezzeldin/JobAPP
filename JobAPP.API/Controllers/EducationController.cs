using System.Linq;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using JopApp.Service.ServiceResponse;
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
           if(!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Education" });
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Get All Educations", deatils = result.Errors });
            }
            return Ok(result.Data);

        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetById(id);
                if (!result.IsSuccess)
                {
                    if (result.Errors.Contains(ErrorTypes.NotFound))
                    {
                        return NotFound(new { message = "There is No Education" });
                    }
                    if (result.Errors.Contains(ErrorTypes.ValidationError))
                    {
                        return Unauthorized();
                    }
                    return StatusCode(500, new { message = "Error Occured During Get All Educations", deatils = result.Errors });
                }
                return Ok(result.Data);
            
         
        }
        [Authorize]
        [HttpPost("Add")]
        public async Task<IActionResult> AddEducation([FromBody]AddEductionDto addEductionDto)
        {
          
            //if (addEductionDto == null)
            //    return BadRequest("Education data is null");
           var result = await service.AddEducationAsync(addEductionDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = "Invalid Data", details = result.Errors });
                }
                if(result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "User Not Found" });
                }
                return StatusCode(500, new { message = "Error Occured During Add Education", deatils = result.Errors });
            }
            return Ok(result.Data);
        }
        [Authorize]
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateEducation(int id , UpdateEductionDto updateEductionDto)
        {
            
                //if (updateEductionDto == null)
                //    return BadRequest("Uupdated Request should not be Null");
               var result = await service.UpdateEducationAsync(id, updateEductionDto);
                if(!result.IsSuccess)
                {
                    if (result.Errors.Contains(ErrorTypes.ValidationError))
                    {
                        return BadRequest(new { message = "Invalid Data", details = result.Errors });
                    }
                    if (result.Errors.Contains(ErrorTypes.NotFound))
                    {
                        return NotFound(new { message = "User Not Found" });
                    }
                    return StatusCode(500, new { message = "Error Occured During Update Education", deatils = result.Errors });
            }
                return Ok(result.Data);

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
