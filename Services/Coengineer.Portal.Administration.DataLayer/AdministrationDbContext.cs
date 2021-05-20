using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class AdministrationDbContext : DbContextBase
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserProject> UserProjects { get; set; }

        public DbSet<Job> Jobs { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Approver> Approvers { get; set; }
        public DbSet<ApprovalPath> ApprovalPaths { get; set; }
        public DbSet<ApprovalPathItem> ApprovalPathItems { get; set; }
        public DbSet<UserModuleApprovalPath> UserModuleApprovalPaths { get; set; }

        public DbSet<Report> Reports { get; set; }
        public DbSet<ModuleTemplate> ModuleTemplates { get; set; }
        public DbSet<Column> Columns { get; set; }
        public DbSet<ReportColumn> ReportColumns { get; set; }
        public DbSet<ModuleTemplateColumn> ModuleTemplateColumns { get; set; }
        public DbSet<ModuleTemplateColumnGroup> ModuleTemplateColumnGroups { get; set; }
        public DbSet<ModuleTemplateFilter> ModuleTemplateFilters { get; set; }
        public DbSet<ModuleTemplateFilterGroup> ModuleTemplateFilterGroups { get; set; }

        public DbSet<ReportFilter> ReportFilters { get; set; }
        public DbSet<ReportFilterColumnGroup> ReportFilterColumnGroups { get; set; }
        public DbSet<ReportRowGroup> ReportRowGroups { get; set; }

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

        public DbSet<CompanySettingCategory> CompanySettingCategories { get; set; }
        public DbSet<UserSettingCategory> UserSettingCategories { get; set; }
        public DbSet<SettingCategory> SettingCategories { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<ApprovalHistory> ApprovalHistories { get; set; }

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
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasOne(user => user.Department)
                .WithMany()
                .HasForeignKey(user => user.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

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

           // Report <-> User
            modelBuilder.Entity<Report>()
                .HasOne(report => report.User)
                .WithMany()
                .HasForeignKey(report => report.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report <-> Module
            modelBuilder.Entity<Report>()
                .HasOne(report => report.Module)
                .WithMany()
                .HasForeignKey(report => report.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report <-> Module Template
            modelBuilder.Entity<Report>()
                .HasOne(report => report.ModuleTemplate)
                .WithMany()
                .HasForeignKey(report => report.ModuleTemplateId)
                .OnDelete(DeleteBehavior.NoAction);

            // Report <-> Report Column Groups
            modelBuilder.Entity<Report>()
                .HasMany(report => report.ReportColumns)
                .WithOne()
                .HasForeignKey(reportColumn => reportColumn.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report <-> Report Filter Column Groups
            modelBuilder.Entity<Report>()
                .HasMany(report => report.ReportFilterColumnGroups)
                .WithOne()
                .HasForeignKey(reportFilterColumnGroups => reportFilterColumnGroups.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report <-> Report Row Groups
            modelBuilder.Entity<Report>()
                .HasMany(report => report.ReportRowGroups)
                .WithOne()
                .HasForeignKey(reportRowGroup => reportRowGroup.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report Row Group <-> Report Column
            modelBuilder.Entity<ReportRowGroup>()
                .HasOne(reportRowGroup => reportRowGroup.ReportColumn)
                .WithOne()
                .HasForeignKey<ReportRowGroup>(a => a.ReportColumnId)
                .OnDelete(DeleteBehavior.NoAction);

            // Report Filter Column Group <-> Report Filters
            modelBuilder.Entity<ReportFilterColumnGroup>()
                .HasMany(reportFilterColumnGroup => reportFilterColumnGroup.ReportFilters)
                .WithOne()
                .HasForeignKey(reportFilter => reportFilter.ReportFilterGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report Column <-> Column
            modelBuilder.Entity<ReportColumn>()
                .HasOne(reportColumn => reportColumn.Column)
                .WithMany()
                .HasForeignKey(reportColumn => reportColumn.ColumnId)
                .OnDelete(DeleteBehavior.NoAction);

            // Report Filter <-> Column
            modelBuilder.Entity<ReportFilter>()
                .HasOne(reportFilter => reportFilter.Column)
                .WithMany()
                .HasForeignKey(reportFilter => reportFilter.ColumnId)
                .OnDelete(DeleteBehavior.NoAction);

            // Module Template <-> Module
            modelBuilder.Entity<ModuleTemplate>()
                .HasOne(moduleTemplate => moduleTemplate.Module)
                .WithMany()
                .HasForeignKey(moduleTemplate => moduleTemplate.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Module Template <-> Module Template Column Group
            modelBuilder.Entity<ModuleTemplate>()
                .HasMany(moduleTemplate => moduleTemplate.ModuleTemplateColumnGroups)
                .WithOne()
                .HasForeignKey(ModuleTemplateColumnGroup => ModuleTemplateColumnGroup.ModuleTemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            // Module Template <-> Module Template Filter Group
            modelBuilder.Entity<ModuleTemplate>()
                .HasMany(moduleTemplate => moduleTemplate.ModuleTemplateFilterGroups)
                .WithOne()
                .HasForeignKey(moduleTemplateFilterGroup => moduleTemplateFilterGroup.ModuleTemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            // Module Template Column Group <-> Module Template Column
            modelBuilder.Entity<ModuleTemplateColumnGroup>()
                .HasMany(moduleTemplateColumnGroup => moduleTemplateColumnGroup.ModuleTemplateColumns)
                .WithOne()
                .HasForeignKey(moduleTemplateColumn => moduleTemplateColumn.ModuleTemplateGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            //Module Template Filter Group <-> Module Template Filter
            modelBuilder.Entity<ModuleTemplateFilterGroup>()
                .HasMany(moduleTemplateFilterGroup => moduleTemplateFilterGroup.ModuleTemplateFilters)
                .WithOne()
                .HasForeignKey(moduleTemplateFilter => moduleTemplateFilter.ModuleTemplateFilterGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // Module Template Column <-> Column
            modelBuilder.Entity<ModuleTemplateColumn>()
                .HasOne(moduleTemplateColumn => moduleTemplateColumn.Column)
                .WithMany()
                .HasForeignKey(moduleTemplateColumn => moduleTemplateColumn.ColumnId)
                .OnDelete(DeleteBehavior.NoAction);

            // Module Template Filter <-> Column
            modelBuilder.Entity<ModuleTemplateFilter>()
                .HasOne(moduleTemplateFilter => moduleTemplateFilter.Column)
                .WithMany()
                .HasForeignKey(moduleTemplateFilter => moduleTemplateFilter.ColumnId)
                .OnDelete(DeleteBehavior.NoAction);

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
                .HasForeignKey(rolePermission => rolePermission.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rolePermission => rolePermission.Permission)
                .WithMany(permission => permission.RolePermissions)
                .HasForeignKey(rolePermission => rolePermission.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            // User <-> Role Relationship
            modelBuilder.Entity<UserRole>()
                .HasKey(userRole => new { userRole.UserId, userRole.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(userRole => userRole.User)
                .WithMany(user => user.UserRoles)
                .HasForeignKey(userRole => userRole.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<UserRole>()
                .HasOne(userRole => userRole.Role)
                .WithMany(role => role.UserRoles)
                .HasForeignKey(userRole => userRole.RoleId)
                .OnDelete(DeleteBehavior.NoAction);

            // User <-> Project Relationship
            modelBuilder.Entity<UserProject>()
                .HasKey(userProject => new { userProject.UserId, userProject.ProjectId });

            modelBuilder.Entity<UserProject>()
                .HasOne(userProject => userProject.User)
                .WithMany(user => user.UserProjects)
                .HasForeignKey(userProject => userProject.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasOne(user => user.Position)
                .WithMany()
                .HasForeignKey(user => user.PositionId)
                .OnDelete(DeleteBehavior.NoAction);

            // Company <-> Department Relationship
            modelBuilder.Entity<CompanyDepartment>()
                .HasKey(companyDepartment => new { companyDepartment.CompanyId, companyDepartment.DepartmentId });

            modelBuilder.Entity<CompanyDepartment>()
                .HasOne(companyDepartment => companyDepartment.Company)
                .WithMany(company => company.CompanyDepartments)
                .HasForeignKey(companyDepartment => companyDepartment.CompanyId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CompanyDepartment>()
                .HasOne(companyDepartment => companyDepartment.Department)
                .WithMany(department => department.CompanyDepartments)
                .HasForeignKey(companyDepartment => companyDepartment.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // Company <-> Position Relationship
            modelBuilder.Entity<CompanyPosition>()
                .HasKey(companyPosition => new { companyPosition.CompanyId, companyPosition.PositionId });

            modelBuilder.Entity<CompanyPosition>()
                .HasOne(companyPosition => companyPosition.Company)
                .WithMany(company => company.CompanyPositions)
                .HasForeignKey(companyPosition => companyPosition.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CompanyPosition>()
                .HasOne(companyPosition => companyPosition.Position)
                .WithMany(position => position.CompanyPositions)
                .HasForeignKey(companyPosition => companyPosition.PositionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Projet Manager <-> User / User Project Manager
            modelBuilder.Entity<ProjectManager>()
                .HasOne(projectManager => projectManager.User)
                .WithOne()
                .HasForeignKey<ProjectManager>(projectManager => projectManager.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectManager>()
                .HasMany(projectManager => projectManager.UserProjectManagers)
                .WithOne()
                .HasForeignKey(userProjectManager => userProjectManager.ProjectManagerId)
                .OnDelete(DeleteBehavior.Cascade);

            // User Setting Category
            modelBuilder.Entity<User>()
                .HasMany(user => user.UserSettingCategories)
                .WithOne()
                .HasForeignKey(userSettingCategory => userSettingCategory.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserSettingCategory>()
                .HasOne(userSettingCategory => userSettingCategory.SettingCategory)
                .WithOne()
                .HasForeignKey<UserSettingCategory>(userSettingCategory => userSettingCategory.SettingCategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Company>()
                .HasMany(user => user.CompanySettingCategories)
                .WithOne()
                .HasForeignKey(companySettingCategory => companySettingCategory.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CompanySettingCategory>()
                .HasOne(companySettingCategory => companySettingCategory.SettingCategory)
                .WithOne()
                .HasForeignKey<CompanySettingCategory>(companySettingCategory => companySettingCategory.SettingCategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SettingCategory>()
                .HasMany(settingCategory => settingCategory.Settings)
                .WithOne()
                .HasForeignKey(setting => setting.SettingCategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Jobs
            modelBuilder
                .Entity<Job>()
                .Property(job => job.ReferenceObject)
                .HasConversion(
                    value => value.SerializeEntity(),
                    value => value.DeserializeEntity<object>());

            modelBuilder
                .Entity<Job>()
                .Property(job => job.ResourceObject)
                .HasConversion(
                    value => value.SerializeEntity(),
                    value => value.DeserializeEntity<object>());

            base.OnModelCreating(modelBuilder);
        }
    }
}
