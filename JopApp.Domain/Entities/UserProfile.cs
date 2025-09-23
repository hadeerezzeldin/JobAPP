using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace JopApp.Domain.Entities
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
      
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Bio { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? ProfilePic { get; set; }
        public string? CoverPhoto { get; set; }
        public ICollection<Education> Educations { get; set; }
        public ICollection<Experience>? Experiences { get; set; }
        public ICollection<Certificates>? Certificates { get; set; }
        public ICollection<Projects>? Projects { get; set; }
        public ICollection<Organizations>? Organizations { get; set; }
        public ICollection<Languages>? Languages { get; set; }
        public ICollection<Resume>? Resumes { get; set; }
        public string userId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
