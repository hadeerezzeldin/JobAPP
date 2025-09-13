using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<OrganizationService> log;

        public OrganizationService(IUnitOfWork work, ILogger<OrganizationService> log)
        {
            this.work = work;
            this.log = log;
        }

      
        public async Task<List<OrganizationDto>> GetAll()
        {
            try
            {
                var result = await work.Organizations.GetAllAsync();
                return result.Select(o => new OrganizationDto
                {
                    Id = o.Id,
                    UserProfileId = o.UserProfileId,
                    Name = o.Name,
                    Description = o.Description,
                    StartDate = o.StartDate,
                    EndDate = o.EndDate
                }).ToList() ?? new List<OrganizationDto>();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while retrieving organizations.");

                throw;
            }
        }

        public async Task<OrganizationDto> GetOrganizationById(int id)
        {
            var data =await work.Organizations.GetByIdAsync(id);
            return new OrganizationDto()
            {
                Id = data.Id,
                UserProfileId = data.UserProfileId,
                Name = data.Name,
                Description = data.Description,
                StartDate = data.StartDate,
                EndDate = data.EndDate
            };
        }
        public async Task DeleteOrganization(int id)
        {
            var entity = await GetOrganizationById(id);
            if (entity == null)
                throw new Exception("Organization Not Found");
            await work.Organizations.DeleteAsync(id);
            await work.SaveAsync();
        }

        public async Task AddOrganization(AddOrganizationDto dto)
        {
            if (dto == null)
                throw new Exception("Organization Not Found");
            Organizations newOrganization = new Organizations()
            {
            
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate
            };
                await work.Organizations.AddAsync(newOrganization);
                await work.SaveAsync();
        }

        public async Task UpdateOrganization(int id, OrganizationDto org)
        {
            var myorg = await GetOrganizationById(id);
            if (myorg == null)
                throw new Exception("Organization Not Found");
            Organizations updatedOrganization = new Organizations()
            {
                Id = id,
                UserProfileId = org.UserProfileId,
                Name = org.Name,
                Description = org.Description,
                StartDate = org.StartDate,
                EndDate = org.EndDate
            };
            await work.Organizations.UpdateAsync(updatedOrganization);
            await work.SaveAsync();

        }
    }
}
