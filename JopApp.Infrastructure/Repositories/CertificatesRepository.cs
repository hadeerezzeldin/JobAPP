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
   public class CertificatesRepository : GenericRepository<Certificates> , ICertificatesRepository
    {
        

        public CertificatesRepository( JobAppContext context) : base(context)
        {
            
        }
    }
}
