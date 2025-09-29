using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Projects
    {
        [Key]   
        public int Id { get; set; }
        public int UserProfileId { get; set; }
        [ForeignKey("UserProfileId ")]
        public virtual UserProfile UserProfile { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        [MaxLength(2083)]
        public string? ProjectURL { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Technologies { get; set; }
    }
}
