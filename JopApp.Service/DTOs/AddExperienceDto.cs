using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Service.DTOs
{
   public record AddExperienceDto
    {
        public int UserProfileId { get; set; }
        public string UserName { get; set; }
        public int Title { get; set; }
        public string? Description { get; set; }
        public string CompanyName { get; set; }
        public string Position { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
