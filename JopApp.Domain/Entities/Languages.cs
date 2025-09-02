using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Languages
    {
        public int Id { get; set; }
        public int user_id { get; set; }
        public string Name { get; set; }
        public string? ProficiencyLevel { get; set; }
    }
}
