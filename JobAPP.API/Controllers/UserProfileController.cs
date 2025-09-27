using System.Security.Claims;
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
            var result = await service.GetAllUsers();
            if (!result.IsSuccess)
            {
                if(result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound();
                }
                return StatusCode(500, new { message = "Error Occured During Get All Users", deatils = result.Errors });
            }
            
            return Ok(result.Data);
        }



        [Authorize]
        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetUSerById(id);
            if(!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No User" });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }

                return StatusCode(500, new { message = "Error Occured During Get User By Id", deatils = result.Errors });
            }
            return Ok(result.Data);
        }
        [Authorize]
        [HttpPost("Add")]
        public async Task<IActionResult> AddUser([FromForm] AddUserProfileDto addUserProfileDto, IFormFile? profilePic, IFormFile? coverPhoto)
        {
           
                var result = await service.AddUser(addUserProfileDto, profilePic, coverPhoto);
                if(!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = "Validation Error", details = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Add User", deatils = result.Errors });
            }
                return Ok(result.Data);


        }


        [Authorize]
        [HttpPut("UpdateUser/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateUser(int id,[FromForm] UserProfileDto userProfileDto)
        {
          
                var result = await service.UpdateUser(id, userProfileDto);
                if(! result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No User" });
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new { message = "Validation Error", details = result.Errors });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Update User", deatils = result.Errors });
            }
                return Ok(result.Data);
           
           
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
