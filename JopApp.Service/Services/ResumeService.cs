using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.Helper;
using JopApp.Service.DTOs;
using JopApp.Service.Mapping;
using JopApp.Service.ServiceInterface;
using JopApp.Service.ServiceResponse;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class ResumeService  :IResumeService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<ResumeService> log;
        private readonly CurrentUser current;

        public ResumeService(IUnitOfWork work ,ILogger<ResumeService> log, CurrentUser current)
        {
            this.work = work;
            this.log = log;
            this.current = current;
        }

        public async Task<ResponseWrapper<ResumesDto>> AddResume([FromBody] AddResumeDto addResumeDto)
        {
            try
            {
                var response = new ResponseWrapper<ResumesDto>();
                var userProfile = await current.GetCurrentUser();
                if(userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                if(addResumeDto == null)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                if(!Uri.TryCreate(addResumeDto.Url, UriKind.Absolute, out var uri))
                {
                   response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                //Resume newResume = new Resume
                //{
                //    Url = addResumeDto.Url,
                //    UploadedAt = addResumeDto.UploadedAt
                //};

                Resume newResume = addResumeDto.ToEntity();
                newResume.UserProfileId = userProfile.Id;
                await work.Resume.AddAsync(newResume);
                await work.SaveAsync();
                //return new AddResumeDto
                //{

                //    Url = newResume.Url,
                //   UploadedAt= newResume.UploadedAt
                //};

                //response.Data = new AddResumeDto
                //{

                //    Url = newResume.Url,
                //    UploadedAt = newResume.UploadedAt
                //};
                response.Data = newResume.ToGetDto();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError("Error During Add New Resume", ex);
                throw;
            }
        }

      

        public async Task<ResponseWrapper<List<ResumesDto>>> GetAll()
        {
            try
            {
                var response = new ResponseWrapper<List<ResumesDto>>();
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                var resumes = await work.Resume.GetAllResumesByUserIdAsync(userProfile.Id);
                if(resumes == null || resumes.Count == 0)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                //return resumes.Select(r => new ResumesDto
                //{
                //    Id = r.Id,
                //    Url = r.Url,
                //    UploadedAt = r.UploadedAt,
                //    userId = r.UserProfileId

                //}).ToList()?? new List<ResumesDto>();

                //response.Data = resumes.Select(r => new ResumesDto
                //{
                //    Id = r.Id,
                //    Url = r.Url,
                //    UploadedAt = r.UploadedAt,
                //    userId = r.UserProfileId

                //}).ToList() ?? new List<ResumesDto>();

                response.Data = resumes.Select(resumes => resumes.ToGetDto()).ToList() ?? new List<ResumesDto>();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError("Error During Get All Resumes", ex);
                throw;
            }
        }

        public async Task<ResponseWrapper<ResumesDto>> GetById(int id)
        {
            try
            {
                var response= new ResponseWrapper<ResumesDto>();
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                   response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                var resume = await work.Resume.GetResumeByIdByUserIdAsync(userProfile.Id, id);
                if (resume == null)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                //return new ResumesDto
                //{
                //    Id = resume.Id,
                //    Url = resume.Url,
                //    UploadedAt = resume.UploadedAt,
                //    userId = resume.UserProfileId
                //};
                //response.Data= new ResumesDto
                //{
                //    Id = resume.Id,
                //    Url = resume.Url,
                //    UploadedAt = resume.UploadedAt,
                //    userId = resume.UserProfileId
                //};

                response.Data= resume.ToGetDto();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Get Resume By Id");
                throw;
            }
        }

        public async Task<ResponseWrapper<ResumesDto>> Update(int id, UpdateResumeDto updateResumeDto)
        {
            try
            {
                var response = new ResponseWrapper<ResumesDto>();
                var userProfile = await current.GetCurrentUser();
                if(userProfile == null)
                {
                   response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                var exisitingResume= await work.Resume.GetResumeByIdByUserIdAsync(userProfile.Id, id);
                if(updateResumeDto.Id != id)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                if(updateResumeDto.Id != id)
                {
                    response.Errors.Add(ErrorTypes.InternalServerError);
                    return response;
                }
                if (exisitingResume == null)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                //exisitingResume.Id = updateResumeDto.Id;
                //exisitingResume.Url = updateResumeDto.Url;
                //exisitingResume.UploadedAt = updateResumeDto.UploadedAt;
                //exisitingResume.UserProfileId = userProfile.Id;
               
                exisitingResume.ToUpdate(updateResumeDto);
                await work.Resume.UpdateAsync(exisitingResume);
                await work.SaveAsync();
                //return new ResumesDto
                //{
                //    Id = exisitingResume.Id,
                //    Url = exisitingResume.Url,
                //    UploadedAt = exisitingResume.UploadedAt,
                //    userId = exisitingResume.UserProfileId
                //};

                //response.Data = new ResumesDto
                //{
                //    Id = exisitingResume.Id,
                //    Url = exisitingResume.Url,
                //    UploadedAt = exisitingResume.UploadedAt,
                //    userId = exisitingResume.UserProfileId
                //};

                response.Data = exisitingResume.ToGetDto();
               
                return response;

            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Update Resume");
                throw;
            }
        }

        public async Task Delete(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if(userProfile== null)
                {
                    throw new UnauthorizedAccessException("You are not authorized to delete this resume");
                }
                var resume = await work.Resume.GetResumeByIdByUserIdAsync(userProfile.Id, id);
                if (resume == null || id==null)
                {
                    throw new KeyNotFoundException("Resume not found");
                }
                await work.Resume.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Delete Resume");
                throw;
            }
        }
    }
}
