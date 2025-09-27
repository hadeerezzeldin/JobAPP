using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.Mapping
{
   public static class EducationMappingExtensions
    {
        public static EducationDto ToGetDto(this Education entity)
        {
            return new EducationDto
            {
                Id = entity.Id,
                SchoolName = entity.SchoolName,
                FieldOfStudy = entity.FieldOfStudy,
                Degree = entity.Degree,
                Description = entity.Description,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                userId = entity.UserProfileId,
            };
        }

        public static Education ToEntity(this AddEductionDto dto)
        {
            return new Education
            {
                SchoolName = dto.SchoolName,
                FieldOfStudy = dto.FieldOfStudy,
                Degree = dto.Degree,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
              
            };
        }

        public static void ToUpdateDto(this Education entity, UpdateEductionDto dto)
        {
            entity.Id = dto.Id;
            entity.Degree = dto.Degree;
            entity.FieldOfStudy = dto.FieldOfStudy;
            entity.Description = dto.Description;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
        }
    }
}
