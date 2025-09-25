using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public  interface IEducationRepository : IGenericRepository<Education>
    {
        Task<List<Education>> GetAllEducationByUSerIdAsync(int userId);
        Task<Education> GetEducationByIdByUSerId(int userId, int idd);

    }
}
