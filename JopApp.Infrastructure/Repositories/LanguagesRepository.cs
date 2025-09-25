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
    public class LanguagesRepository : GenericRepository<Languages>, ILanguagesRepository
    {
        private readonly JobAppContext context;

        public LanguagesRepository(JobAppContext context): base(context)
        {
            this.context = context;
        }

        public async Task<List<Languages>> GetAllLanguagesByUSerIdAsync(int userId)
        {
           return await context.Languages.Where(l => l.UserProfileId == userId).ToListAsync();
        }

        public async Task<Languages> GetLanguagesByIdByUSerId(int userId, int idd)
        {
           return await context.Languages?.FirstOrDefaultAsync(l => l.UserProfileId == userId && l.Id == idd);
        }
    }
}
