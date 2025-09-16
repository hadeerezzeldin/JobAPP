using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Service.DTOs
{
    public record UserProfileDto
    {
        public int Id { get; set; }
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
        public List<EducationDto> Educations { get; set; }
        public List<ExperienceDto>? Experiences { get; set; }
        public List<CertificatesDto>? Certificates { get; set; }
        public List<ProjectDto>? Projects { get; set; }
        public List<OrganizationDto>? Organizations { get; set; }
        public List<LanguageDto>? Languages { get; set; }
        public List<ResumesDto>? Resumes { get; set; }
    }
}
