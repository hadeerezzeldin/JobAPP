using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.Mapping
{
    public static class LanguageMappingExtensions
    {
        public static LanguageDto ToGetDto(this Languages entity)
        {
            return new LanguageDto
            {
                Id = entity.Id,
                Name = entity.Name,
                ProficiencyLevel = entity.ProficiencyLevel,
                userId = entity.UserProfileId,
            };
        }

        public static Languages ToEntity(this AddLanguageDto addLanguageDto)
        {
            return new Languages
            {
                Name = addLanguageDto.Name,
                ProficiencyLevel = addLanguageDto.ProficiencyLevel,
            };
        }

        public static void ToUpdateDto( this Languages entity, UpdateLanguageDto updateLanguageDto)
        {
            if (entity == null || updateLanguageDto == null)
                return;
            entity.Id = updateLanguageDto.Id;
            entity.Name = updateLanguageDto.Name;
            entity.ProficiencyLevel = updateLanguageDto.ProficiencyLevel;
        }
    }
}
