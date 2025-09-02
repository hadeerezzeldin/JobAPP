using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstNaame { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Bio { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string profilePic { get; set; }
        public string CoverPhoto { get; set; }
    }
}
