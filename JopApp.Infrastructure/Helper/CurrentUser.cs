using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using JopApp.Infrastructure.DBContext;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace JopApp.Infrastructure.Helper
{
    public class CurrentUser
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly JobAppContext context;

        public CurrentUser(IHttpContextAccessor httpContextAccessor , JobAppContext context)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.context = context;
        }

        public async Task<UserProfile> GetCurrentUser()
        {
            var userId = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (String.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("User is Not Authenticated");
            var userProfile = await context.UserProfile.FirstOrDefaultAsync(u => u.userId == userId);
            if (userProfile == null)
                throw new UnauthorizedAccessException("User Profile Not Found");

            return userProfile;
        }
    }
}
