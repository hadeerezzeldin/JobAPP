using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Interfaces;
using JopApp.Service.ServiceInterface;

namespace JopApp.Service.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUnitOfWork work;

        public UserProfileService(IUnitOfWork work)
        {
            this.work = work;
        }
    }
}
