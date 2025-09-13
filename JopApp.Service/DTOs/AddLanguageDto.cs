using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Service.DTOs
{
   public record AddLanguageDto
    {
        public int UserProfileId { get; set; }
        public string Name { get; set; }
        public string? ProficiencyLevel { get; set; }
    }
}
