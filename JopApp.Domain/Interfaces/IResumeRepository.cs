using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public interface IResumeRepository : IGenericRepository<Resume>
    {
        Task<List<Resume>> GetAllResumesByUserIdAsync(int userId);
        Task<Resume> GetResumeByIdByUserIdAsync(int userId, int id);

    }
}
