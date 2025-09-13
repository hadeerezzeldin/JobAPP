using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace JobAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration config;

        public AuthController(UserManager<ApplicationUser> userManager, IConfiguration config)
        {
            this.userManager = userManager;
            this.config = config;
        }

        //register
        [HttpPost("Register")]
        public async  Task<IActionResult> Register(RegisterDto registerDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            ApplicationUser user = new ApplicationUser()
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email
            };

              IdentityResult result= await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
                return BadRequest("Invalid Email Or Password");
                return Ok(new { message="Register Done Succesfully" });
            
        }

        [HttpPost("Login")]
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
                    return BadRequest("Invalid Email");
                }
                bool found = await userManager.CheckPasswordAsync(user, loginDto.Password);
                if (!found)
                    return BadRequest("InCorrect Password");

                //else
                //design token
                //claims
                var UserClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier,user.Id),
                    new Claim(ClaimTypes.NameIdentifier,user.UserName),
                    new Claim(ClaimTypes.Email,user.Email),
                    new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
                };
                var roles = await userManager.GetRolesAsync(user);
                foreach(var role in roles)
                {
                    UserClaims.Add(new Claim(ClaimTypes.Role, role));
                }
                  //sigining credentials         
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:SecretKey"]));
               
                var siginingInCredential = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

                //generate token
                var myToken = new JwtSecurityToken(
                    issuer: config["JWT:Issure"],
                    audience: config["JWT:Audience"],
                    expires: DateTime.Now.AddDays(1),
                    claims: UserClaims,
                    signingCredentials: siginingInCredential
                );

                return Ok(new
                {
                    token= new JwtSecurityTokenHandler().WriteToken(myToken),
                    expiration = DateTime.Now.AddDays(1)    
                });

            }
        }

    }
}
