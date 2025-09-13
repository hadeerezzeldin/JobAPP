
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationService service;

        public OrganizationController(IOrganizationService service)
        {
            this.service = service;
        }
        [HttpGet("Get All Organizations")]
        public async Task<IActionResult> GetAll()
        {
            var result = await service.GetAll();
            if (result == null || !result.Any())
                return NotFound("There is No Organization");
            return Ok(result);
        }
        [HttpGet("Get Organization By Id{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetOrganizationById(id);
            if (result == null)
                return NotFound($"There is No Organization with Id={id}");
            return Ok(result);
        }
        [HttpDelete("Delete Organization{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await service.DeleteOrganization(id);
            return Ok(new { message = "Deleted Success" });
        }
        [HttpPost("Add Organization")]
        public async Task<IActionResult> AddOrganization(AddOrganizationDto odto)
        {
            if (odto == null)
                return BadRequest("Organization data is null");
            await service.AddOrganization(odto);
            return Ok(odto);
        }
        [HttpPut("Update{id}")]
        public async Task<IActionResult> UpdateOrganization(int id, OrganizationDto uodto)
        {
            if (uodto == null)
                return BadRequest("Uupdated Dto should not be Null");
            await service.UpdateOrganization(id, uodto);
            return Ok(uodto);
        }
    }
}
