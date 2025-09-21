using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Infrastructure.Helper;
using Microsoft.AspNetCore.Mvc;

namespace JopApp.Service.DTOs
{
   public class AddUserProfileDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Bio { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? ProfilePic { get; set; }
        public string? CoverPhoto { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<AddEductionDto>))]
        public List<AddEductionDto> Education { get; set; }

        [ModelBinder(BinderType = typeof(JsonFormDataBinder<AddExperienceDto>))]
        public List<AddExperienceDto>? Experience { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<AddCertificatesDto>))]
        public List<AddCertificatesDto>? Certificates { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<AddProjectsDto>))]    
        public List<AddProjectsDto>? Projects { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<AddOrganizationDto>))]
        public List<AddOrganizationDto>? Organizations { get; set; }
        [ModelBinder(BinderType = typeof(JsonFormDataBinder<AddLanguageDto>))]
        public List<AddLanguageDto>? Languages { get; set; }
        [ModelBinder(typeof(JsonFormDataBinder<AddResumeDto>))]
        public List<AddResumeDto>? Resumes { get; set; }
    }
}
