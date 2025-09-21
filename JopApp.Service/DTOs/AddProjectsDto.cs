using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Service.DTOs
{
    public record AddProjectsDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? ProjectURL { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Technologies { get; set; }
    }
}

