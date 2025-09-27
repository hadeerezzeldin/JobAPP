using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.Mapping
{
    public static class OrganizatioMappingExtensions
    {
        public static OrganizationDto ToGetDto(this Organizations entity)
        {
            return new OrganizationDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                userId = entity.UserProfileId
            };
        }
        public static Organizations ToEntity(this AddOrganizationDto dto)
        {
            return new Organizations
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
            };
        }
        public static void ToUpdateDto(this Organizations entity, UpdateOrganizationDto dto)
        {
            if (entity == null || dto == null)
                return;
          entity.Id = dto.Id;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;

        }
    }
}
