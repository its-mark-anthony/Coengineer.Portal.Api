using Coengineer.Portal.Core;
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
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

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
                .HasForeignKey(user => user.CompanyId);

            modelBuilder.Entity<User>()
                .HasOne(user => user.Department)
                .WithMany()
                .HasForeignKey(user => user.DepartmentId);

            modelBuilder.Entity<User>()
                .HasMany(user => user.UserRoles)
                .WithOne()
                .HasForeignKey(user => user.UserId);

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

            modelBuilder.Entity<Role>()
                .HasMany(role => role.RolePermissions)
                .WithOne()
                .HasForeignKey(role => role.RoleId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
