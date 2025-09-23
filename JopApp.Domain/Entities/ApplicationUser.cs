using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace JopApp.Domain.Entities
{
   public class ApplicationUser :IdentityUser
    {
        public UserProfile UserProfile { get; set; }

    }
}
