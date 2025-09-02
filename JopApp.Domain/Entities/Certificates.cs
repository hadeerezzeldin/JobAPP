using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Certificates
    {
        public int Id { get; set; }
        public int user_id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string Organization { get; set; }
        public DateTime issueDate { get; set; }
        public DateTime? expirationDate { get; set; }
        public string? credentialUrl { get; set; }
    }
}
