using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceResponse;

namespace JopApp.Service.ServiceInterface
{
    public interface IOrganizationService
    {
        Task<ResponseWrapper<List<OrganizationDto>>> GetAll();
        Task<ResponseWrapper<OrganizationDto>> GetOrganizationById(int id);
        Task DeleteOrganization(int id);
        Task<ResponseWrapper<OrganizationDto>> AddOrganization(AddOrganizationDto dto);
        Task<ResponseWrapper<OrganizationDto>> UpdateOrganization(int id, UpdateOrganizationDto org);
    }
}
