using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;

namespace JopApp.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly JobAppContext context;
        private  IGenericRepository<UserProfile> userProfileRepository;
        private  IGenericRepository<Resume> resumeRepository;
        private  IGenericRepository<Experience> experienceRepository;
        private  IGenericRepository<Education> educationRepository;
        private  IGenericRepository<Certificates> certificatesRepository;
        private IGenericRepository<Projects> projectsRepository;
        private IGenericRepository<Languages> languagesRepository;
        private  IGenericRepository<Organizations> organizationsRepository;

        public UnitOfWork(JobAppContext context)
        {
            this.context = context;
        }
        public IGenericRepository<UserProfile> UserProfile => userProfileRepository??= new GenericRepository<UserProfile>(context);

        public IGenericRepository<Resume> Resume => resumeRepository??= new GenericRepository<Resume>(context);

        public IGenericRepository<Education> Education => educationRepository??= new GenericRepository<Education>(context);

        public IGenericRepository<Experience> Experience => experienceRepository??= new GenericRepository<Experience>(context);

        public IGenericRepository<Certificates> Certificates => certificatesRepository??= new GenericRepository<Certificates>(context);

        public IGenericRepository<Projects> Projects => projectsRepository??= new GenericRepository<Projects>(context);

        public IGenericRepository<Languages> Languages => languagesRepository??= new  GenericRepository<Languages>(context);

        public IGenericRepository<Organizations> Organizations => organizationsRepository??= new GenericRepository<Organizations>(context);

        public void Dispose()
        {
            context.Dispose();
        }

        public async Task<int> SaveAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
