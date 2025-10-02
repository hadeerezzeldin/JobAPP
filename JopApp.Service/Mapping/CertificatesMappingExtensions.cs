using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.Mapping
{
    public static class CertificatesMappingExtensions
    {
        public static CertificatesDto ToGetDto(this Certificates entity)
        {
            return new CertificatesDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                ExpirationDate = entity.ExpirationDate,
                IssueDate = entity.IssueDate,
                Organization = entity.Organization,
                CredentialUrl = entity.CredentialUrl
            };
        }

        public static Certificates ToEntity(this AddCertificatesDto dto)
        {
            return new Certificates
            {
                Title = dto.Title,
                Description = dto.Description,
                ExpirationDate = dto.ExpirationDate,
                IssueDate = dto.IssueDate,
                Organization = dto.Organization,
                CredentialUrl = dto.CredentialUrl
            };
        }

        public static void ToUpdate(this Certificates entity, UpdateCertificateDto dto)
        {
            if(dto== null ||entity==null) 
                return;
          
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.ExpirationDate = dto.ExpirationDate;
            entity.IssueDate = dto.IssueDate;
            entity.Organization = dto.Organization;
            entity.CredentialUrl = dto.CredentialUrl;

        }
    }
}
