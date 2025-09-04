using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JopApp.Infrastructure.DBContext
{
    public class JobAppContext : IdentityDbContext<ApplicationUser>
    {
        public JobAppContext() : base()
        {

        }

        public JobAppContext(DbContextOptions<JobAppContext> options) : base(options)
        {
        }

        public virtual DbSet<Resume> Resume { get; set; }
        public virtual DbSet<Experience> Experience { get; set; }
        public virtual DbSet<Organizations> Organizations { get; set; }
        public virtual DbSet<UserProfile> UserProfile { get; set; }
        public virtual DbSet<Education> Education { get; set; }
        public virtual DbSet<Certificates> Certificates { get; set; }
        public virtual DbSet<Projects> Projects { get; set; }
        public virtual DbSet<Languages> Languages { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Education>()
                .HasOne(e => e.UserProfile)
                .WithMany(u => u.Educations)
                .HasForeignKey(e => e.UserProfileId)
                .IsRequired();

            modelBuilder.Entity<Experience>()
                .HasOne(e => e.UserProfile)
                .WithMany(u => u.Experiences)
                .HasForeignKey(e => e.UserProfileId)
                .IsRequired(); 

            modelBuilder.Entity<Resume>()
                .HasOne(r=>r.UserProfile)
                .WithMany(u=>u.Resumes)
                .HasForeignKey(r => r.UserProfileId)
                .IsRequired();

            modelBuilder.Entity<Certificates>()
                .HasOne(c => c.UserProfile)
                .WithMany(u => u.Certificates)
                .HasForeignKey(c=>c.UserProfileId)
                .IsRequired();

            modelBuilder.Entity<Projects>()
                .HasOne(p=>p.UserProfile)
                .WithMany(u=>u.Projects)
                .HasForeignKey(p=>p.UserProfileId)
                .IsRequired();

            modelBuilder.Entity<Organizations>()
                .HasOne(o => o.UserProfile)
                .WithMany(u => u.Organizations)
                .HasForeignKey(o => o.UserProfileId)
                .IsRequired();

            modelBuilder.Entity<Languages>()
                .HasOne(l=>l.UserProfile)
                .WithMany(u=>u.Languages)
                .HasForeignKey(l=>l.UserProfileId)
                .IsRequired();

            //base.OnModelCreating(modelBuilder);
        }

    }
}
