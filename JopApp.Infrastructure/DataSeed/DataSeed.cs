using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace JopApp.Infrastructure.DataSeed
{
   public static class DataSeed
    {
     

        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            //Seed Roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }


            var AdminEmail = "admin@gmail.com";
            var password = "Admin@123";

            var admin = await  userManager.FindByEmailAsync(AdminEmail);
            if (admin == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = AdminEmail,
                    EmailConfirmed = true
                };
                var createAdmin = await userManager.CreateAsync(newAdmin, password);
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }

    }
}
