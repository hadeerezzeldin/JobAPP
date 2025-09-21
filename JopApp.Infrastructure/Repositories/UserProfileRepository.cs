using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;

namespace JopApp.Infrastructure.Repositories
{
    public class UserProfileRepository : GenericRepository<UserProfile>, IUserProfileRepository
    {
        private readonly JobAppContext context;

        public UserProfileRepository(JobAppContext context):base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<UserProfile>> GetAllUsersWithDetailsAsync()
        {
           var result = await context.UserProfile
                .Include(u=>u.Resumes)
                .Include(u=>u.Educations)
                .Include(u => u.Experiences)
                .Include(u=>u.Organizations)
                .Include(u => u.Certificates)
                .Include(u => u.Projects)
                .Include(u => u.Languages)
                .ToListAsync();

            return result;

        }

        public async Task<UserProfile> GetUserProfileByIdAsync(int id)
        {
            return await context.UserProfile.Include(u=>u.Educations)
                ?.Include(u=>u.Experiences)
                ?.Include(u=>u.Certificates)
                ?.Include(u => u.Projects)
                ?.Include(u => u.Organizations)
                ?.Include(u => u.Languages)
                ?.Include(u => u.Resumes)
                ?.FirstOrDefaultAsync(u=>u.Id == id);
        }

        
    }
}
