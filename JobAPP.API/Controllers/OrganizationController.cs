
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
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationService service;

        public OrganizationController(IOrganizationService service)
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
                    return NotFound(new { message = "There is No Organization" });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Get All Organizations", deatils = result.Errors });
            }
                return Ok(result.Data);
            
         
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
           
                var result = await service.GetOrganizationById(id);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Organization" });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Get Organization By Id", deatils = result.Errors });
            }
                return Ok(result.Data);
           
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddOrganization(AddOrganizationDto addOrganizationDto)
        {
          
             var result =   await service.AddOrganization(addOrganizationDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest("Organization Data is required,Should not be null");
                }
               
                return StatusCode(500, new { message = "Error Occured During Add Organization", deatils = result.Errors });
            }
                return Ok(result.Data);
            
        
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateOrganization(int id, UpdateOrganizationDto updateOrganizationDto)
        {
           
              var result=  await service.UpdateOrganization(id, updateOrganizationDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Organization" });
                }
               
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = "Validation Error", details = result.Errors });

                }
                return StatusCode(500, new { message = "Error Occured During Update Organization", deatils = result.Errors });
            }
                return Ok(result.Data);
           

           

            }
        
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id == null)
                    return BadRequest($"There is No Organization with this {id}");
                await service.DeleteOrganization(id);
                return Ok(new { message = "Deleted Success" });
            }
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();

            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Delete Organization", deatils = ex.Message });
            }
        }
    }
}
