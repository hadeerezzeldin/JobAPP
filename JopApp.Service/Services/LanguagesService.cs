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

     

        public async  Task<List<LanguageDto>> GetAll()
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var result = await work.Languages.GetAllLanguagesByUSerIdAsync(userProfile.Id);
                //--Manual Mapping----
                //return result.Select(l => new LanguageDto
                //{
                //    Id = l.Id,
                //    Name = l.Name,
                //    ProficiencyLevel = l.ProficiencyLevel,
                //    userId = l.UserProfileId,

                //}).ToList() ?? new List<LanguageDto>();
                //---Mapping with Extension Methods----
                return result.Select(l => l.ToGetDto()).ToList() ?? new List<LanguageDto>();
            }
            catch (Exception ex)
            {
                log.LogError("Error During All Languages",ex);

                throw;
            }


           
        }

        public async Task<Languages> AddLanguage(AddLanguageDto addLanguageDto)
        {
            try
            {
               
                var userProfile = await current.GetCurrentUser();

                //Languages newLanguage = new Languages()
                //{
                    
                //    Name = addLanguageDto.Name,
                //    ProficiencyLevel= addLanguageDto.ProficiencyLevel,
                //    UserProfileId = userProfile.Id,

                //};

                var newLanguage = addLanguageDto.ToEntity();
                newLanguage.UserProfileId = userProfile.Id;
                await work.Languages.AddAsync(newLanguage);
                await work.SaveAsync();
                return newLanguage;

            }
            catch (Exception ex)
            {
                log.LogError("Error During Adding Language",ex);

                throw;
            }
        }

        public async Task<LanguageDto> GetLanguageById(int id)
        {
            var userProfile = await current.GetCurrentUser();
            var result = await work.Languages.GetLanguagesByIdByUSerId(userProfile.Id, id);
            if (result == null)
                return null;
            //return new LanguageDto()
            //{
            //    Id=result.Id,
            //    Name = result.Name,
            //    ProficiencyLevel = result.ProficiencyLevel,
            //    userId = result.UserProfileId,
            //};
            return result.ToGetDto();
        }

        public async Task Delete(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var entity = await work.Languages.GetLanguagesByIdByUSerId(userProfile.Id, id);
                if (entity == null)
                    throw new KeyNotFoundException($"This Language with id {id} Not Found");
                await work.Languages.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex )
            {
                log.LogError("Error During Delete LAnguage",ex);
                throw;
            }



        }

        public async Task<Languages> Update(int id,UpdateLanguageDto updateRequest)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var exisitingLanguage = await work.Languages.GetLanguagesByIdByUSerId(userProfile.Id, id);

                if (updateRequest == null)
                    return null;

                //exisitingLanguage.Id = updateRequest.Id;
                //exisitingLanguage.Name = updateRequest.Name;
                //exisitingLanguage.ProficiencyLevel = updateRequest.ProficiencyLevel;
                //exisitingLanguage.UserProfileId = userProfile.Id;


                exisitingLanguage .ToUpdateDto(updateRequest);
                exisitingLanguage.UserProfileId = userProfile.Id;

                await work.Languages.UpdateAsync(exisitingLanguage);
                await work.SaveAsync();
                return exisitingLanguage;
            }
            catch (Exception ex)
            {
                log.LogError("Error During Update Language",ex);

                throw;
            }
        }
    }
}
