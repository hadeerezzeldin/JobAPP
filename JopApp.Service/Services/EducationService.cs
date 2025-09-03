using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Interfaces;
using JopApp.Service.ServiceInterface;

namespace JopApp.Service.Services
{
    public class EducationService : IEducationService
    {
        private readonly IUnitOfWork work;

        public EducationService(IUnitOfWork work)
        {
            this.work = work;
        }
    }
}
