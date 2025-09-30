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
using JopApp.Service.ServiceInterface;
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

        public async Task<AddResumeDto> AddResume([FromBody] AddResumeDto addResumeDto)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if(userProfile == null)
                {
                    throw new UnauthorizedAccessException("You are not authorized to add a resume");
                }
                if(!Uri.TryCreate(addResumeDto.Url, UriKind.Absolute, out var uri))
                {
                    throw new ArgumentException("Invalid URL format");
                }
                var newResume = new Resume
                {
                    Url = addResumeDto.Url,
                    UploadedAt= addResumeDto.UploadedAt
                };
                newResume.UserProfileId = userProfile.Id;
                await work.Resume.AddAsync(newResume);
                await work.SaveAsync();
                return new AddResumeDto
                {
                  
                    Url = newResume.Url,
                   UploadedAt= newResume.UploadedAt
                };
            }
            catch (Exception ex)
            {
                log.LogError("Error During Add New Resume", ex);
                throw;
            }
        }

      

        public async Task<List<ResumesDto>> GetAll()
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    throw new UnauthorizedAccessException("You are not authorized to view resumes");
                }
                var resumes = await work.Resume.GetAllResumesByUserIdAsync(userProfile.Id);
                if(resumes == null || resumes.Count == 0)
                {
                    throw new KeyNotFoundException("No resumes found for the user");
                }
                return resumes.Select(r => new ResumesDto
                {
                    Id = r.Id,
                    Url = r.Url,
                    UploadedAt = r.UploadedAt,
                    userId = r.UserProfileId

                }).ToList()?? new List<ResumesDto>();
            }
            catch (Exception ex)
            {
                log.LogError("Error During Get All Resumes", ex);
                throw;
            }
        }

        public async Task<ResumesDto> GetById(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    throw new UnauthorizedAccessException("You are not authorized to view this resume");
                }
                var resume = await work.Resume.GetResumeByIdByUserIdAsync(userProfile.Id, id);
                if (resume == null)
                {
                    throw new KeyNotFoundException("Resume not found");
                }
                return new ResumesDto
                {
                    Id = resume.Id,
                    Url = resume.Url,
                    UploadedAt = resume.UploadedAt,
                    userId = resume.UserProfileId
                };
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Get Resume By Id");
                throw;
            }
        }

        public async Task<ResumesDto> Update(int id, UpdateResumeDto updateResumeDto)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if(userProfile == null)
                {
                    throw new UnauthorizedAccessException("You are not authorized to update this resume");
                }
                var exisitingResume= await work.Resume.GetResumeByIdByUserIdAsync(userProfile.Id, id);
                if (exisitingResume == null)
                {
                    throw new KeyNotFoundException("Resume not found");
                }
                exisitingResume.Id = updateResumeDto.Id;
                exisitingResume.Url = updateResumeDto.Url;
                exisitingResume.UploadedAt = updateResumeDto.UploadedAt;
                exisitingResume.UserProfileId = userProfile.Id;

                await work.Resume.UpdateAsync(exisitingResume);
                await work.SaveAsync();
                return new ResumesDto
                {
                    Id = exisitingResume.Id,
                    Url = exisitingResume.Url,
                    UploadedAt = exisitingResume.UploadedAt,
                    userId = exisitingResume.UserProfileId
                };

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
