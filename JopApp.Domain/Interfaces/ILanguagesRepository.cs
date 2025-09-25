using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public interface ILanguagesRepository : IGenericRepository<Languages>
    {
        Task<List<Languages>> GetAllLanguagesByUSerIdAsync(int userId);
        Task<Languages> GetLanguagesByIdByUSerId(int userId, int idd);
    }
}
