using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Resume
    {
        public int Id { get; set; }
        public string url { get; set; }

        public DateTime? uploadedAt { get; set; }
    }
}
