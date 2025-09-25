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
    public class ExperienceRepository : GenericRepository<Experience>, IExperiencesRepositories
    {
        private readonly JobAppContext context;

        public ExperienceRepository(JobAppContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<List<Experience>> GetAllExperienceByUSerIdAsync(int userId)
        {
            return await context.Experience.Where(e => e.UserProfileId == userId).ToListAsync();
        }

        public async Task<Experience> GetExperienceByIdByUSerId(int userId, int id)
        {
            return await context?.Experience?.FirstOrDefaultAsync(e => e.UserProfileId == userId && e.Id == id);
        }
    }
}
