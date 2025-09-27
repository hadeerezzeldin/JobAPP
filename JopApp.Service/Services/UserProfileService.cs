using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;
using JopApp.Infrastructure.Helper;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceInterface;
using JopApp.Service.ServiceResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JopApp.Service.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUnitOfWork work;
        private readonly IFileSystem formFile;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly ILogger log;
        private readonly JobAppContext context;
        private readonly CurrentUser current;

        public UserProfileService(IUnitOfWork work , IFileSystem formFile , IHttpContextAccessor httpContextAccessor, ILogger<UserProfileService> log , JobAppContext context , CurrentUser current)
        {
            this.work = work;
            this.formFile = formFile;
            this.httpContextAccessor = httpContextAccessor;
            this.log = log;
            this.context = context;
            this.current = current;
        }


        //public async Task<UserProfile> GetCurrentUser()
        //{
        //    var userId = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (String.IsNullOrEmpty(userId))
        //        throw new UnauthorizedAccessException("User is Not Authenticated");
        //    var userProfile = await context.UserProfile.FirstOrDefaultAsync(u => u.userId == userId);
        //    if (userProfile == null)
        //        throw new UnauthorizedAccessException("User Profile Not Found");

        //    return userProfile;
        //}
        public async Task<ResponseWrapper<List<UserProfileDto>>> GetAllUsers()
        {

            var response = new ResponseWrapper<List<UserProfileDto>>();
            var users = await work.UserProfile.GetAllUsersWithDetailsAsync();
            if(users == null )
            {
                response.Errors.Add(ErrorTypes.NotFound);
                return new ResponseWrapper<List<UserProfileDto>>()
                {
                    Errors = response.Errors
                };
            }
           response.Data= users.Select(u => new UserProfileDto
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
                Experience = u?.Experiences?.Select(u => new ExperienceDto
                {
                    Id = u.Id,
                    CompanyName = u.CompanyName,
                    Title = u.Title,
                    Description = u.Description,
                    Position = u.Position,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Languages = u?.Languages?.Select(u => new LanguageDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    ProficiencyLevel = u.ProficiencyLevel,
                }).ToList(),
                Organizations = u?.Organizations?.Select(u => new OrganizationDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Description = u.Description,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Certificates = u?.Certificates?.Select(u => new CertificatesDto
                {
                    Id = u.Id,
                    Title = u.Title,
                    Description = u.Description,
                    IssueDate = u.IssueDate,
                    ExpirationDate = u.ExpirationDate,
                    CredentialUrl = u.CredentialUrl
                }).ToList(),
                Projects = u?.Projects?.Select(u => new ProjectDto
                {
                    Id = u.Id,
                    ProjectURL = u.ProjectURL,
                    Description = u.Description,
                    Title = u.Title,
                    Technologies = u.Technologies,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Resume = u?.Resumes?.Select(u => new ResumesDto
                {
                    Id = u.Id,
                    Url = u.Url,
                    UploadedAt = u.UploadedAt
                }).ToList(),
        }).ToList();
            return response;

        }

        public async Task<ResponseWrapper<UserProfileDto>> GetUSerById(int id)
        {
            var response = new ResponseWrapper<UserProfileDto>();
            var user = await work.UserProfile.GetUserProfileByIdAsync(id);
            if (user == null)
            {
                response.Errors.Add(ErrorTypes.NotFound);
            }
           response.Data =new UserProfileDto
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
                Experience= user?.Experiences?.Select(u=> new ExperienceDto
                {
                    Id  = u.Id,
                    CompanyName = u.CompanyName,
                    Title = u.Title,
                    Description = u.Description,
                    Position = u.Position,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate
                }).ToList(),
                Languages = user?.Languages?.Select(u => new LanguageDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    ProficiencyLevel = u.ProficiencyLevel,
                }).ToList(),
                Organizations = user?.Organizations?.Select(u=> new OrganizationDto
                {
                    Id= u.Id,
                    Name = u.Name,
                   Description = u.Description,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                Certificates = user?.Certificates?.Select(u => new CertificatesDto
                {
                    Id = u.Id,
                   Title = u.Title,
                    Description = u.Description,
                    IssueDate = u.IssueDate,
                    ExpirationDate = u.ExpirationDate,
                    CredentialUrl = u.CredentialUrl
                }).ToList(),
                Projects = user?.Projects?.Select(u => new ProjectDto
                {
                    Id = u.Id,
                    ProjectURL = u.ProjectURL,
                    Description = u.Description,
                    Title = u.Title,
                    Technologies = u.Technologies,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),
                 Resume = user?.Resumes?.Select(u=> new ResumesDto
                {
                    Id = u.Id,
                    Url = u.Url,
                    UploadedAt = u.UploadedAt
                }).ToList(),

            };
            return response;
        }


        public async Task<ResponseWrapper<UserProfileDto>> AddUser(AddUserProfileDto addUserProfileDto, IFormFile profilePhoto, IFormFile coverPhoto)
        {
            try
            {
                var response = new ResponseWrapper<UserProfileDto>();
                string? ProfilePic = null;
                string? CoverPhoto = null;

                if (profilePhoto != null)
                {
                    ProfilePic = await formFile.SaveFilesAsync(profilePhoto);
                }
                if (coverPhoto != null)
                {
                    CoverPhoto = await formFile.SaveFilesAsync(coverPhoto);
                }

                var userId = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if(userId== null)
                {
                    response.Errors.Add(ErrorTypes.Unauthorized);
                    return response;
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
                    CoverPhoto = CoverPhoto,
                    userId = userId,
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
                    Organizations = addUserProfileDto?.Organizations?.Select(o => new Organizations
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
                response.Data= new UserProfileDto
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
                return response;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Add User");
                throw;
            }


        }

        public async Task DeleteUser(int id)
        {
            try
            {
                var entity = await GetUSerById(id);
                if (entity == null)
                    return;
                var cuurentUser = await current.GetCurrentUser();
                if(cuurentUser.Id != id)
                    throw new UnauthorizedAccessException("You are not authorized to delete this profile.");

                await work.UserProfile.DeleteAsync(id);
                await work.SaveAsync();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error During Delete User");
                throw;
            }
        }


        public async Task<ResponseWrapper<UserProfileDto>> UpdateUser(int id, UserProfileDto updateUserProfileDto)
        {
            var response = new ResponseWrapper<UserProfileDto>();

            var user = await work.UserProfile.GetUserProfileByIdAsync(id);
            if (user == null) 
            {
                response.Errors.Add(ErrorTypes.ValidationError);
                return response;
            }

            var userProfile = await current.GetCurrentUser();
            if (userProfile.Id != id )
            {
                response.Errors.Add(ErrorTypes.Unauthorized);
                return response;
            }

            user.FirstName = updateUserProfileDto.FirstName;
            user.LastName = updateUserProfileDto.LastName;
            user.Title = updateUserProfileDto.Title;
            user.Email = updateUserProfileDto.Email;
            user.Phone = updateUserProfileDto.Phone;
            user.Address = updateUserProfileDto.Address;
            user.Bio = updateUserProfileDto.Bio;
            user.DateOfBirth = updateUserProfileDto.DateOfBirth;
            if (updateUserProfileDto.ProfilePicFile!= null)
            {
               var updatedPath=  await formFile.SaveFilesAsync(updateUserProfileDto.ProfilePicFile);
                user.ProfilePic = updatedPath;
            }
            if (updateUserProfileDto.CoverPhotoFile != null)
            {
               var updatedCoverPath = await formFile.SaveFilesAsync(updateUserProfileDto.CoverPhotoFile);
                user.CoverPhoto = updatedCoverPath;
            }


            var exisitingExperiences = user?.Experiences?.ToList();
            foreach(var dtoExp in updateUserProfileDto.Experience)
            {
                var exisitingExp = exisitingExperiences?.FirstOrDefault(e => e.Id == dtoExp.Id);
                if(exisitingExp != null)
                {
                    exisitingExp.CompanyName = dtoExp.CompanyName;
                    exisitingExp.Title = dtoExp.Title;
                    exisitingExp.Position = dtoExp.Position;
                    exisitingExp.Description = dtoExp.Description;
                    exisitingExp.StartDate = dtoExp.StartDate;
                    exisitingExp.EndDate = dtoExp.EndDate;
                } else
                {
                    user?.Experiences?.Add(new Experience
                    {
                       CompanyName = dtoExp.CompanyName,
                       Title = dtoExp.Title,
                        Position = dtoExp.Position,
                        Description = dtoExp.Description,
                        StartDate = dtoExp.StartDate,
                        EndDate = dtoExp.EndDate,

                    });
                }
            }

            foreach (var oldDto in exisitingExperiences)
            {
                if(!updateUserProfileDto.Experience.Any(e=>e.Id == oldDto.Id))
                {
                    user?.Experiences?.Remove(oldDto);
                }
            }



            var exisitingEducations = user.Educations.ToList();

            foreach (var dtoEdu in updateUserProfileDto.Education)
            {
                var exisiting = exisitingEducations.FirstOrDefault(e => e.Id == dtoEdu.Id);
                if (exisiting != null)
                {
                    exisiting.SchoolName = dtoEdu.SchoolName;
                    exisiting.Degree = dtoEdu.Degree;
                    exisiting.Description = dtoEdu.Description;
                    exisiting.StartDate = dtoEdu.StartDate;
                    exisiting.EndDate = dtoEdu.EndDate;
                }
                else
                {
                    user.Educations.Add(new Education
                    {
                        SchoolName = dtoEdu.SchoolName,
                        FieldOfStudy = dtoEdu.FieldOfStudy,
                        Degree = dtoEdu.Degree,
                        Description = dtoEdu.Description,
                        StartDate = dtoEdu.StartDate,
                        EndDate = dtoEdu.EndDate,
                    });
                }
            }

            foreach (var oldDto in exisitingEducations)
            {
                if (!updateUserProfileDto.Education.Any(e => e.Id == oldDto.Id))
                {
                    user.Educations.Remove(oldDto);
                }
            }


            var exisitingCertificates = user?.Certificates?.ToList();

            foreach (var dtoCer in updateUserProfileDto.Certificates)
            {
                var exisiting = exisitingCertificates?.FirstOrDefault(e => e.Id == dtoCer.Id);
                if (exisiting != null)
                {
                    exisiting.CredentialUrl = dtoCer.CredentialUrl;
                    exisiting.Organization = dtoCer.Organization;
                    exisiting.Title = dtoCer.Title;
                    exisiting.Description = dtoCer.Description;
                    exisiting.IssueDate = dtoCer.IssueDate;
                    exisiting.ExpirationDate = dtoCer.ExpirationDate;
                }
                else
                {
                    user.Certificates?.Add(new Certificates
                    {
                       CredentialUrl = dtoCer.CredentialUrl,
                       Description = dtoCer.Description,
                       Organization = dtoCer.Organization,
                        Title = dtoCer.Title,
                        IssueDate = dtoCer.IssueDate,
                        ExpirationDate = dtoCer.ExpirationDate,


                    });
                }
            }

            foreach (var oldDto in exisitingCertificates)
            {
                if (!updateUserProfileDto.Certificates.Any(e => e.Id == oldDto.Id))
                {
                    user?.Certificates?.Remove(oldDto);
                }
            }


            var exisitingLanguages = user?.Languages?.ToList();

            foreach (var dtoLan in updateUserProfileDto.Languages)
            {
                var exisiting = exisitingLanguages?.FirstOrDefault(e => e.Id == dtoLan.Id);
                if (exisiting != null)
                {
                  exisiting.Name = dtoLan.Name;
                    exisiting.ProficiencyLevel = dtoLan.ProficiencyLevel;
                }
                else
                {
                    user?.Languages?.Add(new Languages
                    {
                        Name = dtoLan.Name,
                        ProficiencyLevel = dtoLan.ProficiencyLevel,
                    });
                }
            }

            foreach (var oldDto in exisitingLanguages)
            {
                if (!updateUserProfileDto.Languages.Any(e => e.Id == oldDto.Id))
                {
                    user?.Languages?.Remove(oldDto);
                }
            }


            var exisitingProjects = user?.Projects?.ToList();

            foreach (var dtoProj in updateUserProfileDto.Projects)
            {
                var exisiting = exisitingProjects?.FirstOrDefault(e => e.Id == dtoProj.Id);
                if (exisiting != null)
                {
                 exisiting.ProjectURL = dtoProj.ProjectURL;
                    exisiting.Technologies= dtoProj.Technologies;
                    exisiting.Title = dtoProj.Title;
                    exisiting.Description = dtoProj.Description;
                    exisiting.StartDate = dtoProj.StartDate;
                    exisiting.EndDate = dtoProj.EndDate;
                }
                else
                {
                    user.Projects?.Add(new Projects
                    {
                       ProjectURL = dtoProj.ProjectURL,
                        Technologies = dtoProj.Technologies,
                        Title = dtoProj.Title,
                        Description = dtoProj.Description,
                        StartDate = dtoProj.StartDate,
                        EndDate = dtoProj.EndDate,


                    });
                }
            }

            foreach (var oldDto in exisitingProjects)
            {
                if (!updateUserProfileDto.Projects.Any(e => e.Id == oldDto.Id))
                {
                    user?.Projects?.Remove(oldDto);
                }
            }


            var exisitingResumes = user?.Resumes?.ToList();

            foreach (var dtoProj in updateUserProfileDto.Resume)
            {
                var exisiting = exisitingResumes?.FirstOrDefault(e => e.Id == dtoProj.Id);
                if (exisiting != null)
                {
                    exisiting.Url = dtoProj.Url;
                    exisiting.UploadedAt = dtoProj.UploadedAt;
                }
                else
                {
                    user?.Resumes?.Add(new Resume
                    {
                        Url = dtoProj.Url,
                        UploadedAt = dtoProj.UploadedAt,

                    });
                }
            }

            foreach (var oldDto in exisitingResumes)
            {
                if (!updateUserProfileDto.Resume.Any(e => e.Id == oldDto.Id))
                {
                    user?.Resumes?.Remove(oldDto);
                }
            }


            var exisitingOrganization = user?.Organizations?.ToList();

            foreach (var dtoOrg in updateUserProfileDto.Organizations)
            {
                var exisiting = exisitingOrganization?.FirstOrDefault(e => e.Id == dtoOrg.Id);
                if (exisiting != null)
                {
                  exisiting.StartDate = dtoOrg.StartDate;
                    exisiting.EndDate = dtoOrg.EndDate;
                    exisiting.Name = dtoOrg.Name;
                    exisiting.Description = dtoOrg.Description;
                }
                else
                {
                    user.Organizations?.Add(new Organizations
                    {
                       StartDate = dtoOrg.StartDate,
                       EndDate = dtoOrg.EndDate,
                        Name = dtoOrg.Name,
                        Description = dtoOrg.Description,


                    });
                }
            }

            foreach (var oldDto in exisitingOrganization)
            {
                if (!updateUserProfileDto.Organizations.Any(e => e.Id == oldDto.Id))
                {
                    user?.Organizations?.Remove(oldDto);
                }
            }


            await work.SaveAsync();
           response.Data= new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Title = user.Title,
                Bio = user.Bio,
                Phone = user.Phone,
                Address = user.Address,
                ProfilePic = user.ProfilePic,
                CoverPhoto = user.CoverPhoto,
                Education = user.Educations.Select(e => new EducationDto
                {
                    Id = e.Id,
                    SchoolName=e.SchoolName,
                    Degree = e.Degree,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,

                }).ToList(),
                Experience = user?.Experiences?.Select(ex =>  new ExperienceDto
                {
                    Id = ex.Id,
                    CompanyName = ex.CompanyName,
                    Title = ex.Title,   
                    Position = ex.Position,
                    Description = ex.Description,
                    StartDate = ex.StartDate,
                    EndDate = ex.EndDate,
                }).ToList(),
                Certificates = user?.Certificates?.Select(c=> new CertificatesDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CredentialUrl=c.CredentialUrl,
                    Organization= c.Organization,
                    IssueDate= c.IssueDate,
                    ExpirationDate= c.ExpirationDate,

                }).ToList(),
                Projects = user?.Projects?.Select(p=> new ProjectDto
                {
                    Id = p.Id,
                    Technologies= p.Technologies    ,
                    ProjectURL= p.ProjectURL,
                    Title= p.Title,
                    Description = p.Description,
                    StartDate= p.StartDate,
                    EndDate= p.EndDate,

                }).ToList(),
                Organizations = user?.Organizations?.Select(o=> new OrganizationDto
                {
                    Id = o.Id,
                    Name    = o.Name,
                    Description = o.Description,
                    EndDate = o.EndDate,
                    StartDate = o.StartDate,
                }).ToList(),
                Languages = user?.Languages?.Select(l=> new LanguageDto
                {
                    Id = l.Id,
                    Name= l.Name,
                    ProficiencyLevel= l.ProficiencyLevel,

                }).ToList(),
                Resume = user?.Resumes?.Select(r=> new ResumesDto
                {
                    Id = r.Id,
                    Url= r.Url,
                    UploadedAt  = r.UploadedAt,
                }).ToList(),


            };
            return response;

        }

      
    }
}
