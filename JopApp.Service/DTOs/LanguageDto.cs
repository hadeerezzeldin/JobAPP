using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Service.DTOs
{
    public record LanguageDto
    {
        public int Id { get; set; }
        public int? UserProfileId { get; set; }
        public string Name { get; set; }
        public string? ProficiencyLevel { get; set; }
    }
}
