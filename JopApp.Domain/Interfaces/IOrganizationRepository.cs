using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public interface IOrganizationRepository : IGenericRepository<Organizations>
    {
        Task<List<Organizations>> GetAllOrganizationByUSerIdAsync(int userId);
        Task<Organizations> GetOrganizationByIdByUSerId(int userId, int idd);
    }
}
