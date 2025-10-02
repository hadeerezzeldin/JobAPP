using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceResponse;

namespace JopApp.Service.ServiceInterface
{
    public interface IExperienceService
    {
        Task<ResponseWrapper<List<ExperienceDto>>> GetAll();
        Task<ResponseWrapper<ExperienceDto>> AddExperience(AddExperienceDto dto);
        Task<ResponseWrapper<ExperienceDto>> GetById(int id);
        Task DeleteExperience(int id);
        Task<ResponseWrapper<ExperienceDto>> Update(int id,UpdateExperienceDto udto);
    }
}
