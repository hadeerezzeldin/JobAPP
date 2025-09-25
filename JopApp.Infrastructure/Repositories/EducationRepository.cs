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
    public class EducationRepository : GenericRepository<Education>, IEducationRepository
    {
        private readonly JobAppContext context;

        public EducationRepository(JobAppContext context): base(context)
        {
            this.context = context;
        }

        public async Task<List<Education>> GetAllEducationByUSerIdAsync(int userId)
        {
            return  await context.Education.Where(e => e.UserProfileId == userId).ToListAsync();
        }

        public Task<Education> GetEducationByIdByUSerId(int userId, int idd)
        {
            return context.Education?.FirstOrDefaultAsync(e => e.UserProfileId == userId && e.Id == idd);
        }
    }
}
