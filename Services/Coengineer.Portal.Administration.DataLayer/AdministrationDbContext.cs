using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class AdministrationDbContext : DbContextBase
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Approver> Approvers { get; set; }
        public DbSet<ApprovalPath> ApprovalPaths { get; set; }
        public DbSet<ApprovalPathItem> ApprovalPathItems { get; set; }
        public DbSet<UserModuleApprovalPath> UserModuleApprovalPaths { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Department> Departments { get; set; }

        public AdministrationDbContext(DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public AdministrationDbContext(IDbConfig dbConfig)
            : base(dbConfig)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(user => user.Company)
                .WithMany()
                .HasForeignKey(user => user.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasOne(user => user.Department)
                .WithMany()
                .HasForeignKey(user => user.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApprovalPath>()
                .HasMany(approvalPath => approvalPath.ApprovalPathItems)
                .WithOne()
                .HasForeignKey(path => path.ApprovalPathId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Approver>()
                .HasOne(approver => approver.User)
                .WithOne()
                .HasForeignKey<Approver>(approver => approver.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApprovalPathItem>()
                .HasOne(approver => approver.Approver)
                .WithMany()
                .HasForeignKey(approvalPathItem => approvalPathItem.ApproverId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserModuleApprovalPath>()
                .HasOne(userModuleApprovalPath => userModuleApprovalPath.ApprovalPath)
                .WithMany()
                .HasForeignKey(userModuleApprovalPath => userModuleApprovalPath.ApprovalPathId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserModuleApprovalPath>()
                .HasOne(userModuleApprovalPath => userModuleApprovalPath.Module)
                .WithMany()
                .HasForeignKey(userModuleApprovalPath => userModuleApprovalPath.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserModuleApprovalPath>()
                .HasOne(userModuleApprovalPath => userModuleApprovalPath.User)
                .WithMany()
                .HasForeignKey(userModuleApprovalPath => userModuleApprovalPath.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Data
            modelBuilder.Entity<Module>()
                .HasData(new[]
                { 
                    new Module()
                    {
                        Id = new Guid("e2218e7d-230b-43b6-b742-55c271c7b493"),
                        Code = (int)ModuleCode.Administration,
                        Description = "Administration"
                    },
                    new Module()
                    {
                        Id = new Guid("635fccb7-ceaa-4073-be44-fabf4f34be4b"),
                        Code = (int)ModuleCode.Project,
                        Description = "Project"
                    },
                    new Module()
                    {
                        Id = new Guid("13bab239-8de0-4485-80ae-81b1c3e14eb0"),
                        Code = (int)ModuleCode.Timesheet,
                        Description = "Timesheet"
                    },
                    new Module()
                    {
                        Id = new Guid("e126df6f-ff3c-4487-bd75-84b9112a9cf3"),
                        Code = (int)ModuleCode.Timeoff,
                        Description = "Timeoff"
                    }
                });

            base.OnModelCreating(modelBuilder);
        }
    }
}
