using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Service.DTOs;

namespace JopApp.Service.ServiceInterface
{
    public interface IResumeService
    {
        Task<AddResumeDto> AddResume(AddResumeDto addResumeDto);
        Task<List<ResumesDto>> GetAll();
        Task<ResumesDto> GetById(int id);
        Task<ResumesDto> Update(int id, UpdateResumeDto updateResumeDto);
        Task Delete(int id);
    }
}
