using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Service.DTOs;

namespace JopApp.Service.ServiceInterface
{
    public interface ICertificateService
    {
        Task<AddCertificatesDto> Add(AddCertificatesDto addCertificatesDto);
        Task<List<CertificatesDto>> GetAll();
        Task<CertificatesDto> GetById(int id);
        Task<CertificatesDto> Update(int id,UpdateCertificateDto updateCertificateDto);

        Task Delete(int id);

    }
}
