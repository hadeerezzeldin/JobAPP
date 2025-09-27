using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace JopApp.Service.ServiceInterface
{
    public interface IEducationService
    {
      Task<List<EducationDto>> GetAllEducationsAsync();
        Task<Education> AddEducationAsync(AddEductionDto edto);
        Task<EducationDto> GetById(int id);
        Task<Education> UpdateEducationAsync(int id,UpdateEductionDto edto);
        Task DeleteEducationAsync(int id);
    }
}
