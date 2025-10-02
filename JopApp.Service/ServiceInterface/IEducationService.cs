using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceResponse;
using Microsoft.AspNetCore.Mvc;

namespace JopApp.Service.ServiceInterface
{
    public interface IEducationService
    {
      Task<ResponseWrapper<List<EducationDto>>> GetAllEducationsAsync();
        Task<ResponseWrapper<EducationDto>> AddEducationAsync(AddEductionDto edto);
        Task<ResponseWrapper<EducationDto>> GetById(int id);
        Task<ResponseWrapper<EducationDto>> UpdateEducationAsync(int id,UpdateEductionDto edto);
        Task DeleteEducationAsync(int id);
    }
}
