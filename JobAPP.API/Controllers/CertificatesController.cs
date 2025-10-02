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
    [Authorize]
    public class CertificatesController : ControllerBase
    {
        private readonly ICertificateService service;

        public CertificatesController(ICertificateService service)
        {
            this.service = service;
        }

        [HttpGet("All")]
        public async Task<IActionResult> GetAll()
        {
          
                var result = await service.GetAll();
             if(!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                    return Unauthorized();
                if (result.Errors.Contains(ErrorTypes.NotFound))
                    return NotFound();
                return StatusCode(500,new {message= "Error During Get All Certificates" ,result.Errors});
            }
            return Ok(result.Data);

           
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] AddCertificatesDto addCertificatesDto)
        {
           
                var result = await service.Add(addCertificatesDto);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                    return Unauthorized();
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                    return BadRequest("Invalid URL format.");
                return StatusCode(500, new { message = "Error During Get Add Certificate", result.Errors });

            }
            return Ok(result.Data);
        
        }

        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetById(id);
            if (!result.IsSuccess)
            {
                if (result.Errors.Contains(ErrorTypes.Unauthorized))
                    return Unauthorized();
                if (result.Errors.Contains(ErrorTypes.NotFound))
                    return NotFound();
                return StatusCode(500, new { message = "Error During Get Certificate By Id", result.Errors });

            }
            return Ok(result.Data);  
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id ,[FromBody] UpdateCertificateDto updateCertificateDto)
        {

           
            var result = await service.Update(id, updateCertificateDto);
            if(!result.IsSuccess)
            {
                if(result.Errors.Contains(ErrorTypes.Unauthorized))
                    return Unauthorized();
                if (result.Errors.Contains(ErrorTypes.ValidationError))
                    return BadRequest("Invalid Format");
                    if (result.Errors.Contains(ErrorTypes.NotFound))
                    return NotFound();
                    return StatusCode(500, new { message = "Error During Update Certificate", result.Errors });

            }
            return Ok(result.Data);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id == null)
                {
                    return NotFound(new { message = $"There is No Resume With this {id}" });
                }
                await service.Delete(id);
               
                return Ok(new { message = "Deleted Successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized();
             
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error During Delete Certificate",error= ex.Message });

            
            }
        }
    }
}
