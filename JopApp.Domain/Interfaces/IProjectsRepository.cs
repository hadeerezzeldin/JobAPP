using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public interface IProjectsRepository : IGenericRepository<Projects>
    {
        Task<List<Projects>> GetAllProjectsByUserIdAsync(int userId);
        Task<Projects> GetProjectByIdByUSerIdAsync(int userId, int id);
    }
}
