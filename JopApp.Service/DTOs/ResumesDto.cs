using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Service.DTOs
{
   public record ResumesDto
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public DateTime? UploadedAt { get; set; }
        public int userId { get; set; }
    }
}
