
//using JopApp.Service.DTOs;
//using JopApp.Service.ServiceInterface;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace JobAPP.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize]
//    public class OrganizationController : ControllerBase
//    {
//        private readonly IOrganizationService service;

//        public OrganizationController(IOrganizationService service)
//        {
//            this.service = service;
//        }
//        [HttpGet("All")]
//        public async Task<IActionResult> GetAll()
//        {
//            var result = await service.GetAll();
//            if (result == null || !result.Any())
//                return NotFound("There is No Organization");
//            return Ok(result);
//        }
//        [HttpGet("GetById/{id}")]
//        public async Task<IActionResult> GetById(int id)
//        {
//            var result = await service.GetOrganizationById(id);
//            if (result == null)
//                return NotFound($"There is No Organization with Id={id}");
//            return Ok(result);
//        }
      
//        [HttpPost("Add")]
//        public async Task<IActionResult> AddOrganization(AddOrganizationDto addOrganizationDto)
//        {
//            if (addOrganizationDto == null)
//                return BadRequest("Organization data is null");
//            await service.AddOrganization(addOrganizationDto);
//            return Ok(addOrganizationDto);
//        }
//        [HttpPut("Update/{id}")]
//        public async Task<IActionResult> UpdateOrganization(int id, OrganizationDto updateOrganizationDto)
//        {
//            if (updateOrganizationDto == null)
//                return BadRequest("Uupdated Dto should not be Null");
//            await service.UpdateOrganization(id, updateOrganizationDto);
//            return Ok(updateOrganizationDto);
//        }
//        [HttpDelete("Delete/{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            await service.DeleteOrganization(id);
//            return Ok(new { message = "Deleted Success" });
//        }
//    }
//}
