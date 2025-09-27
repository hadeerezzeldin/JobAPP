using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;

namespace JopApp.Service.ServiceInterface
{
    public interface ILanguageService
    {
        Task<List<LanguageDto>> GetAll();
        Task<Languages> AddLanguage(AddLanguageDto ldto);

        Task<LanguageDto> GetLanguageById(int id);
        Task Delete(int id);
        Task<Languages> Update(int id,UpdateLanguageDto lang);
    }
}
