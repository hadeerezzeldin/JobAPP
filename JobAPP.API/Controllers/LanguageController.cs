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
    public class LanguageController : ControllerBase
    {
        private readonly ILanguageService service;

        public LanguageController( ILanguageService service)
        {
            this.service = service;
        }
        [HttpGet("All")]
        public async Task<IActionResult> GetAll()
        {
            var result = await service.GetAll();
            if(!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Language" });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                return StatusCode(500, new { message = "Error Occured During Get All Languages", deatils = result.Errors });
            }

            return Ok(result.Data);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetLanguageById(int id)
        {
                var result = await service.GetLanguageById(id);
                if (!result.IsSuccess)
                {
                    if (result.Errors.Contains(ErrorTypes.NotFound))
                    {
                        return NotFound(new { message = "There is No Language" });
                    }
                    if (result.Errors.Contains(ErrorTypes.Unauthorized))
                    {
                        return Unauthorized();
                    }
                    return StatusCode(500, new { message = "Error Occured During Get Language By Id", deatils = result.Errors });
                }
              
                return Ok(result.Data);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddLanguage([FromBody] AddLanguageDto addLanguageDto)
        {
            
              var result=  await service.AddLanguage(addLanguageDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = "There is No Language" });
                }
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                {
                    return Unauthorized();
                }
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                {
                    return BadRequest(new {message= "Validation Error,Should not be null", details = result.Errors });
                }
                return StatusCode(500, new { message = "Error Occured During Add Language", deatils = result.Errors });
            }
                return Ok(result.Data);
            
        
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateLanguage(int id, [FromBody] UpdateLanguageDto updateLanguageDto)
        {
            var result = await service.Update(id, updateLanguageDto);

            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.NotFound))
                {
                    return NotFound(new { message = $"There is No Language with this {id}" });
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

          
       

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteLanguage(int id)
        {
            try
            {
                if (id == null)
                    return NotFound($"There is No Language with this {id}");
                await service.Delete(id);
                return Ok("Language Deleted Successfully");
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error Occured During Delete Language", deatils = ex.Message });
            }
        }
    }
}
