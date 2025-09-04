using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;

        public AuthController(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        //register
        [HttpPost]
        public async  Task<IActionResult> Register(RegisterDto registerDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            ApplicationUser user = new ApplicationUser()
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                PasswordHash = registerDto.Password,
            };
              IdentityResult result= await userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            
                return BadRequest("Invalid Email Or Password");
            
                
                return Ok("Register Done Succesfully");
            
        }

        [HttpPost]  
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                ApplicationUser user = await userManager.FindByEmailAsync(loginDto.Email);
                if (user == null)
                {
                    return BadRequest("Invalid Email or Password");
                }
                bool found = await userManager.CheckPasswordAsync(user, loginDto.Password);
                if (!found)
                    return BadRequest("Invalid Email Or Password");

                //else
                //generate token
                return Ok("Login Successfully");

               }
        }

    }
}
