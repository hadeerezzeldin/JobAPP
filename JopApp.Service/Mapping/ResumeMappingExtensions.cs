using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.Mapping
{
    public static class ResumeMappingExtensions
    {
        public static ResumesDto ToGetDto(this Resume entity)
        {
            return new ResumesDto
            {
               Id = entity.Id,
               Url= entity.Url,
               UploadedAt= entity.UploadedAt,
                userId = entity.UserProfileId
            };
        }

        public static Resume ToEntity(this AddResumeDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return new Resume
            {
                Url = dto.Url,
                UploadedAt = dto.UploadedAt,
               
            };
        }

        public static void ToUpdate(this Resume entity , UpdateResumeDto dto)
        {
            if(entity == null || dto == null)
                return;
            entity.Id = dto.Id;
            entity.Url = dto.Url;
            entity.UploadedAt = dto.UploadedAt;
        }
    }
}
