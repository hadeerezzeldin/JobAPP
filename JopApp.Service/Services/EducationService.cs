using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class EducationService : IEducationService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger log;

        public EducationService(IUnitOfWork work, ILogger<EducationService> log) 
        {
            this.work = work;
            this.log = log;
        }

      

        public  async Task<List<EducationDto>> GetAllEducationsAsync()
        {
            try
            {
                var result = await work.Education.GetAllAsync();
                return result.Select(e => new EducationDto
                {
                    Id = e.Id,
                    UserProfileId = e.UserProfileId,
                    SchoolName = e.SchoolName,
                    FieldOfStudy = e.FieldOfStudy,
                    Degree = e.Degree,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,

                }).ToList()?? new List<EducationDto>();

            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Get All Educations");
                throw;
            }
        }


        public async Task AddEducationAsync(AddEductionDto edto)
        {
            try
            {
                var user = await work.UserProfile.GetByIdAsync(edto.UserProfileId);
                if(user == null)
                    throw new KeyNotFoundException($"UserProfile with Id {edto.UserProfileId} not found.");

                if (String.IsNullOrEmpty(edto.UserProfileName) || user.FirstName != edto.UserProfileName)
                {
                    throw new Exception("User profile name does not match the ID");

                }
                Education newEducation = new Education()
                {
                    UserProfileId = edto.UserProfileId,
                    SchoolName = edto.SchoolName,
                    FieldOfStudy = edto.FieldOfStudy,
                    Degree = edto.Degree,
                    Description = edto.Description,
                    StartDate = edto.StartDate,
                    EndDate = edto.EndDate,

                };
                    await  work.Education.AddAsync(newEducation);
                    await work.SaveAsync();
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
                var result = await work.Education.GetByIdAsync(id);
                if (result == null)
                    return null;
                return new EducationDto
                {
                    Id = result.Id,
                    UserProfileId = result.UserProfileId,
                    SchoolName = result.SchoolName,
                    FieldOfStudy = result.FieldOfStudy,
                    Degree = result.Degree,
                    Description = result.Description,
                    StartDate = result.StartDate,
                    EndDate = result.EndDate,
                };
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error during Get Education By Id");
                throw;
            }

        }

        public async Task UpdateEducationAsync(int id, UpdateEductionDto edto)
        {
            try
            {
                var existingEducation = work.Education.GetByIdAsync(id);
                if (existingEducation == null)
                    throw new KeyNotFoundException($"Education with Id {id} not found.");
                Education updatedEducation = new Education()
                {
                    Id = edto.Id,
                    UserProfileId = edto.UserProfileId,
                    SchoolName = edto.SchoolName,
                    FieldOfStudy = edto.FieldOfStudy,
                    Degree = edto.Degree,
                    Description = edto.Description,
                    StartDate = edto.StartDate,
                    EndDate = edto.EndDate,
                };
               await  work.Education.UpdateAsync(updatedEducation);
                await work.SaveAsync();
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
                var entity = await work.Education.GetByIdAsync(id);
                if(entity == null)
                    throw new KeyNotFoundException($"Education with Id {id} not found.");
                await work.Education.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                log.LogError(ex,"Error During Delete Education");
                throw;
            }
        }
    }
}
