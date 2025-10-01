using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public interface ICertificatesRepository : IGenericRepository<Certificates>
    {
        Task<List<Certificates>> GetAllCertificatesByResumeId(int userId);
        Task<Certificates> GetCertificateByIdUserId(int userId, int id);
    }
}
