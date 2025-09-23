//using JopApp.Service.DTOs;
//using JopApp.Service.ServiceInterface;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace JobAPP.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize]
//    public class ExperienceController : ControllerBase
//    {
//        private readonly IExperienceService service;

//        public ExperienceController(IExperienceService service)
//        {
//            this.service = service;
//        }
//        [HttpGet("All")]
//        public async Task<IActionResult> GetAll()
//        {
//            var result = await service.GetAll();
//            if(result==null || !result.Any()) 
//                return NotFound();
//                 return Ok(result);
//        }

//        [HttpGet("GetById/{id}")]
//        public async Task<IActionResult> GetById(int id)
//        {
//            var experience =await service.GetById(id);
//            if(experience==null) return NotFound();
//            return Ok(experience);

//        }
//        [HttpPost("Add")]
//        public async Task<IActionResult> AddExperience(AddExperienceDto addExperienceDto)
//        {
//            if (addExperienceDto == null)
//                return BadRequest("Experience data is null");
//            await service.AddExperience(addExperienceDto);
//            return Ok(addExperienceDto);
//        }
//        [HttpPut("Update/{id}")]
//        public async Task<IActionResult> UpdateExperience(int id, UpdateExperienceDto updateExperienceDto)
//        {
//            if (updateExperienceDto == null)
//                return BadRequest("Uupdated Dto should not be Null");
//            await service.Update(id, updateExperienceDto);
//            return Ok(updateExperienceDto);
//        }
//        [HttpDelete("Delete/{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            await service.DeleteExperience(id);
//            return Ok(new { message = "Deleted Success" });
//        }
//    }
//}
