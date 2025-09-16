using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public List<AddEductionDto> Educations { get; set; }
        public List<AddExperienceDto>? Experiences { get; set; }
        public List<AddCertificatesDto>? Certificates { get; set; }
        public List<AddProjectsDto>? Projects { get; set; }
        public List<AddOrganizationDto>? Organizations { get; set; }
        public List<AddLanguageDto>? Languages { get; set; }
        public List<AddResumeDto>? Resumes { get; set; }
    }
}
