using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
            try
            {
                var result = await service.GetAll();
                if (result == null || result.Count == 0)
                {
                    return NotFound();
                }
                return Ok(result);

            }
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error Occured During Add Certificate", deatils = ex.Message });

                throw;
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(AddCertificatesDto addCertificatesDto)
        {
            try
            {
                if (addCertificatesDto == null)
                {
                    return BadRequest("Invalid Request");
                }
                var result = await service.Add(addCertificatesDto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {

                return Unauthorized();
            }
            catch (Exception ex)
            {
              return StatusCode(500, new { message = "Error Occured During Add Certificate", deatils = ex.Message});

                throw;
            }
        }

        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetById(id);
            if (result == null)
                return NotFound();
            return Ok(result);  
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id , UpdateCertificateDto updateCertificateDto)
        {
            if(id==null || updateCertificateDto == null)
            {
                return BadRequest();
            }
            var result = await service.Update(id, updateCertificateDto);
            return Ok(result);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await service.Delete(id);
            if (id ==null)
            {
                return NotFound();
            }
            return Ok(new {message="Deleted Successfully"});
        }
    }
}
