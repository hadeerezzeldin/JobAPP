using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Infrastructure.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JopApp.Service.DTOs
{
    public record UserProfileDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
       
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Bio { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? ProfilePic { get; set; }
        public string? CoverPhoto { get; set; }


        public IFormFile? ProfilePicFile { get; set; }
        public IFormFile? CoverPhotoFile { get; set; }

        [ModelBinder(BinderType = typeof(JsonFormDataBinder<EducationDto>))]
        public List<EducationDto> Education { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<ExperienceDto>))]
        public List<ExperienceDto>? Experience { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<CertificatesDto>))]
        public List<CertificatesDto>? Certificates { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<ProjectDto>))]
        public List<ProjectDto>? Projects { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<OrganizationDto>))]
        public List<OrganizationDto>? Organizations { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<LanguageDto>))]
        public List<LanguageDto>? Languages { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<ResumesDto>))]
        public List<ResumesDto>? Resume { get; set; }
    }
}
