using System.Security.Claims;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Authorization;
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


        [HttpGet("AllUsers")]

        public async Task<IActionResult> GetAllUsers()
        {
            var users = await service.GetAllUsers();
            if(users == null || users.Count == 0)
                return NotFound();
            return Ok(users);
        }



        [Authorize]
        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await service.GetUSerById(id);
            if (user == null)
           return NotFound();
            return Ok(user);
        }
        [Authorize]
        [HttpPost("Add")]
        public async Task<IActionResult> AddUser([FromForm] AddUserProfileDto addUserProfileDto, IFormFile? profilePic, IFormFile? coverPhoto)
        {
            try
            {
                var user = await service.AddUser(addUserProfileDto, profilePic, coverPhoto);
                if (user == null) return BadRequest();
                return Ok(user);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error Occured During Add", deatils = ex.Message });
            }
        }


        [Authorize]
        [HttpPut("UpdateUser/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateUser(int id,[FromForm] UserProfileDto userProfileDto)
        {
            try
            {
                var user = await service.UpdateUser(id, userProfileDto);
                if (user == null) return NotFound();
                return Ok(user);
            }
            catch (UnauthorizedAccessException  ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
               return BadRequest(ex.Message);
            }
           
        }
        [Authorize]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult>DeleteUser(int id)
        {
            try
            {
                
                await service.DeleteUser(id);
                return Ok(new { message = "Deleted Successfullty" });

            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error Occured During Delete", deatils = ex.Message });
            }
   
        }

    }
}
