using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using Microsoft.AspNetCore.Http;

namespace JopApp.Service.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUnitOfWork work;
        private readonly IFileSystem formFile;

        public UserProfileService(IUnitOfWork work , IFileSystem formFile)
        {
            this.work = work;
            this.formFile = formFile;
        }

      

        public Task<List<UserProfileDto>> GetAllUsers()
        {
            throw new NotImplementedException();
        }

        public async Task<UserProfileDto> GetUSerById(int id)
        {
            var user = await work.UserProfile.GetUserProfileByIdAsync(id);
            if (user == null)
                return null;
            return new UserProfileDto()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Title = user.Title,
                Email = user.Email,
                Password = user.Password,
                Address = user.Address,
                Phone = user.Phone,
                Bio = user.Bio,
                DateOfBirth = user.DateOfBirth ?? DateTime.MinValue,
                ProfilePic = user?.ProfilePic,
                CoverPhoto = user?.CoverPhoto,
                Educations = user.Educations.Select(u=> new EducationDto
                {
                    Id = u.Id,
                    SchoolName = u.SchoolName,
                    FieldOfStudy = u.FieldOfStudy,
                    Description = u.Description,
                    Degree = u.Degree,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Experiences = user.Experiences.Select(u=> new ExperienceDto
                {
                    Id  = u.Id,
                    CompanyName = u.CompanyName,
                    Title = u.Title,
                    Description = u.Description,
                    Position = u.Position,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Languages = user.Languages.Select(u => new LanguageDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    ProficiencyLevel = u.ProficiencyLevel,
                }).ToList(),
                Organizations = user.Organizations.Select(u=> new OrganizationDto
                {
                    Id= u.Id,
                    Name = u.Name,
                   Description = u.Description,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Certificates = user.Certificates.Select(u => new CertificatesDto
                {
                    Id = u.Id,
                   Title = u.Title,
                    Description = u.Description,
                    IssueDate = u.IssueDate,
                    ExpirationDate = u.ExpirationDate,
                    CredentialUrl = u.CredentialUrl
                }).ToList(),
                Projects = user.Projects.Select(u => new ProjectDto
                {
                    Id = u.Id,
                    ProjectURL = u.ProjectURL,
                    Description = u.Description,
                    Title = u.Title,
                    Technologies = u.Technologies,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Resumes = user.Resumes.Select(u=> new ResumesDto
                {
                    Id = u.Id,
                    Url = u.Url,
                    UploadedAt = u.UploadedAt
                }).ToList(),

            };
        }


        public async Task<UserProfileDto> AddUser(AddUserProfileDto addUserProfileDto, IFormFile profilePhoto, IFormFile coverPhoto)
        {
            string? ProfilePic = null;
            string? CoverPhoto = null;

            if (profilePhoto != null)
            {
                ProfilePic =await formFile.SaveFilesAsync(profilePhoto);
            }
            if (coverPhoto != null)
            {
                CoverPhoto = await formFile.SaveFilesAsync(coverPhoto);
            }
            var newUser = new UserProfile()
            {
                FirstName = addUserProfileDto.FirstName,
                LastName = addUserProfileDto.LastName,
                Title = addUserProfileDto.Title,
                Email = addUserProfileDto.Email,
                Password = addUserProfileDto.Password,
                Address = addUserProfileDto.Address,
                Phone = addUserProfileDto.Phone,
                Bio = addUserProfileDto.Bio,
                DateOfBirth = addUserProfileDto.DateOfBirth,
                ProfilePic = ProfilePic,
                CoverPhoto = CoverPhoto ,
                Educations = addUserProfileDto.Educations.Select(e => new Education
                {
                    SchoolName = e.SchoolName,
                    FieldOfStudy = e.FieldOfStudy,
                    Description = e.Description,
                    Degree = e.Degree,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate
                }).ToList(),
                Experiences = addUserProfileDto.Experiences.Select(ex => new Experience
                {
                    CompanyName = ex.CompanyName,
                    Title = ex.Title,
                    Description = ex.Description,
                    Position = ex.Position,
                    StartDate = ex.StartDate,
                    EndDate = ex.EndDate
                }).ToList(),
                Languages = addUserProfileDto.Languages.Select(l => new Languages
                {
                    Name = l.Name,
                    ProficiencyLevel = l.ProficiencyLevel,
                }).ToList(),
                Organizations = addUserProfileDto.Organizations.Select(o=>new Organizations
                {
                    Name = o.Name,
                    Description = o.Description,
                    StartDate = o.StartDate,
                    EndDate = o.EndDate,
                }).ToList(),
                Certificates = addUserProfileDto.Certificates.Select(c => new Certificates
                {
                    Title = c.Title,
                    Description = c.Description,
                    IssueDate = c.IssueDate,
                    ExpirationDate = c.ExpirationDate,
                    CredentialUrl = c.CredentialUrl
                }).ToList(),
                Projects = addUserProfileDto.Projects.Select(p => new Projects
                {
                    ProjectURL = p.ProjectURL,
                    Description = p.Description,
                    Title = p.Title,
                    Technologies = p.Technologies,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                }).ToList(),
                Resumes = addUserProfileDto.Resumes.Select(r => new Resume
                {
                    Url = r.Url,
                    UploadedAt = r.UploadedAt
                }).ToList()
            };
            await work.UserProfile.AddAsync(newUser);
            await work.SaveAsync();
            return new UserProfileDto
            {
                Id = newUser.Id,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Title = newUser.Title,
                Email = newUser.Email,
                Password = newUser.Password,
                Address = newUser.Address,
                Phone = newUser.Phone,
                Bio = newUser.Bio,
                DateOfBirth = newUser.DateOfBirth ?? DateTime.MinValue,
                ProfilePic = newUser?.ProfilePic,
                CoverPhoto = newUser?.CoverPhoto,
                Educations = newUser.Educations.Select(u => new EducationDto
                {
                    Id = u.Id,
                    SchoolName = u.SchoolName,
                    FieldOfStudy = u.FieldOfStudy,
                    Description = u.Description,
                    Degree = u.Degree,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),

                Experiences = newUser.Experiences.Select(u => new ExperienceDto
                {
                    Id = u.Id,
                    CompanyName = u.CompanyName,
                    Title = u.Title,
                    Description = u.Description,
                    Position = u.Position,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Languages = newUser.Languages.Select(u => new LanguageDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    ProficiencyLevel = u.ProficiencyLevel,
                }).ToList(),
                Organizations = newUser.Organizations.Select(u => new OrganizationDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Description = u.Description,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Certificates = newUser.Certificates.Select(u => new CertificatesDto
                {
                    Id = u.Id,
                    Title = u.Title,
                    Description = u.Description,
                    IssueDate = u.IssueDate,
                    ExpirationDate = u.ExpirationDate,
                    CredentialUrl = u.CredentialUrl
                }).ToList(),
                Projects = newUser.Projects.Select(u => new ProjectDto
                {
                    Id = u.Id,
                    ProjectURL = u.ProjectURL,
                    Description = u.Description,
                    Title = u.Title,
                    Technologies = u.Technologies,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Resumes = newUser.Resumes.Select(u => new ResumesDto
                {
                    Id = u.Id,
                    Url = u.Url,
                    UploadedAt = u.UploadedAt
                }).ToList(),
            };


        }

        public async Task DeleteUser(int id)
        {
            var entity = await GetUSerById(id);
            if (entity == null)
                return;
            await work.UserProfile.DeleteAsync(id);
            await work.SaveAsync();
        }

       
    }
}
