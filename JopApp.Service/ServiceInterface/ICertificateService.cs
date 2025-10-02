using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceResponse;

namespace JopApp.Service.ServiceInterface
{
    public interface ICertificateService
    {
        Task<ResponseWrapper<CertificatesDto>>Add(AddCertificatesDto addCertificatesDto);
        Task<ResponseWrapper<List<CertificatesDto>>> GetAll();
        Task<ResponseWrapper<CertificatesDto>> GetById(int id);
        Task<ResponseWrapper<CertificatesDto>> Update(int id,UpdateCertificateDto updateCertificateDto);

        Task Delete(int id);

    }
}
