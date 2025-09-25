using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public interface IExperiencesRepositories : IGenericRepository<Experience>
    {
        Task<List<Experience>> GetAllExperienceByUSerIdAsync(int userId);
        Task<Experience> GetExperienceByIdByUSerId(int userId, int idd);
    }
}
