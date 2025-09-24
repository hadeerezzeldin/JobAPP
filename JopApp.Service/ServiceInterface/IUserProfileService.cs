using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using Microsoft.AspNetCore.Http;

namespace JopApp.Service.ServiceInterface
{
    public interface IUserProfileService
    {
        Task<List<UserProfileDto>> GetAllUsers();
        Task<UserProfileDto> GetUSerById(int id);
        Task<UserProfileDto> AddUser(AddUserProfileDto addUserProfileDto, IFormFile profilePhoto, IFormFile coverPhoto);
        Task<UserProfileDto> UpdateUser(int id, UserProfileDto updateUserProfileDto);
        Task DeleteUser(int id);
        //Task<UserProfile> GetCurrentUser();

    }
}
