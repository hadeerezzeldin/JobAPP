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
    public interface ILanguageService
    {
        Task<ResponseWrapper<List<LanguageDto>>> GetAll();
        Task<ResponseWrapper<LanguageDto>> AddLanguage(AddLanguageDto ldto);

        Task<ResponseWrapper<LanguageDto>> GetLanguageById(int id);
        Task Delete(int id);
        Task<ResponseWrapper<LanguageDto>> Update(int id,UpdateLanguageDto lang);
    }
}
