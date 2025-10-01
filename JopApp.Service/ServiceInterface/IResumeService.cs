using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceResponse;

namespace JopApp.Service.ServiceInterface
{
    public interface IResumeService
    {
        Task<ResponseWrapper<ResumesDto>> AddResume(AddResumeDto addResumeDto);
        Task<ResponseWrapper<List<ResumesDto>>> GetAll();
        Task<ResponseWrapper<ResumesDto>> GetById(int id);
        Task<ResponseWrapper<ResumesDto>> Update(int id, UpdateResumeDto updateResumeDto);
        Task Delete(int id);
    }
}
