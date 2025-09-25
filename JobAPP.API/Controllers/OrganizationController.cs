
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
            try
            {
                var result = await service.GetAll();
                if (result == null || !result.Any())
                    return NotFound("There is No Organization");
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
                throw;
            }
            catch (Exception ex)
            {

              return StatusCode(500, new { message = "Error Occured During Get All Organizations", deatils = ex.Message });
            }
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await service.GetOrganizationById(id);
                if (result == null)
                    return NotFound($"There is No Organization with Id={id}");
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
               
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Get Organization By Id", deatils = ex.Message });
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddOrganization(AddOrganizationDto addOrganizationDto)
        {
            try
            {
                if (addOrganizationDto == null)
                    return BadRequest("Organization data is null");
                await service.AddOrganization(addOrganizationDto);
                return Ok(addOrganizationDto);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
                throw;
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Get Organization By Id", deatils = ex.Message });
            }
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateOrganization(int id, UpdateOrganizationDto updateOrganizationDto)
        {
            try
            {
                if (updateOrganizationDto == null)
                    return BadRequest("Uupdated Dto should not be Null");
                await service.UpdateOrganization(id, updateOrganizationDto);
                return Ok(updateOrganizationDto);
            }
            catch (UnauthorizedAccessException ex)
            {

               return Unauthorized();
           
            }
            catch (Exception ex)
            {

                  return StatusCode(500, new { message = "Error Occured During Update Organization", deatils = ex.Message });
            }
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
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
