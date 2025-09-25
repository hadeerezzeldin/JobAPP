
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;
using JopApp.Service.Services;
using JopApp.Service.ServiceInterface;
using JopApp.Infrastructure.Repositories;
using JopApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.Tasks;
using JopApp.Infrastructure.DataSeed;
using JopApp.Infrastructure.Helper;


namespace JobAPP.API
{
    public class Program
    {
        public static async Task Main(string[] args)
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
                .AddEntityFrameworkStores<JobAppContext>().AddDefaultTokenProviders();


            //verify auth
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JWT:Issure"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:Audience"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"]))
                };
            });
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
           builder.Services.AddScoped<IFileSystem,FileSystemStorage>();
            builder.Services.AddScoped<CurrentUser>();

            //add httpcontextaccessor to get userid
            builder.Services.AddHttpContextAccessor();
            //allow cors
            builder.Services.AddCors(op =>
            {
                op.AddPolicy("corspolicy", builder =>
                {
                    builder.AllowAnyHeader()
                    .AllowAnyMethod().
                    AllowAnyOrigin();
                });
            });
            builder.Services.AddControllers();
            var app = builder.Build();

            using(var scope = app.Services.CreateScope())
            {
             var sp = scope.ServiceProvider;
                var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
                await  DataSeed.SeedAsync(userManager,roleManager);
            }   
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(op => op.SwaggerEndpoint("/openapi/v1.json", "v1"));
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles();
            app.UseCors("corspolicy");

            app.MapControllers();

            app.Run();
        }
    }
}
