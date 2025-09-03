using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;

namespace JopApp.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<UserProfile> UserProfile {  get; }
        IGenericRepository<Resume> Resume { get; }
        IGenericRepository<Education> Education { get; }
        IGenericRepository<Experience> Experience { get; }
        IGenericRepository<Certificates> Certificates { get; }
        IGenericRepository<Projects> Projects { get; }
        IGenericRepository<Languages> Languages { get; }    
        IGenericRepository<Organizations> Organizations { get; }

        Task<int> SaveAsync();


    }
}
