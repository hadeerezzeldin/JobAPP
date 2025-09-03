using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Interfaces;
using JopApp.Service.ServiceInterface;

namespace JopApp.Service.Services
{
    public class ProjectsService :IProjectService
    {
        private readonly IUnitOfWork work;

        public ProjectsService(IUnitOfWork work)
        {
            this.work = work;
        }
    }
}
