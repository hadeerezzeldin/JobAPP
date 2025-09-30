using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Service.DTOs
{
    public record UpdateResumeDto
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public DateTime? UploadedAt { get; set; }


    }
}
