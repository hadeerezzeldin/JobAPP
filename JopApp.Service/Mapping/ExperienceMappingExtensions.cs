using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.Mapping
{
   public static class ExperienceMappingExtensions
    {
        public static ExperienceDto ToGetDto(this Experience entity)
        {
            return new ExperienceDto
            {
                Id = entity.Id,
                Title = entity.Title,
                CompanyName = entity.CompanyName,
                Position = entity.Position, 
                Description = entity.Description,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                userId = entity.UserProfileId,
            };
        }

        public static Experience ToEntity(this AddExperienceDto dto)
        {
            return new Experience
            {
                Title = dto.Title,
                CompanyName = dto.CompanyName,
                Position = dto.Position,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
            };
        }
        public static  void  ToUpdateDto(this Experience entity, UpdateExperienceDto dto)
        {
            if (entity == null || dto == null)
                return;
            entity.Id= dto.Id;
            entity.Title = dto.Title;
            entity.CompanyName = dto.CompanyName;
            entity.Position = dto.Position;
            entity.Description = dto.Description;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
           
        }
    }
}
