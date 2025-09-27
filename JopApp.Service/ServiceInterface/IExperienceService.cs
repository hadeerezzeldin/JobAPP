using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.ServiceInterface
{
    public interface IExperienceService
    {
        Task<List<ExperienceDto>> GetAll();
        Task<Experience> AddExperience(AddExperienceDto dto);
        Task<ExperienceDto> GetById(int id);
        Task DeleteExperience(int id);
        Task<Experience> Update(int id,UpdateExperienceDto udto);
    }
}
