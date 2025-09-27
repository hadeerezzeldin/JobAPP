using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.ServiceInterface
{
    public interface IOrganizationService
    {
        Task<List<OrganizationDto>> GetAll();
        Task<OrganizationDto> GetOrganizationById(int id);
        Task DeleteOrganization(int id);
        Task<Organizations> AddOrganization(AddOrganizationDto dto);
        Task<Organizations> UpdateOrganization(int id, UpdateOrganizationDto org);
    }
}
