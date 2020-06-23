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
        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportTemplate> ReportTemplates { get; set; }
        public DbSet<Column> Columns { get; set; }
        public DbSet<ReportColumn> ReportColumns { get; set; }
        public DbSet<ReportTemplateColumn> ReportTemplateColumns { get; set; }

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

            modelBuilder.Entity<Report>()
                .HasOne(report => report.OwnerUser)
                .WithMany()
                .HasForeignKey(report => report.OwnerUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Report>()
                .HasOne(report => report.Module)
                .WithMany()
                .HasForeignKey(report => report.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Report>()
                .HasMany(report => report.ReportColumns)
                .WithOne()
                .HasForeignKey(report => report.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Report>()
                .HasOne(report => report.ReportTemplate)
                .WithMany()
                .HasForeignKey(report => report.ReportTemplateId);

            modelBuilder.Entity<ReportColumn>()
                .HasOne(reportColumn => reportColumn.Column)
                .WithMany()
                .HasForeignKey(reportColumn => reportColumn.ColumnId);

            modelBuilder.Entity<ReportTemplate>()
                .HasOne(reportTemplate => reportTemplate.Module)
                .WithMany()
                .HasForeignKey(reportTemplate => reportTemplate.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReportTemplate>()
                .HasMany(reportTemplate => reportTemplate.ReportTemplateColumns)
                .WithOne()
                .HasForeignKey(reportTemplate => reportTemplate.ReportTemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReportTemplateColumn>()
                .HasOne(reportTemplateColumn => reportTemplateColumn.Column)
                .WithMany()
                .HasForeignKey(reportTemplateColumn => reportTemplateColumn.ColumnId);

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
                    },
                    new Module()
                    {
                        Id = new Guid("bdbfa1b0-8df7-41b4-803b-980f854bad71"),
                        Code = (int)ModuleCode.User,
                        Description = "User"
                    },
                    new Module()
                    {
                        Id = new Guid("191ff355-66b4-452c-9c7e-75e4960e7b9e"),
                        Code = (int)ModuleCode.Company,
                        Description = "Company"
                    },
                    new Module()
                    {
                        Id = new Guid("2b1218b0-a24d-4fc4-b8d8-79d79fcdac1b"),
                        Code = (int)ModuleCode.Department,
                        Description = "Department"
                    },
                    new Module()
                    {
                        Id = new Guid("30ce7479-5d6f-42e9-a25b-e62d1c140a0d"),
                        Code = (int)ModuleCode.Task,
                        Description = "Task"
                    }
                });

            base.OnModelCreating(modelBuilder);
        }
    }
}
