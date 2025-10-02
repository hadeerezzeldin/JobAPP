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
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class ExperienceService : IExperienceService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<ExperienceService> log;
        private readonly CurrentUser current;

        public ExperienceService(IUnitOfWork work, ILogger<ExperienceService> log , CurrentUser current)
        {
            this.work = work;
            this.log = log;
            this.current = current;
        }


        public async Task<ResponseWrapper<List<ExperienceDto>>> GetAll()
        {
            try
            {
                var response = new ResponseWrapper<List<ExperienceDto>>();
                var userProfile = await current.GetCurrentUser();
                var data = await work.Experience.GetAllExperienceByUSerIdAsync(userProfile.Id);
                if (data == null || data.Count == 0)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                //return data.Select(e => new ExperienceDto
                //{
                //    Id = e.Id,
                //    Title = e.Title,
                //    Description = e.Description,
                //    CompanyName = e.CompanyName,
                //    Position = e.Position,
                //    StartDate = e.StartDate,
                //    EndDate = e.EndDate,
                //    userId = e.UserProfileId,
                //}).ToList() ?? new List<ExperienceDto>();

               response.Data =data.Select(ex=>ex.ToGetDto()).ToList()?? new List<ExperienceDto>();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error During Get All Experiences");
                throw;
            }
        }
        public async Task<ResponseWrapper<ExperienceDto>> AddExperience(AddExperienceDto addExperienceDto)
        {
            try
            {
                var response= new ResponseWrapper<ExperienceDto>();
             var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                if (addExperienceDto == null)
                {
                   response.Errors.Add(ErrorTypes.InternalServerError);
                    return response;
                }
                //Experience newExperience = new Experience()
                //{
                //    Title = addExperienceDto.Title,
                //    Description = addExperienceDto.Description,
                //    CompanyName = addExperienceDto.CompanyName,
                //    Position = addExperienceDto.Position,
                //    StartDate = addExperienceDto.StartDate,
                //    EndDate = addExperienceDto.EndDate,
                //    UserProfileId = userProfile.Id

                //};
                var newExperience = addExperienceDto.ToEntity();
                newExperience.UserProfileId = userProfile.Id;
                await work.Experience.AddAsync(newExperience);
                await work.SaveAsync();
                 response.Data= newExperience.ToGetDto();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error During Add New Experience");
                throw;
            }
        }

     

        public async Task<ResponseWrapper<ExperienceDto>> GetById(int id)
        {
            try
            {
                var response = new ResponseWrapper<ExperienceDto>();
                var userProfile = await current.GetCurrentUser();
                if(userProfile== null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                var experience = await work.Experience.GetExperienceByIdByUSerId(userProfile.Id, id);
                if (experience == null)
                 { 
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                if (experience.UserProfileId != userProfile.Id)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                else
                {
                    //return new ExperienceDto()
                    //{
                    //    Id = experience.Id,
                    //    Title = experience.Title,
                    //    CompanyName = experience.CompanyName,
                    //    Position = experience.Position,
                    //    StartDate = experience.StartDate,
                    //    EndDate = experience.EndDate,
                    //    Description = experience.Description,
                    //    userId = experience.UserProfileId,
                    //};
                    response.Data= experience.ToGetDto();
                    return response;
                }
            }
            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error During Get Experience");
                throw;
            }
        }

        public async Task DeleteExperience(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var entity = await work.Experience.GetExperienceByIdByUSerId(userProfile.Id, id);
                if (entity.Id==null)
                    throw new KeyNotFoundException("This Experience Not Found");
                if (entity.UserProfileId != userProfile.Id)
                    throw new UnauthorizedAccessException("You are not allowed to delete this Experience record");
                await work.Experience.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError(ex.Message,"Error During Delete Experience");
                throw;
            }
        }

        public async Task <ResponseWrapper<ExperienceDto>> Update(int id,UpdateExperienceDto updateRequest)
        {
            try
            {
                var response = new ResponseWrapper<ExperienceDto>();
                var userProfile = await current.GetCurrentUser();

                var experience = await work.Experience.GetExperienceByIdByUSerId(userProfile.Id, id);
                if(updateRequest.Id!= id)
                {
                    response.Errors.Add(ErrorTypes.InternalServerError);
                    return response;

                }
                if (experience == null)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                if(experience.UserProfileId != userProfile.Id)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }

                //experience.CompanyName = updateRequest.CompanyName;
                //experience.Title = updateRequest.Title;
                //experience.Position = updateRequest.Position;
                //experience.Description = updateRequest.Description;
                //experience.StartDate = updateRequest.StartDate;
                //experience.EndDate = updateRequest.EndDate;
                experience.ToUpdateDto(updateRequest);
                experience.UserProfileId = userProfile.Id;


                await work.Experience.UpdateAsync(experience);
                await work.SaveAsync();
               response.Data= experience.ToGetDto();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error During Update Experience");

                throw;
            }
     
        }
    }


}
