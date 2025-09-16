using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService service;

        public UserProfileController(IUserProfileService service)
        {
            this.service = service;
        }

        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await service.GetUSerById(id);
            if (user == null)
           return NotFound();
            return Ok(user);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddUser([FromForm] AddUserProfileDto addUserProfileDto, IFormFile profilePic, IFormFile coverPhoto)
        {
            await service.AddUser(addUserProfileDto, profilePic, coverPhoto);
            return Ok(addUserProfileDto);
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult>DeleteUser(int id)
        {
            await service.DeleteUser(id);
            return Ok(new {message="Deleted Successfullty"});
        }

    }
}
