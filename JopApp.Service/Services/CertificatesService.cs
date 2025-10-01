using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.Helper;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.Extensions.Logging;
using JopApp.Domain.Entities;

namespace JopApp.Service.Services
{
    public class CertificatesService : ICertificateService
    {
        private readonly IUnitOfWork work;
        private readonly ILogger<CertificatesService> log;
        private readonly CurrentUser current;

        public CertificatesService(IUnitOfWork work, ILogger<CertificatesService> log, CurrentUser current)
        {
            this.work = work;
            this.log = log;
            this.current = current;
        }

        public async Task<AddCertificatesDto> Add(AddCertificatesDto addCertificatesDto)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    throw new UnauthorizedAccessException("You are not authorized");
                }
                if (!Uri.TryCreate(addCertificatesDto.CredentialUrl, UriKind.Absolute, out var uri))
                    throw new KeyNotFoundException("Invalid Url");

                var newCertificates = new Certificates
                {
                    Title = addCertificatesDto.Title,
                    Description = addCertificatesDto.Description,
                    ExpirationDate = addCertificatesDto.ExpirationDate,
                    IssueDate = addCertificatesDto.IssueDate,
                    Organization = addCertificatesDto.Organization,
                    CredentialUrl = addCertificatesDto.CredentialUrl
                };
                newCertificates.UserProfileId = userProfile.Id;
                await work.Certificates.AddAsync(newCertificates);
                await work.SaveAsync();
                return new AddCertificatesDto
                {
                    Title = newCertificates.Title,
                    Description = newCertificates.Description,
                    ExpirationDate = newCertificates.ExpirationDate,
                    IssueDate = newCertificates.IssueDate,
                    Organization = newCertificates.Organization,
                    CredentialUrl = newCertificates.CredentialUrl
                };
            }
            catch (Exception ex)
            {
                log.LogError("Error During Add", ex);
                throw;
            }
        }

       

        public async Task<List<CertificatesDto>> GetAll()
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    throw new UnauthorizedAccessException("You are not authorized");
                }
                var result = await work.Certificates.GetAllCertificatesByResumeId(userProfile.Id);
                if (result == null)
                {
                    throw new ArgumentException("Not Certificates found");
                }
                return result.Select(c => new CertificatesDto
                {
                    Id= c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ExpirationDate = c.ExpirationDate,
                    IssueDate = c.IssueDate,
                    Organization = c.Organization,
                    CredentialUrl = c.CredentialUrl,
                    userId = userProfile.Id
                    
                }).ToList() ?? new List<CertificatesDto>();
               
            }
            catch (Exception ex)
            {
                log.LogError("Error During Get All",ex.Message);

                throw;
            }
        }

        public async Task<CertificatesDto> GetById(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if(userProfile == null)
                {
                    throw new UnauthorizedAccessException("you are not authorized");
                }
                var result = await work.Certificates.GetCertificateByIdUserId(userProfile.Id, id);
                if (result== null )
                {
                    throw new ArgumentNullException("There is No Certificate0");
                }
                return  new CertificatesDto
                {
                 Id = result.Id,
                 Title = result.Title,
                 Description = result.Description,
                 ExpirationDate = result.ExpirationDate,
                 IssueDate = result.IssueDate,
                 Organization = result.Organization,
                 CredentialUrl = result.CredentialUrl,
                };

            }
            catch (Exception ex)
            {
                log.LogError("Error Duroing Get By ID",ex.Message);
                throw;
            }
        }

        public async Task<CertificatesDto> Update(int id,UpdateCertificateDto updateCertificateDto)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if(userProfile== null)
                {
                    throw new UnauthorizedAccessException("you are not authorized");

                }
                var exisitingCertificate = await work.Certificates.GetCertificateByIdUserId(userProfile.Id, id);
                if (exisitingCertificate == null)
                {
                    throw new ArgumentNullException("There is No Certificate with this id");

                }
                exisitingCertificate.IssueDate = updateCertificateDto.IssueDate;
                exisitingCertificate.Title= updateCertificateDto.Title;
                exisitingCertificate.Description= updateCertificateDto.Description;
                exisitingCertificate.Organization= updateCertificateDto.Organization;
                exisitingCertificate.CredentialUrl= updateCertificateDto.CredentialUrl;
                exisitingCertificate.ExpirationDate= updateCertificateDto.ExpirationDate;
                exisitingCertificate.UserProfileId = userProfile.Id;
                await work.Certificates.UpdateAsync(exisitingCertificate);
                await work.SaveAsync();
                return new CertificatesDto
                {
                    Id = exisitingCertificate.Id,
                    Title = exisitingCertificate.Title,
                    Description= exisitingCertificate.Description,
                    ExpirationDate = exisitingCertificate.ExpirationDate,
                    Organization = exisitingCertificate.Organization,
                    IssueDate= exisitingCertificate.IssueDate,
                    CredentialUrl=exisitingCertificate.CredentialUrl,
                    userId= exisitingCertificate.UserProfileId
                };
            }
            catch (Exception ex)
            {
                log.LogError("Error During Update", ex.Message);
                throw;
            }
        }

        public async Task Delete(int id)
        {
            try
            {
                var userProfile = await current.GetCurrentUser();
                if (userProfile == null)
                {
                    throw new UnauthorizedAccessException("you are not authorized");
                }
                var result = await work.Certificates.GetCertificateByIdUserId(userProfile.Id, id);
                if (result == null)
                {
                    throw new ArgumentNullException("There is No Certificate0");
                }
                await work.Certificates.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError("Error Duroing Delete Certificate", ex.Message);

                throw;
            }
        }
    }
}
