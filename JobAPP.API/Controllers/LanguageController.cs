using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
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
            if (result == null || !result.Any())
                return NotFound("No Languages Found");
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetLanguageById(int id)
        {
            try
            {
                var result = await service.GetLanguageById(id);
                if (result == null)
                    return NotFound("Language Not Found");
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Get Language By Id", deatils = ex.Message });
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddLanguage([FromBody] AddLanguageDto addLanguageDto)
        {
            try
            {
                await service.AddLanguage(addLanguageDto);
                if (addLanguageDto == null)
                    return BadRequest(" Language Data Should not be null");
                return Ok(addLanguageDto);
            }
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "Error Occured During Add Language", deatils = ex.Message });
            }
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateLanguage(int id, [FromBody] UpdateLanguageDto updateLanguageDto)
        {
            try
            {
                if (updateLanguageDto == null)
                    return BadRequest("Request should not be null");
                await service.Update(id, updateLanguageDto);
                return Ok(updateLanguageDto);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
            }   
            catch (Exception ex)
            {

               return StatusCode(500, new { message = "Error Occured During Update Language", deatils = ex.Message });
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteLanguage(int id)
        {
            try
            {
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
