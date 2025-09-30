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
    public class ProjectRepository : GenericRepository<Projects>, IProjectsRepository
    {
        private readonly JobAppContext context;

        public ProjectRepository(JobAppContext context):base(context)
        {
            this.context = context;
        }

        public async Task<List<Projects>> GetAllProjectsByUserIdAsync(int userId)
        {
           return await context.Projects.Where(p=>p.UserProfileId == userId).ToListAsync();
        }

        public async Task<Projects> GetProjectByIdByUSerIdAsync(int userId, int id)
        {
            return await context.Projects.FirstOrDefaultAsync(p => p.UserProfileId == userId && p.Id == id);
        }
    }
}
