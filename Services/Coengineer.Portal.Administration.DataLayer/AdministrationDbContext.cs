using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class AdministrationDbContext : DbContextBase
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserProject> UserProjects { get; set; }

        public DbSet<Module> Modules { get; set; }
        public DbSet<Approver> Approvers { get; set; }
        public DbSet<ApprovalPath> ApprovalPaths { get; set; }
        public DbSet<ApprovalPathItem> ApprovalPathItems { get; set; }
        public DbSet<UserModuleApprovalPath> UserModuleApprovalPaths { get; set; }

        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportTemplate> ReportTemplates { get; set; }
        public DbSet<Column> Columns { get; set; }
        public DbSet<ReportColumn> ReportColumns { get; set; }
        public DbSet<ReportTemplateColumn> ReportTemplateColumns { get; set; }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<CompanyPosition> CompanyPositions { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<CompanyDepartment> CompanyDepartments { get; set; }

        public DbSet<ProjectManager> ProjectManagers { get; set; }
        public DbSet<UserProjectManager> UserProjectManagers { get; set; }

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
                .HasOne(report => report.User)
                .WithMany()
                .HasForeignKey(report => report.UserId)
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

            modelBuilder.Entity<Column>()
                .HasOne(column => column.Module)
                .WithMany()
                .HasForeignKey(column => column.ModuleId);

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

            // Role <-> Permission Relationship
            modelBuilder.Entity<RolePermission>()
                .HasKey(rolePermission => new { rolePermission.RoleId, rolePermission.PermissionId });

            modelBuilder.Entity<RolePermission>()
                .HasOne(rolePermission => rolePermission.Role)
                .WithMany(role => role.RolePermissions)
                .HasForeignKey(rolePermission => rolePermission.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rolePermission => rolePermission.Permission)
                .WithMany(permission => permission.RolePermissions)
                .HasForeignKey(rolePermission => rolePermission.PermissionId);

            // User <-> Role Relationship
            modelBuilder.Entity<UserRole>()
                .HasKey(userRole => new { userRole.UserId, userRole.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(userRole => userRole.User)
                .WithMany(user => user.UserRoles)
                .HasForeignKey(userRole => userRole.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(userRole => userRole.Role)
                .WithMany(role => role.UserRoles)
                .HasForeignKey(userRole => userRole.RoleId);

            // User <-> Project Relationship
            modelBuilder.Entity<UserProject>()
                .HasKey(userProject => new { userProject.UserId, userProject.ProjectId });

            modelBuilder.Entity<UserProject>()
                .HasOne(userProject => userProject.User)
                .WithMany(user => user.UserProjects)
                .HasForeignKey(userProject => userProject.UserId);

            // Company <-> Department Relationship
            modelBuilder.Entity<CompanyDepartment>()
                .HasKey(companyDepartment => new { companyDepartment.CompanyId, companyDepartment.DepartmentId });

            modelBuilder.Entity<CompanyDepartment>()
                .HasOne(companyDepartment => companyDepartment.Company)
                .WithMany(company => company.CompanyDepartments)
                .HasForeignKey(companyDepartment => companyDepartment.CompanyId);

            modelBuilder.Entity<CompanyDepartment>()
                .HasOne(companyDepartment => companyDepartment.Department)
                .WithMany(department => department.CompanyDepartments)
                .HasForeignKey(companyDepartment => companyDepartment.DepartmentId);

            // Company <-> Position Relationship
            modelBuilder.Entity<CompanyPosition>()
                .HasKey(companyPosition => new { companyPosition.CompanyId, companyPosition.PositionId });

            modelBuilder.Entity<CompanyPosition>()
                .HasOne(companyPosition => companyPosition.Company)
                .WithMany(company => company.CompanyPositions)
                .HasForeignKey(companyPosition => companyPosition.CompanyId);

            modelBuilder.Entity<CompanyPosition>()
                .HasOne(companyPosition => companyPosition.Position)
                .WithMany(position => position.CompanyPositions)
                .HasForeignKey(companyPosition => companyPosition.PositionId);

            // Projet Manager <-> User / User Project Manager
            modelBuilder.Entity<ProjectManager>()
                .HasOne(projectManager => projectManager.User)
                .WithOne()
                .HasForeignKey<ProjectManager>(projectManager => projectManager.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectManager>()
                .HasMany(projectManager => projectManager.UserProjectManagers)
                .WithOne()
                .HasForeignKey(a => a.ProjectManagerId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
