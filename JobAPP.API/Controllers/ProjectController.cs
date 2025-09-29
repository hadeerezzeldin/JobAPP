using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using JopApp.Service.ServiceResponse;
using JopApp.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService service;

        public ProjectController(IProjectService service)
        {
            this.service = service;
        }
        [HttpGet("All")]
        public async Task<IActionResult> GetAll()
        {
           
              var result = await service.GetAllProjects();
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = " User ID Should not be null", deatils = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Get All Project", deatils = result.Errors });
            }


                return Ok(result.Data);
            
          
            
        }



        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody]AddProjectsDto addProjectsDto)
        {
                var result = await service.AddAsync(addProjectsDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = " Project Data Should not be null", deatils = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Add Project", deatils = result.Errors });
            }
                return Ok(result.Data);
            
         
        }
    }
}
