using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.Helper;
using JopApp.Service.DTOs;
using JopApp.Service.Mapping;
using JopApp.Service.ServiceInterface;
using JopApp.Service.ServiceResponse;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<OrganizationService> log;
        private readonly CurrentUser current;

        public OrganizationService(IUnitOfWork work, ILogger<OrganizationService> log ,CurrentUser current)
        {
            this.work = work;
            this.log = log;
            this.current = current;
        }

      
        public async Task<ResponseWrapper<List<OrganizationDto>>> GetAll()
        {
            try
            {
                var response = new ResponseWrapper<List<OrganizationDto>>();
                var userProfile = await  current.GetCurrentUser();
                var result = await work.Organizations.GetAllOrganizationByUSerIdAsync(userProfile.Id);
                if(result==null || result.Count == 0)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                if(userProfile== null)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                //return result.Select(o => new OrganizationDto
                //{
                //    Id = o.Id,
                //    Name = o.Name,
                //    Description = o.Description,
                //    StartDate = o.StartDate,
                //    EndDate = o.EndDate,
                //    //userId = o.UserProfileId,

                //}).ToList() ?? new List<OrganizationDto>();
               response.Data= result.Select(o => o.ToGetDto()).ToList() ?? new List<OrganizationDto>();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while retrieving organizations.");

                throw;
            }
        }

        public async Task<ResponseWrapper<OrganizationDto>> GetOrganizationById(int id)
        {
            var response = new ResponseWrapper<OrganizationDto>();
            var userProfile = await current.GetCurrentUser();   
            var data =await work.Organizations.GetOrganizationByIdByUSerId(userProfile.Id, id);
            if (data == null)
            {
                response.Errors.Add(ErrorTypes.NotFound);
                return response;
            }
            if(userProfile == null)
            {
                response.Errors.Add(ErrorTypes.Unauthorized);
                return response;
            }
            //return new OrganizationDto()
            //{
            //    Id = data.Id,
            //    Name = data.Name,
            //    Description = data.Description,
            //    StartDate = data.StartDate,
            //    EndDate = data.EndDate
            //};
           response.Data= data.ToGetDto();
            return response;
        }
        public async Task DeleteOrganization(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var entity = await work.Organizations.GetOrganizationByIdByUSerId(userProfile.Id, id);
                if (entity == null)
                    throw new Exception("Organization Not Found");
                await work.Organizations.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Add Delete Organization");
                
                throw;
            }
        }

        public async Task<ResponseWrapper<Organizations>> AddOrganization(AddOrganizationDto addOrganizationDto)
        {
            try
            {
                var response = new ResponseWrapper<Organizations>();
                var userProfile = await current.GetCurrentUser();
                if (addOrganizationDto == null)
                 {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                if(userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                //Organizations newOrganization = new Organizations()
                //{

                //    Name = addOrganizationDto.Name,
                //    Description = addOrganizationDto.Description,
                //    StartDate = addOrganizationDto.StartDate,
                //    EndDate = addOrganizationDto.EndDate,
                //    UserProfileId = userProfile.Id
                //};
                var newOrganization = addOrganizationDto.ToEntity();
                newOrganization.UserProfileId = userProfile.Id;
                await work.Organizations.AddAsync(newOrganization);
                await work.SaveAsync();
                 response.Data=newOrganization;
                return response;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Add New Organization");
                throw;
            }
        }

        public async Task<ResponseWrapper<Organizations>> UpdateOrganization(int id, UpdateOrganizationDto updteRequest)
        {
            try
            {
                var response = new ResponseWrapper<Organizations>();
                var userProfile = await current.GetCurrentUser();

                var organizzation = await work.Organizations.GetOrganizationByIdByUSerId(userProfile.Id, id);
                if (organizzation == null)
                    throw new KeyNotFoundException($"This Organization with id{id} Not Found");


                //organizzation.Id = updteRequest.Id;
                //organizzation.Name = updteRequest.Name;
                //organizzation.Description = updteRequest.Description;
                //organizzation.StartDate = updteRequest.StartDate;
                //organizzation.EndDate = updteRequest.EndDate;
                organizzation.ToUpdateDto(updteRequest);
                organizzation.UserProfileId = userProfile.Id;

                await work.Organizations.UpdateAsync(organizzation);
                await work.SaveAsync();
               response.Data=organizzation;
                return response;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Update Education");
                throw;
            }

        }
    }
}
