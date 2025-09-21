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

      

        public async Task<List<UserProfileDto>> GetAllUsers()
        {
            var users = await work.UserProfile.GetAllUsersWithDetailsAsync();
            if(users == null )
                return null;
            return users.Select(u => new UserProfileDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Title = u.Title,
                Email = u.Email,

                Address = u.Address,
                Phone = u.Phone,
                Bio = u.Bio,
                DateOfBirth = u.DateOfBirth ?? DateTime.MinValue,
                ProfilePic = u?.ProfilePic,
                CoverPhoto = u?.CoverPhoto,
                Education = u.Educations.Select(u => new EducationDto
                {
                    Id = u.Id,
                    SchoolName = u.SchoolName,
                    FieldOfStudy = u.FieldOfStudy,
                    Description = u.Description,
                    Degree = u.Degree,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Experience = u.Experiences.Select(u => new ExperienceDto
                {
                    Id = u.Id,
                    CompanyName = u.CompanyName,
                    Title = u.Title,
                    Description = u.Description,
                    Position = u.Position,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Languages = u.Languages.Select(u => new LanguageDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    ProficiencyLevel = u.ProficiencyLevel,
                }).ToList(),
                Organizations = u.Organizations.Select(u => new OrganizationDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Description = u.Description,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Certificates = u.Certificates.Select(u => new CertificatesDto
                {
                    Id = u.Id,
                    Title = u.Title,
                    Description = u.Description,
                    IssueDate = u.IssueDate,
                    ExpirationDate = u.ExpirationDate,
                    CredentialUrl = u.CredentialUrl
                }).ToList(),
                Projects = u.Projects.Select(u => new ProjectDto
                {
                    Id = u.Id,
                    ProjectURL = u.ProjectURL,
                    Description = u.Description,
                    Title = u.Title,
                    Technologies = u.Technologies,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Resume = u.Resumes.Select(u => new ResumesDto
                {
                    Id = u.Id,
                    Url = u.Url,
                    UploadedAt = u.UploadedAt
                }).ToList(),
        }).ToList();

        }

        public async Task<UserProfileDto> GetUSerById(int id)
        {
            var user = await work.UserProfile.GetUserProfileByIdAsync(id);
            if (user == null)
                return null;
            return new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Title = user.Title,
                Email = user.Email,
                
                Address = user.Address,
                Phone = user.Phone,
                Bio = user.Bio,
                DateOfBirth = user.DateOfBirth?? DateTime.MinValue,
                ProfilePic = user?.ProfilePic,
                CoverPhoto = user?.CoverPhoto,
                Education = user.Educations.Select(u=> new EducationDto
                {
                    Id = u.Id,
                    SchoolName = u.SchoolName,
                    FieldOfStudy = u.FieldOfStudy,
                    Description = u.Description,
                    Degree = u.Degree,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Experience= user.Experiences.Select(u=> new ExperienceDto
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
                 Resume = user.Resumes.Select(u=> new ResumesDto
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
            
                Address = addUserProfileDto.Address,
                Phone = addUserProfileDto.Phone,
                Bio = addUserProfileDto.Bio,
                DateOfBirth = addUserProfileDto.DateOfBirth,
                ProfilePic = ProfilePic,
                CoverPhoto = CoverPhoto ,
                Educations = addUserProfileDto.Education.Select(e => new Education
                {
                    SchoolName = e.SchoolName,
                    FieldOfStudy = e.FieldOfStudy,
                    Description = e.Description,
                    Degree = e.Degree,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate
                }).ToList(),
                Experiences = addUserProfileDto?.Experience?.Select(ex => new Experience
                {
                    CompanyName = ex.CompanyName,
                    Title = ex.Title,
                    Description = ex.Description,
                    Position = ex.Position,
                    StartDate = ex.StartDate,
                    EndDate = ex.EndDate
                }).ToList(),
                Languages = addUserProfileDto?.Languages?.Select(l => new Languages
                {
                    Name = l.Name,
                    ProficiencyLevel = l.ProficiencyLevel,
                }).ToList(),
                Organizations = addUserProfileDto?.Organizations?.Select(o=>new Organizations
                {
                    Name = o.Name,
                    Description = o.Description,
                    StartDate = o.StartDate,
                    EndDate = o.EndDate,
                }).ToList(),
                Certificates = addUserProfileDto?.Certificates?.Select(c => new Certificates
                {
                    Title = c.Title,
                    Description = c.Description,
                    IssueDate = c.IssueDate,
                    ExpirationDate = c.ExpirationDate,
                    CredentialUrl = c.CredentialUrl
                }).ToList(),
                Projects = addUserProfileDto?.Projects?.Select(p => new Projects
                {
                    ProjectURL = p.ProjectURL,
                    Description = p.Description,
                    Title = p.Title,
                    Technologies = p.Technologies,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                }).ToList(),
                Resumes = addUserProfileDto?.Resumes?.Select(r => new Resume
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
                
                Address = newUser.Address,
                Phone = newUser.Phone,
                Bio = newUser.Bio,
                DateOfBirth = newUser.DateOfBirth ?? DateTime.MinValue,
                ProfilePic = newUser?.ProfilePic,
                CoverPhoto = newUser?.CoverPhoto,
              Education = newUser.Educations.Select(u => new EducationDto
                {
                    Id = u.Id,
                    SchoolName = u.SchoolName,
                    FieldOfStudy = u.FieldOfStudy,
                    Description = u.Description,
                    Degree = u.Degree,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),

                Experience = newUser?.Experiences?.Select(u => new ExperienceDto
                {
                    Id = u.Id,
                    CompanyName = u.CompanyName,
                    Title = u.Title,
                    Description = u.Description,
                    Position = u.Position,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Languages = newUser?.Languages?.Select(u => new LanguageDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    ProficiencyLevel = u.ProficiencyLevel,
                }).ToList(),
                Organizations = newUser?.Organizations?.Select(u => new OrganizationDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Description = u.Description,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Certificates = newUser?.Certificates?.Select(u => new CertificatesDto
                {
                    Id = u.Id,
                    Title = u.Title,
                    Description = u.Description,
                    IssueDate = u.IssueDate,
                    ExpirationDate = u.ExpirationDate,
                    CredentialUrl = u.CredentialUrl
                }).ToList(),
                Projects = newUser?.Projects?.Select(u => new ProjectDto
                {
                    Id = u.Id,
                    ProjectURL = u.ProjectURL,
                    Description = u.Description,
                    Title = u.Title,
                    Technologies = u.Technologies,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Resume = newUser?.Resumes?.Select(u => new ResumesDto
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

        //public async Task<UserProfileDto> UpdateUser(int id, UserProfileDto updateUserProfileDto, IFormFile? profilePhoto, IFormFile? coverPhoto)
        //{
        //    var user = await GetUSerById(id);
        //    if (user == null) return null;
        //    user.Id = updateUserProfileDto.Id;
        //    user.FirstName = updateUserProfileDto.FirstName;
        //    user.LastName = updateUserProfileDto.LastName;
        //    user.Title = updateUserProfileDto.Title;
        //    user.Email = updateUserProfileDto.Email;
        //    user.Phone = updateUserProfileDto.Phone;
        //    user.Address = updateUserProfileDto.Address;
        //    user.Bio = updateUserProfileDto.Bio;
        //    user.DateOfBirth = updateUserProfileDto.DateOfBirth;
        //    if (profilePhoto != null)
        //    {
        //         await formFile.SaveFilesAsync(profilePhoto);
        //        user.ProfilePic = profilePhoto.FileName;
        //    }
        //    if (coverPhoto != null) { 
        //        await formFile.SaveFilesAsync(coverPhoto);
        //        user.CoverPhoto = coverPhoto.FileName;
        //    }
        //    user.Education = updateUserProfileDto.Education.Select(e => new EducationDto    
        //    {
        //        SchoolName = e.SchoolName,
        //        FieldOfStudy = e.FieldOfStudy,
        //        Description = e.Description,
        //        Degree = e.Degree,
        //        StartDate = e.StartDate,
        //        EndDate = e.EndDate
        //    }).ToList();

        //    user.Experience = updateUserProfileDto.Experience.Select(ex => new ExperienceDto
        //    {
        //        CompanyName = ex.CompanyName,
        //        Title = ex.Title,
        //        Position = ex.Position,
        //        Description = ex.Description,
        //        StartDate = ex.StartDate,
        //        EndDate = ex.EndDate
        //    }).ToList();
        //    user.Certificates = updateUserProfileDto.Certificates.Select(c => new CertificatesDto
        //    {
        //        Title = c.Title,
        //        Description= c.Description,
        //        CredentialUrl = c.CredentialUrl,
        //        ExpirationDate =    c.ExpirationDate,
        //        IssueDate = c.IssueDate
        //    }).ToList();
        //    user.Projects = updateUserProfileDto.Projects.Select(p => new ProjectDto
        //    {
        //        ProjectURL = p.ProjectURL,
        //        Description = p.Description,
        //        Title = p.Title,
        //        Technologies = p.Technologies,
        //        StartDate = p.StartDate,
        //        EndDate = p.EndDate,
        //    }).ToList();
        //    user.Organizations = updateUserProfileDto.Organizations.Select(o => new OrganizationDto
        //    {
        //        Name = o.Name,
        //        Description = o.Description,
        //        StartDate = o.StartDate,
        //        EndDate = o.EndDate,
        //    }).ToList();
        //    user.Languages = updateUserProfileDto.Languages.Select(l => new LanguageDto
        //    {
        //        Name = l.Name,
        //        ProficiencyLevel = l.ProficiencyLevel,
        //    }).ToList();
        //    user.Resume = updateUserProfileDto.Resume.Select(r => new ResumesDto
        //    {
        //        Url = r.Url,
        //        UploadedAt = r.UploadedAt
        //    }).ToList();


        //    await work.UserProfile.UpdateAsync(updateUserProfileDto.Id, user);
        //    await work.SaveAsync();

        //}
    }
}
