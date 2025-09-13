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
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class ExperienceService : IExperienceService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<ExperienceService> log;

        public ExperienceService(IUnitOfWork work, ILogger<ExperienceService> log)
        {
            this.work = work;
            this.log = log;
        }

      
        public async Task<List<ExperienceDto>> GetAll()
        {
            try
            {
                var data = await work.Experience.GetAllAsync();

                return data.Select(e => new ExperienceDto
                {
                    Id = e.Id,
                    UserProfileId = e.UserProfileId,
                    Title = e.Title,
                    Description = e.Description,
                    CompanyName = e.CompanyName,
                    Position = e.Position,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                }).ToList() ?? new List<ExperienceDto>();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Get All Experiences");
                throw;
            }
        }
        public async Task AddExperience(AddExperienceDto addExperienceDto)
        {
            try
            {
                var user = await work.UserProfile.GetByIdAsync(addExperienceDto.UserProfileId);
                if (user == null)
                {
                    throw new KeyNotFoundException("User Should not be null");
                }
                if (String.IsNullOrEmpty(addExperienceDto.UserName) || addExperienceDto.UserName != user.FirstName)
                {
                    throw new Exception("User profile name does not match the ID");

                }
                Experience newExperience = new Experience()
                {
                    UserProfileId = addExperienceDto.UserProfileId,
                    Title = addExperienceDto.Title,
                    Description = addExperienceDto.Description,
                    CompanyName = addExperienceDto.CompanyName,
                    Position = addExperienceDto.Position,
                    StartDate = addExperienceDto.StartDate,
                    EndDate = addExperienceDto.EndDate

                };
                await work.Experience.AddAsync(newExperience);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Add New Experience");
                throw;
            }
        }

     

        public async Task<ExperienceDto> GetById(int id)
        {
            try
            {
                var experience = await work.Experience.GetByIdAsync(id);
                if(experience == null)
                {
                    return null;
                }
                else
                {
                    return new ExperienceDto()
                    {
                        UserProfileId = experience.UserProfileId,
                        Title = experience.Title,
                        CompanyName =experience.CompanyName,
                        Position = experience.Position,
                        StartDate = experience.StartDate,
                        EndDate = experience.EndDate
                    };
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task DeleteExperience(int id)
        {
            try
            {
                var entity = await work.Experience.GetByIdAsync(id);
                if (entity == null)
                {
                    throw new KeyNotFoundException("This Experience Not Found");
                }
                await work.Experience.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError(ex,"Error During Delete Experience");

                throw;
            }
        }

        public async Task Update(int id,UpdateExperienceDto updateRequest)
        {
            try
            {
                var experience = await work.Experience.GetByIdAsync(id);
                if (experience == null)
                {
                    throw new KeyNotFoundException("This Experience Not  Found");
                }
                Experience updatedExperience = new Experience()
                {
                    UserProfileId = updateRequest.UserProfileId,
                    CompanyName = updateRequest.CompanyName,
                    Title = updateRequest.Title,
                    Position = updateRequest.Position,
                    StartDate = updateRequest.StartDate,
                    EndDate = updateRequest.EndDate,

                };
                await work.Experience.UpdateAsync(updatedExperience);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Update Experience");

                throw;
            }
     
        }
    }


}
