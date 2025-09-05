
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;
using JopApp.Service.Services;
using JopApp.Service.ServiceInterface;
using JopApp.Infrastructure.Repositories;
using JopApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace JobAPP.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //register dbcontext
            builder.Services.AddDbContext<JobAppContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("cs")));

            //register auth service
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<JobAppContext>();


            //register unitofwork
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            //register services
            builder.Services.AddScoped<IUserProfileService, UserProfileService>();
            builder.Services.AddScoped<IResumeService, ResumeService>();
            builder.Services.AddScoped<IEducationService, EducationService>();
            builder.Services.AddScoped<IExperienceService, ExperienceService>();
            builder.Services.AddScoped<ICertificateService, CertificatesService>();
            builder.Services.AddScoped<IProjectService, ProjectsService>();
            builder.Services.AddScoped<ILanguageService, LanguagesService>();
            builder.Services.AddScoped<IOrganizationService, OrganizationService>();

            builder.Services.AddControllers();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(op => op.SwaggerEndpoint("/openapi/v1.json", "v1"));
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
