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
    public class ResumeRepository : GenericRepository<Resume>, IResumeRepository
    {
        private readonly JobAppContext context;

        public ResumeRepository(JobAppContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<List<Resume>> GetAllResumesByUserIdAsync(int userId)
        {
            return await context.Resume.Where(r => r.UserProfileId == userId).ToListAsync();
        }

        public async Task<Resume> GetResumeByIdByUserIdAsync(int userId, int id)
        {
            return await context.Resume?.FirstOrDefaultAsync(r => r.UserProfileId == userId && r.Id == id);
        }
    }
}
