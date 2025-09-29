using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceResponse;

namespace JopApp.Service.ServiceInterface
{
    public  interface IProjectService
    {
        Task <ResponseWrapper<AddProjectsDto>> AddAsync(AddProjectsDto addProjectsDto);
        Task<ResponseWrapper<List<ProjectsDto>>> GetAllProjects();
    }
}
