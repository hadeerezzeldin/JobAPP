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
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound();
                }
              
                return StatusCode(500, new { message = "Error Occured During Get All Project", deatils = result.Errors });
            }
                return Ok(result.Data);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
           
                var result = await service.GetProjectById(id);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest("Invalid Data");
                }
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Project With this  Id " });
                }
               
                return StatusCode(500, new { message = "Error Occured During Get Project", deatils = result.Errors });
            }

                return Ok(result.Data);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody]AddProjectsDto addProjectsDto)
        {
                var result = await service.AddAsync(addProjectsDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = " Project Data Should not be null", deatils = result.Errors });
                }
               
                return StatusCode(500, new { message = "Error Occured During Add Project", deatils = result.Errors });
            }
                return Ok(result.Data);
            
         
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody]UpdateProjectDto updateProjectDto)
        {
           
                var result = await service.UpdateProject(id, updateProjectDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Project With this  Id " });
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = " Project Data Should not be null", deatils = result.Errors });
                }
              
                return StatusCode(500, new { message = "Error Occured During Update Project", deatils = result.Errors });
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
                    return BadRequest($"There is No Project with this {id}");
                }
                await service.DeleteProject(id);
                return Ok(new { message = "Project Deleted Successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error Occured During Delete Project", deatils = ex.Message });
                //throw;
            }
        }
    
    }
}
