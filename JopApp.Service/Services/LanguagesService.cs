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
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class LanguagesService : ILanguageService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<LanguagesService> log;
        private readonly CurrentUser current;

        public LanguagesService(IUnitOfWork work, ILogger<LanguagesService> log, CurrentUser current)
        {
            this.work = work;
            this.log = log;
            this.current = current;
        }

     

        public async  Task<ResponseWrapper<List<LanguageDto>>> GetAll()
        {
            try
            {
                var response = new ResponseWrapper<List<LanguageDto>>();
                var userProfile = await current.GetCurrentUser();
                var result = await work.Languages.GetAllLanguagesByUSerIdAsync(userProfile.Id);
                if (result == null || result.Count == 0)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                if(userProfile==null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                //--Manual Mapping----
                //return result.Select(l => new LanguageDto
                //{
                //    Id = l.Id,
                //    Name = l.Name,
                //    ProficiencyLevel = l.ProficiencyLevel,
                //    userId = l.UserProfileId,

                //}).ToList() ?? new List<LanguageDto>();
                //---Mapping with Extension Methods----
              response.Data= result.Select(l => l.ToGetDto()).ToList() ?? new List<LanguageDto>();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError("Error During All Languages",ex.Message);

                throw;
            }


           
        }

        public async Task<ResponseWrapper<LanguageDto>> AddLanguage(AddLanguageDto addLanguageDto)
        {
            try
            {
                var response = new ResponseWrapper<LanguageDto>();
               
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }

                //Languages newLanguage = new Languages()
                //{

                //    Name = addLanguageDto.Name,
                //    ProficiencyLevel= addLanguageDto.ProficiencyLevel,
                //    UserProfileId = userProfile.Id,

                //};
                if (addLanguageDto == null)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }

                var newLanguage = addLanguageDto.ToEntity();
                newLanguage.UserProfileId = userProfile.Id;
                await work.Languages.AddAsync(newLanguage);
                await work.SaveAsync();
               response.Data= newLanguage.ToGetDto();
                return response;

            }
            catch (Exception ex)
            {
                log.LogError("Error During Adding Language",ex.Message);

                throw;
            }
        }

        public async Task<ResponseWrapper<LanguageDto>> GetLanguageById(int id)
        {
            try
            {
                var response = new ResponseWrapper<LanguageDto>();
                var userProfile = await current.GetCurrentUser();
                if(userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                var result = await work.Languages.GetLanguagesByIdByUSerId(userProfile.Id, id);
                if (result == null)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                //return new LanguageDto()
                //{
                //    Id=result.Id,
                //    Name = result.Name,
                //    ProficiencyLevel = result.ProficiencyLevel,
                //    userId = result.UserProfileId,
                //};
               response.Data= result.ToGetDto();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError("Error During Get Language By Id", ex.Message);

                throw;
            }
        }

        public async Task Delete(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var entity = await work.Languages.GetLanguagesByIdByUSerId(userProfile.Id, id);
                if(userProfile == null)
                    throw new  UnauthorizedAccessException("You Are Not Authorized");

                if (entity == null)
                    throw new KeyNotFoundException($"This Language with id {id} Not Found");
                await work.Languages.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex )
            {
                log.LogError("Error During Delete LAnguage",ex.Message);
                throw;
            }



        }

        public async Task<ResponseWrapper<LanguageDto>> Update(int id,UpdateLanguageDto updateRequest)
        {
            try
            {
                var response = new ResponseWrapper<LanguageDto>();
                var userProfile = await current.GetCurrentUser();
                var exisitingLanguage = await work.Languages.GetLanguagesByIdByUSerId(userProfile.Id, id);

                if(userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                if(exisitingLanguage == null)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                if(updateRequest.Id != id)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                if (updateRequest == null)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }

                //exisitingLanguage.Id = updateRequest.Id;
                //exisitingLanguage.Name = updateRequest.Name;
                //exisitingLanguage.ProficiencyLevel = updateRequest.ProficiencyLevel;
                //exisitingLanguage.UserProfileId = userProfile.Id;


                exisitingLanguage .ToUpdateDto(updateRequest);
                exisitingLanguage.UserProfileId = userProfile.Id;

                await work.Languages.UpdateAsync(exisitingLanguage);
                await work.SaveAsync();
              response.Data= exisitingLanguage.ToGetDto();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError("Error During Update Language",ex.Message);

                throw;
            }
        }

     
    }
}
