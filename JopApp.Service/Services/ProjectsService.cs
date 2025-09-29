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
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class ProjectsService :IProjectService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<ProjectsService> log;
        private readonly CurrentUser current;

        public ProjectsService(IUnitOfWork work, ILogger<ProjectsService> log, CurrentUser current)
        {
            this.work = work;
            this.log = log;
            this.current = current;
        }


      public async  Task<ResponseWrapper<List<ProjectsDto>>> GetAllProjects()
        {
            try
            {
                var response = new ResponseWrapper<List<ProjectsDto>>();
                var userProfile = await current.GetCurrentUser();
                if(userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                var result = await work.Projects.GetAllProjectsByUserIdAsync(userProfile.Id);
                if(result == null || result.Count == 0)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }

                //Manual Mapping
                //response.Data = result.Select(p => new ProjectsDto
                // {
                //     Id = p.Id,
                //     Title= p.Title,
                //     Description= p.Description,
                //     ProjectURL= p.ProjectURL,
                //     StartDate= p.StartDate,
                //     EndDate= p.EndDate,
                //     Technologies= p.Technologies,

                // }).ToList()?? new List<ProjectsDto>();

                // Mapping With Extension Methods
                response.Data = result.Select(p => p.ToGetDto()).ToList() ?? new List<ProjectsDto>();
                return response;
                
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Get All Projects");
                throw;
            }
        }

        public async Task<ResponseWrapper<AddProjectsDto>> AddAsync(AddProjectsDto addProjectsDto)
        {
            try
            {
                var response = new ResponseWrapper<AddProjectsDto>();
                var userProfile = await current.GetCurrentUser();
                if(userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                if (addProjectsDto == null)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                if (Uri.TryCreate(addProjectsDto.ProjectURL, UriKind.Absolute, out var uri)) ;
                else
                {
                    throw new ArgumentException("Invalid URL format", nameof(addProjectsDto.ProjectURL));
                }
                //Manual Mapping
                //Projects newProject = new Projects()
                //{
                //   Title = addProjectsDto.Title,
                //    ProjectURL = addProjectsDto.ProjectURL,
                //    Description = addProjectsDto.Description,
                //    StartDate = addProjectsDto.StartDate,
                //    EndDate = addProjectsDto.EndDate,
                //    Technologies = addProjectsDto.Technologies,
                //    UserProfileId = userProfile.Id
                //};
                Projects newProject = addProjectsDto.ToEntity();
                newProject.UserProfileId = userProfile.Id;

                await work.Projects.AddAsync(newProject);
                await work.SaveAsync();
                response.Data= new AddProjectsDto()
                {
                   Title = newProject.Title,
                    ProjectURL = newProject.ProjectURL,
                    Description = newProject.Description,
                    StartDate = newProject.StartDate,
                    EndDate = newProject.EndDate?.Date ?? DateTime.MinValue,
                    Technologies = newProject.Technologies
                };
                return response;
            
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Add Projects");
                throw;
            }
           
        }
    }
}
