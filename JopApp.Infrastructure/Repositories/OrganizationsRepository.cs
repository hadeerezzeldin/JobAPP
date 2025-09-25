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
    public class OrganizationsRepository : GenericRepository<Organizations>, IOrganizationRepository
    {
        private readonly JobAppContext context;

        public OrganizationsRepository(JobAppContext context):base(context)
        {
            this.context = context;
        }

        public async Task<List<Organizations>> GetAllOrganizationByUSerIdAsync(int userId)
        {
            return await context.Organizations.Where(o => o.UserProfileId == userId).ToListAsync();
        }

        public async Task<Organizations> GetOrganizationByIdByUSerId(int userId, int id)
        {
            return await context?.Organizations?.FirstOrDefaultAsync(o => o.UserProfileId == userId && o.Id == id);
        }
    }
}
