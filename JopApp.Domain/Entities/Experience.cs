using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Experience
    {
        public int Id { get; set; }
        public int user_id { get; set; }
        public int Title { get; set; }
        public string? Description { get; set; }
        public string CompanyName { get; set; }
        public string position { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
