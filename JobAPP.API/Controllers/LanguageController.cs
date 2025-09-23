//using JopApp.Service.DTOs;
//using JopApp.Service.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace JobAPP.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class LanguageController : ControllerBase
//    {
//        private readonly LanguagesService service;

//        public LanguageController(LanguagesService service)
//        {
//            this.service = service;
//        }
//        [HttpGet("All")]
//        public async Task<IActionResult> GetAll()
//        {
//            var result = await service.GetAll();
//            if(result == null || !result.Any())
//                return NotFound("No Languages Found");
//                return Ok(result);
//        }

//        [HttpGet("GetById/{id}")]
//        public async Task<IActionResult> GetLanguageById(int id)
//        {
//            var result = await service.GetLanguageById(id);
//            if (result == null)
//                return NotFound("Language Not Found");
//               return Ok(result);
//        }

//        [HttpPost("Add")]
//        public async Task<IActionResult> AddLanguage([FromBody] AddLanguageDto addLanguageDto)
//        {
//            await service.AddLanguage(addLanguageDto);
//            if (addLanguageDto == null)
//             return BadRequest("Invalid Language Data");
//             return Ok("Language Added Successfully");
//        }
//        [HttpPut("Update/{id}")]
//        public async Task<IActionResult> UpdateLanguage(int id, [FromBody] LanguageDto updateLanguageDto)
//        {
//            var existingLanguage = await service.GetLanguageById(id);
//            if (existingLanguage == null)
//                return NotFound("Language Not Found");
//            await service.Update(id, updateLanguageDto);
//            return Ok("Language Updated Successfully");
//        }

//        [HttpDelete("Delete/{id}")]
//        public async Task<IActionResult> DeleteLanguage(int id)
//        {
//            await service.Delete(id);
//            return Ok("Language Deleted Successfully");
//        }
//    }
//}
