using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Interfaces;
using JopApp.Service.ServiceInterface;

namespace JopApp.Service.Services
{
    public class ResumeService  :IResumeService
    {
        private readonly IUnitOfWork work;

        public ResumeService(IUnitOfWork work)
        {
            this.work = work;
        }
    }
}
