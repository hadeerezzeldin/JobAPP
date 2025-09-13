using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class LanguagesService : ILanguageService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<LanguagesService> log;

        public LanguagesService(IUnitOfWork work, ILogger<LanguagesService> log)
        {
            this.work = work;
            this.log = log;
        }

     

        public async  Task<List<LanguageDto>> GetAll()
        {
            try
            {
                var result = await work.Languages.GetAllAsync();
                return result.Select(l => new LanguageDto
                {
                    Id = l.Id,
                    UserProfileId = l.UserProfileId,
                    Name = l.Name,
                    ProficiencyLevel = l.ProficiencyLevel,

                }).ToList() ?? new List<LanguageDto>();
            }
            catch (Exception ex)
            {
                log.LogError("Error During All Languages",ex);

                throw;
            }


           
        }

        public async Task AddLanguage(AddLanguageDto addLanguageDto)
        {
            try
            {
                var user = await work.UserProfile.GetByIdAsync(addLanguageDto.UserProfileId);
                if (user == null) 
                    throw new KeyNotFoundException("This user is not found");

                Languages newLanguage = new Languages()
                {
                    UserProfileId = addLanguageDto.UserProfileId,
                    Name = addLanguageDto.Name,
                    ProficiencyLevel= addLanguageDto.ProficiencyLevel,

                };
                await work.Languages.AddAsync(newLanguage);
                await work.SaveAsync();

            }
            catch (Exception ex)
            {
                log.LogError("Error During Adding Language",ex);

                throw;
            }
        }

        public async Task<LanguageDto> GetLanguageById(int id)
        {
           var result = await work.Languages.GetByIdAsync(id);
            if (result == null)
                return null;
            return new LanguageDto()
            {
                UserProfileId = result.UserProfileId,
                Name = result.Name,
                ProficiencyLevel = result.ProficiencyLevel,
            };
        }

        public async Task Delete(int id)
        {
            try
            {
                var entity = await GetLanguageById(id);
                if (entity == null)
                    return;
                await work.Languages.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex )
            {
                log.LogError("Error During Delete LAnguage",ex);
                throw;
            }



        }

        public async Task Update(int id,LanguageDto updateRequest)
        {
            try
            {
                await GetLanguageById(id);
                if (updateRequest == null)
                    return;
                Languages updtedLAnguage = new Languages()
                {
                    Id = updateRequest.Id,

                    Name = updateRequest.Name,
                    ProficiencyLevel = updateRequest.ProficiencyLevel,
                };
                await work.Languages.UpdateAsync(updtedLAnguage);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError("Error During Update Language",ex);


                throw;
            }
        }
    }
}
