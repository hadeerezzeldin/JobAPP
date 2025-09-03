using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Education
    {
        [Key]   
        public int Id { get; set; }
        public int UserProfileId { get; set; }

        [ForeignKey("UserProfileId ")]
        public virtual UserProfile UserProfile { get; set; }
        public string SchoolName { get; set; }
        public string FieldOfStudy { get; set; }
        public string Degree { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
