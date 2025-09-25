using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Service.DTOs;

namespace JopApp.Service.ServiceInterface
{
    public interface IOrganizationService
    {
        Task<List<OrganizationDto>> GetAll();
        Task<OrganizationDto> GetOrganizationById(int id);
        Task DeleteOrganization(int id);
        Task AddOrganization(AddOrganizationDto dto);
        Task UpdateOrganization(int id, UpdateOrganizationDto org);
    }
}
