using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Service.DTOs;
using JopApp.Service.ServiceResponse;
using Microsoft.AspNetCore.Http;

namespace JopApp.Service.ServiceInterface
{
    public interface IUserProfileService
    {
        Task<ResponseWrapper<List<UserProfileDto>>> GetAllUsers();
        Task<ResponseWrapper<UserProfileDto>> GetUSerById(int id);
        Task<ResponseWrapper<UserProfileDto>> AddUser(AddUserProfileDto addUserProfileDto, IFormFile profilePhoto, IFormFile coverPhoto);
        Task<ResponseWrapper<UserProfileDto>> UpdateUser(int id, UserProfileDto updateUserProfileDto);
        Task DeleteUser(int id);
        //Task<UserProfile> GetCurrentUser();

    }
}
