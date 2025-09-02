using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Education
    {
        public int Id { get; set; }
        public int user_id { get; set; }
        public string schoolName { get; set; }
        public string fieldOfStudy { get; set; }
        public string degree { get; set; }
        public string? Description { get; set; }
        public DateTime startDate { get; set; }
        public DateTime? endDate { get; set; }
    }
}
