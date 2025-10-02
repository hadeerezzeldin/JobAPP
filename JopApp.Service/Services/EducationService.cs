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
using JopApp.Service.ServiceResponse;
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

      

        public  async Task<ResponseWrapper<List<EducationDto>>> GetAllEducationsAsync()
        {
            try
            {
                var response = new ResponseWrapper<List<EducationDto>>();
                var userProfile = await current.GetCurrentUser();
                var result = await work.Education.GetAllEducationByUSerIdAsync(userProfile.Id);
                if(result.Count==0)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
            //mapping with extension 
                 response.Data= result.Select(e=>e.ToGetDto()).ToList() ?? new List<EducationDto>();
                return response;
                //-- Manual Mapping--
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

            }
            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error During Get All Educations");
                throw;
            }
        }


        public async Task<ResponseWrapper<EducationDto>> AddEducationAsync(AddEductionDto addEductionDto)
        {
            try
            {
                var response = new ResponseWrapper<EducationDto>();
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                if(addEductionDto == null)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                var newEducation = addEductionDto.ToEntity();
                newEducation.UserProfileId = userProfile.Id;
                await  work.Education.AddAsync(newEducation);
                    await work.SaveAsync();
                response.Data= newEducation.ToGetDto();
                return response;

                //Manual Mappig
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
            }
            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error During Add Education");
                throw;
            }
        }

        public async Task<ResponseWrapper<EducationDto>> GetById(int id)
        {
            try
            {
                var response = new ResponseWrapper<EducationDto>();
                var userProfile = await current.GetCurrentUser();
                var result = await work.Education.GetEducationByIdByUSerId(userProfile.Id, id);
            
                if (result.UserProfileId != userProfile.Id)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }

              if(result == null)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }

                //--Mapping with Extension Methods---
                response.Data= result.ToGetDto();
                return response;
                //--Manual Mappimg=--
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


            }
            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error during Get Education By Id");
                throw;
            }

        }

        public async Task<ResponseWrapper<EducationDto>> UpdateEducationAsync(int id, UpdateEductionDto updateRequest)
        {
            try
            {
                var response = new ResponseWrapper<EducationDto>();
                var userProfile = await current.GetCurrentUser();
                    if (userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                var existingEducation = await work.Education.GetEducationByIdByUSerId(userProfile.Id, id);
                if (existingEducation == null)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                if (updateRequest.Id != id)
                {
                    response.Errors.Add(ErrorTypes.InternalServerError);
                    return response;
                }

             
         
                existingEducation.ToUpdateDto(updateRequest);
                existingEducation.UserProfileId = userProfile.Id;   
                await  work.Education.UpdateAsync(existingEducation);
                await work.SaveAsync();
                response.Data= existingEducation.ToGetDto();
                return response;
                // Line 179 Manual Mapping
                //existingEducation.Id = updateRequest.Id;
                //existingEducation.SchoolName = updateRequest.SchoolName;
                //existingEducation.FieldOfStudy = updateRequest.FieldOfStudy;
                //existingEducation.Degree = updateRequest.Degree;
                //existingEducation.Description = updateRequest.Description;
                //existingEducation.StartDate = updateRequest.StartDate;
                //existingEducation.EndDate = updateRequest.EndDate;
                //existingEducation.UserProfileId = userProfile.Id;
            }

            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error During Update Education");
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
                log.LogError(ex.Message,"Error During Delete Education");
                throw;
            }
        }
    }
}
