using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public interface IUserProfileRepository : IGenericRepository<UserProfile>
    {
        Task<IEnumerable<UserProfile>> GetAllUsersWithDetailsAsync();
        Task<UserProfile> GetUserProfileByIdAsync(int id);
        
   

    }
}
