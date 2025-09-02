using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Projects
    {
        public int Id { get; set; }
        public int user_id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? projectURL { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Technologies { get; set; }
    }
}
