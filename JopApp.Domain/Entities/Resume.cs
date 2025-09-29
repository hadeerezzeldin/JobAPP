using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class Resume
    {
        [Key]
        public int Id { get; set; }
        public int UserProfileId { get; set; }
        [ForeignKey("UserProfileId")]
        public virtual UserProfile UserProfile { get; set; }
        [MaxLength(2083)]

        public string Url { get; set; }

        public DateTime? UploadedAt { get; set; }
    }
}
