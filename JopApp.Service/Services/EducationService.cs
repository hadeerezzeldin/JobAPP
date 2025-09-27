using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;
using JopApp.Infrastructure.Helper;
using JopApp.Service.DTOs;
using JopApp.Service.Mapping;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class EducationService : IEducationService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger log;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly JobAppContext context;
        private readonly CurrentUser current;

        public EducationService(IUnitOfWork work, ILogger<EducationService> log , IHttpContextAccessor httpContextAccessor , JobAppContext context, CurrentUser current) 
        {
            this.work = work;
            this.log = log;
            this.httpContextAccessor = httpContextAccessor;
            this.context = context;
            this.current = current;
        }

      

        public  async Task<List<EducationDto>> GetAllEducationsAsync()
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var result = await work.Education.GetAllEducationByUSerIdAsync(userProfile.Id);
                //return result.Select(e => new EducationDto
                //{
                //    Id = e.Id,
                //    SchoolName = e.SchoolName,
                //    FieldOfStudy = e.FieldOfStudy,
                //    Degree = e.Degree,
                //    Description = e.Description,
                //    StartDate = e.StartDate,
                //    EndDate = e.EndDate,
                //    userId = e.UserProfileId,

                //}).ToList()?? new List<EducationDto>();

            //mapping with extension 
            return result.Select(e=>e.ToGetDto()).ToList() ?? new List<EducationDto>();

            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Get All Educations");
                throw;
            }
        }


        public async Task<Education> AddEducationAsync(AddEductionDto addEductionDto)
        {
            try
            {
                
                //var userId = httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                //var userProfile = await context.UserProfile.FirstOrDefaultAsync(u=>u.userId == userId);
                var userProfile = await current.GetCurrentUser();
                //Education newEducation = new Education()
                //{
                  
                //    SchoolName = addEductionDto.SchoolName,
                //    FieldOfStudy = addEductionDto.FieldOfStudy,
                //    Degree = addEductionDto.Degree,
                //    Description = addEductionDto.Description,
                //    StartDate = addEductionDto.StartDate,
                //    EndDate = addEductionDto.EndDate,
                //    UserProfileId = userProfile.Id

                //};

                var newEducation = addEductionDto.ToEntity();
                newEducation.UserProfileId = userProfile.Id;
                await  work.Education.AddAsync(newEducation);
                    await work.SaveAsync();
                return newEducation;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Add Education");
                throw;
            }
        }

        public async Task<EducationDto> GetById(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var result = await work.Education.GetEducationByIdByUSerId(userProfile.Id, id);
            
                if (result.UserProfileId != userProfile.Id)
                    throw new UnauthorizedAccessException("You are not allowed to access this Education record");

              if(result == null)
                    throw new KeyNotFoundException($"Education with Id {id} not found.");
                //return new EducationDto
                //{
                //    Id = result.Id,
                //    SchoolName = result.SchoolName,
                //    FieldOfStudy = result.FieldOfStudy,
                //    Degree = result.Degree,
                //    Description = result.Description,
                //    StartDate = result.StartDate,
                //    EndDate = result.EndDate,
                //    userId = result.UserProfileId,
                //};

              return result.ToGetDto();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error during Get Education By Id");
                throw;
            }

        }

        public async Task<Education> UpdateEducationAsync(int id, UpdateEductionDto updateRequest)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var existingEducation = await work.Education.GetEducationByIdByUSerId(userProfile.Id, id);


                if (existingEducation == null)
                    throw new KeyNotFoundException($"Education with Id {id} not found.");

                //existingEducation.Id = updateRequest.Id;
                //existingEducation.SchoolName = updateRequest.SchoolName;
                //existingEducation.FieldOfStudy = updateRequest.FieldOfStudy;
                //existingEducation.Degree = updateRequest.Degree;
                //existingEducation.Description = updateRequest.Description;
                //existingEducation.StartDate = updateRequest.StartDate;
                //existingEducation.EndDate = updateRequest.EndDate;
                //existingEducation.UserProfileId = userProfile.Id;


                existingEducation.ToUpdateDto(updateRequest);
                await  work.Education.UpdateAsync(existingEducation);
                await work.SaveAsync();
                return existingEducation;
            }
           
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Update Education");
                throw;
            }
        }

        public async Task DeleteEducationAsync(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                var entity = await work.Education.GetEducationByIdByUSerId(userProfile.Id, id);
                if(entity == null)
                    throw new KeyNotFoundException($"Education with Id {id} not found.");
                await work.Education.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError(ex,"Error During Delete Education");
                throw;
            }
        }
    }
}
