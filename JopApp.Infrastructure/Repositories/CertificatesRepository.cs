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
   public class CertificatesRepository : GenericRepository<Certificates> , ICertificatesRepository
    {
        private readonly JobAppContext context;

        public CertificatesRepository( JobAppContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<List<Certificates>> GetAllCertificatesByResumeId(int userId)
        {
            return await context.Certificates.Where(c => c.UserProfileId == userId).ToListAsync();
        }

        public async Task<Certificates> GetCertificateByIdUserId(int userId, int id)
        {
            return await context.Certificates.FirstOrDefaultAsync(c=>c.UserProfileId== userId && c.Id == id);
        }
    }
}
