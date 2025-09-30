using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.Mapping
{
   public static class ProjectMappingExtension
    {
        public static ProjectsDto ToGetDto(this Projects entity)
        {
            return new ProjectsDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description=entity.Description,
                ProjectURL=entity.ProjectURL,
                Technologies=entity.Technologies,
                StartDate=entity.StartDate,
                EndDate=entity.EndDate,
                userId =entity.UserProfileId

            };
        }
        public static Projects ToEntity(this AddProjectsDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return new Projects
            {
                Title = dto.Title,
                ProjectURL = dto.ProjectURL,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Technologies = dto.Technologies,
            };
        }

        public static void ToUpdateDto(this Projects entity , UpdateProjectDto dto)
        {
            if (entity == null) return;
            if (dto == null) return;
            entity.Id = dto.Id;
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.ProjectURL = dto.ProjectURL;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.Technologies = dto.Technologies;
        }

    }
}
