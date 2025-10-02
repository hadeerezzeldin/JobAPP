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

        public async Task<ResponseWrapper<ProjectsDto>> AddAsync(AddProjectsDto addProjectsDto)
        {
            try
            {
                var response = new ResponseWrapper<ProjectsDto>();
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
                if (!Uri.TryCreate(addProjectsDto.ProjectURL, UriKind.Absolute, out var uri))
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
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
                //response.Data = new AddProjectsDto()
                //{
                //    Title = newProject.Title,
                //    ProjectURL = newProject.ProjectURL,
                //    Description = newProject.Description,
                //    StartDate = newProject.StartDate,
                //    EndDate = newProject.EndDate?.Date ?? DateTime.MinValue,
                //    Technologies = newProject.Technologies
                //};
                response.Data = newProject.ToGetDto();
                return response;
            
            }
            catch (Exception ex)
            {
                log.LogError(ex.Message, "Error During Add Projects");
                throw;
            }
           
        }

        public async Task<ResponseWrapper<ProjectsDto>> GetProjectById(int id)
        {
            try
            {
                var response = new ResponseWrapper<ProjectsDto>();
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
                }
                var result = await work.Projects.GetProjectByIdByUSerIdAsync(userProfile.Id, id);
                if (result == null)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                //response.Data = new ProjectsDto
                //{
                //    Id = result.Id,
                //    Title = result.Title,
                //    Description = result.Description,
                //    ProjectURL = result.ProjectURL,
                //    StartDate = result.StartDate,
                //    EndDate = result.EndDate,
                //    Technologies = result.Technologies,
                //    userId = result.UserProfileId
                //};
                    response.Data=  result.ToGetDto();
                return response;
            }
            catch (Exception ex)
            {
                log.LogError("Error During Get By ID", ex.Message);
                throw;
            }


        }

        public async Task DeleteProject(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    throw new ArgumentNullException("UserProfile should not be null");
                }
                var project = await work.Projects.GetProjectByIdByUSerIdAsync(userProfile.Id, id);
                if (project == null)
                {
                    throw new ArgumentNullException("There is No Project with this Id");
                }
                await work.Projects.DeleteAsync(id);
                await work.SaveAsync();


            }
            catch (Exception ex)
            {
                log.LogError("Error During Delete Project", ex.Message);
                throw;
            }
        }

        public async Task<ResponseWrapper<ProjectsDto>> UpdateProject(int id, UpdateProjectDto updateProjectDto)
        {
            try
            {
                var response = new ResponseWrapper<ProjectsDto>();
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;

                }
                var existingProject = await work.Projects.GetProjectByIdByUSerIdAsync(userProfile.Id, id);
                if (existingProject == null)
                {
                    response.Errors.Add(ErrorTypes.NotFound);
                    return response;
                }
                if(updateProjectDto.Id != id)
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                if(!Uri.TryCreate(updateProjectDto.ProjectURL, UriKind.Absolute, out var uri))
                {
                    response.Errors.Add(ErrorTypes.ValidationError);
                    return response;
                }
                //existingProject.Id = updateProjectDto.Id;
                //existingProject.Title = updateProjectDto.Title;
                //existingProject.Description = updateProjectDto.Description;
                //existingProject.ProjectURL = updateProjectDto.ProjectURL;
                //existingProject.StartDate = updateProjectDto.StartDate;
                //existingProject.EndDate = updateProjectDto.EndDate;
                //existingProject.Technologies = updateProjectDto.Technologies;
                //existingProject.UserProfileId = userProfile.Id;

                existingProject.ToUpdateDto(updateProjectDto);
                existingProject.UserProfileId = userProfile.Id;
                await work.Projects.UpdateAsync(existingProject);
                await work.SaveAsync();
                //return existingProject.ToGetDto();
                response.Data= existingProject.ToGetDto();
                return response;

            }
            catch (Exception ex)
            {
                log.LogError("Error During Update", ex.Message);
                throw;
            }
        }
    }
}
