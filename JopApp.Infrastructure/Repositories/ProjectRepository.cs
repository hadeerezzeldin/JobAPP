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
    public class ProjectRepository : GenericRepository<Projects>, IProjectsRepository
    {
        public ProjectRepository(JobAppContext context):base(context)
        {
            
        }
    }
}
