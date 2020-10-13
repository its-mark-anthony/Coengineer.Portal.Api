using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Administration.DataLayer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApprovalPaths",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalPaths", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Columns",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Field = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false),
                    EntityType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Columns", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    IsSystemAdmin = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CompanyDepartments",
                columns: table => new
                {
                    CompanyId = table.Column<Guid>(nullable: false),
                    DepartmentId = table.Column<Guid>(nullable: false),
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyDepartments", x => new { x.CompanyId, x.DepartmentId });
                    table.ForeignKey(
                        name: "FK_CompanyDepartments_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CompanyDepartments_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ModuleTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    ModuleId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleTemplates_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyPositions",
                columns: table => new
                {
                    CompanyId = table.Column<Guid>(nullable: false),
                    PositionId = table.Column<Guid>(nullable: false),
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyPositions", x => new { x.CompanyId, x.PositionId });
                    table.ForeignKey(
                        name: "FK_CompanyPositions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CompanyPositions_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<string>(nullable: true),
                    FirstName = table.Column<string>(nullable: true),
                    MiddleName = table.Column<string>(nullable: true),
                    LastName = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    MobilePhone = table.Column<string>(nullable: true),
                    TimeZone = table.Column<string>(nullable: true),
                    Status = table.Column<int>(nullable: false),
                    LastLoginOn = table.Column<DateTimeOffset>(nullable: true),
                    CompanyId = table.Column<Guid>(nullable: true),
                    DepartmentId = table.Column<Guid>(nullable: true),
                    PositionId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Users_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Users_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<Guid>(nullable: false),
                    PermissionId = table.Column<Guid>(nullable: false),
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ModuleTemplateColumnGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ModuleTemplateId = table.Column<Guid>(nullable: false),
                    DisplayOrder = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleTemplateColumnGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleTemplateColumnGroups_ModuleTemplates_ModuleTemplateId",
                        column: x => x.ModuleTemplateId,
                        principalTable: "ModuleTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Approvers",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approvers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Approvers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectManagers",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectManagers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectManagers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    UserId = table.Column<Guid>(nullable: false),
                    ModuleId = table.Column<Guid>(nullable: false),
                    ModuleTemplateId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reports_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reports_ModuleTemplates_ModuleTemplateId",
                        column: x => x.ModuleTemplateId,
                        principalTable: "ModuleTemplates",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reports_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserModuleApprovalPaths",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ApprovalPathId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    ModuleId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserModuleApprovalPaths", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserModuleApprovalPaths_ApprovalPaths_ApprovalPathId",
                        column: x => x.ApprovalPathId,
                        principalTable: "ApprovalPaths",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserModuleApprovalPaths_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserModuleApprovalPaths_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserProjects",
                columns: table => new
                {
                    UserId = table.Column<Guid>(nullable: false),
                    ProjectId = table.Column<Guid>(nullable: false),
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProjects", x => new { x.UserId, x.ProjectId });
                    table.ForeignKey(
                        name: "FK_UserProjects_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(nullable: false),
                    RoleId = table.Column<Guid>(nullable: false),
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ModuleTemplateColumns",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    DisplayOrder = table.Column<int>(nullable: false),
                    ModuleTemplateGroupId = table.Column<Guid>(nullable: false),
                    ColumnId = table.Column<Guid>(nullable: false),
                    Operator = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleTemplateColumns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModuleTemplateColumns_Columns_ColumnId",
                        column: x => x.ColumnId,
                        principalTable: "Columns",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ModuleTemplateColumns_ModuleTemplateColumnGroups_ModuleTemplateGroupId",
                        column: x => x.ModuleTemplateGroupId,
                        principalTable: "ModuleTemplateColumnGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApprovalPathItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ApprovalPathId = table.Column<Guid>(nullable: false),
                    ApproverId = table.Column<Guid>(nullable: false),
                    ApprovalOrderNumber = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalPathItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovalPathItems_ApprovalPaths_ApprovalPathId",
                        column: x => x.ApprovalPathId,
                        principalTable: "ApprovalPaths",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApprovalPathItems_Approvers_ApproverId",
                        column: x => x.ApproverId,
                        principalTable: "Approvers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserProjectManagers",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ProjectManagerId = table.Column<Guid>(nullable: false),
                    ProjectId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProjectManagers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProjectManagers_ProjectManagers_ProjectManagerId",
                        column: x => x.ProjectManagerId,
                        principalTable: "ProjectManagers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportColumnGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ReportId = table.Column<Guid>(nullable: false),
                    DisplayOrder = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportColumnGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportColumnGroups_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportFilterColumnGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ReportId = table.Column<Guid>(nullable: false),
                    DisplayOrder = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportFilterColumnGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportFilterColumnGroups_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportColumns",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    DisplayOrder = table.Column<int>(nullable: false),
                    ReportColumnGroupId = table.Column<Guid>(nullable: false),
                    ColumnId = table.Column<Guid>(nullable: false),
                    Operator = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportColumns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportColumns_Columns_ColumnId",
                        column: x => x.ColumnId,
                        principalTable: "Columns",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportColumns_ReportColumnGroups_ReportColumnGroupId",
                        column: x => x.ReportColumnGroupId,
                        principalTable: "ReportColumnGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportFilters",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    DisplayOrder = table.Column<int>(nullable: false),
                    ReportFilterGroupId = table.Column<Guid>(nullable: false),
                    ColumnId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportFilters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportFilters_Columns_ColumnId",
                        column: x => x.ColumnId,
                        principalTable: "Columns",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportFilters_ReportFilterColumnGroups_ReportFilterGroupId",
                        column: x => x.ReportFilterGroupId,
                        principalTable: "ReportFilterColumnGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Description", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 254, DateTimeKind.Unspecified).AddTicks(1705), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 254, DateTimeKind.Unspecified).AddTicks(1759), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "CreatorId", "Description", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("f6126586-c089-4299-a1a9-a52bdf34f5e2"), 26, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2117), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Positions", "PositionManage", null, null, null },
                    { new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), 24, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2113), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Positions", "PositionView", null, null, null },
                    { new Guid("6877345f-79e9-4b2f-ba9f-5607c38d96f9"), 25, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2108), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Positions", "PositionEdit", null, null, null },
                    { new Guid("0ec5fb7a-8d94-4127-b583-8c8d155aa395"), 23, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2104), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Departments", "DepartmentManage", null, null, null },
                    { new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), 21, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2093), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Departments", "DepartmentView", null, null, null },
                    { new Guid("63cc7c42-e5f4-4f23-9421-2d01296d7cb6"), 22, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2090), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Departments", "DepartmentEdit", null, null, null },
                    { new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), 18, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2083), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("db450937-a76e-413d-a1ef-08cf0b4df951"), 19, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2080), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("0fd1cf6b-1cec-4299-a4cb-0da75c47c62d"), 14, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2076), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), 12, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2070), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), 13, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2066), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("bcb994d0-81ed-49be-a6f1-c6917cfc96e1"), 11, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2063), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("b64110fb-cb9d-477f-b6df-8704caedf340"), 20, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2086), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("c46d0214-9e00-428d-9681-c41a620a2bef"), 10, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2056), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("99bbce70-6777-4a9f-bf0b-fddb30afa69e"), 8, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2052), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("0a9f02f3-cbf0-42c1-9d62-32d6fb2debcd"), 6, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2049), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("7118e86f-2701-4269-8f5b-ee30e838ace6"), 7, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2045), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("a96d7a71-4ed9-4b73-a444-6a0a58ebab2b"), 17, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2036), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("6dccda04-a57a-40db-b3d6-6629468b9e1b"), 15, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2032), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("c26b2a61-91ec-42ae-9ea9-f7229aeb22df"), 16, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2029), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("759ff1f5-7476-4810-8f46-23b53d5f4c43"), 3, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2025), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("604addbe-59fa-471d-a28b-6e0543bc48b8"), 2, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2021), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("50bc3f50-a2a7-4018-919f-3c3f8a05ec72"), 1, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2017), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("b3871f9b-8700-48b6-b7f1-96a77a9ecb5d"), 5, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2011), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), 4, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(1934), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("a77c2ef9-4b89-40d2-958c-82de2be718f4"), 9, null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 257, DateTimeKind.Unspecified).AddTicks(2059), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Name", "Type", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("4c7ef233-4f49-49df-950d-4f26a70d5575"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 253, DateTimeKind.Unspecified).AddTicks(5720), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("71efb1e6-2952-4789-998a-f642aaef692b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 253, DateTimeKind.Unspecified).AddTicks(5717), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("c23ad557-618f-44ab-877b-00eaab5fa00e"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 249, DateTimeKind.Unspecified).AddTicks(8588), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("e5cab8b9-5639-4d01-af07-36b8a5ae3d57"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 253, DateTimeKind.Unspecified).AddTicks(5681), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Description", "IsSystemAdmin", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3957), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3797), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3894), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("efbce604-1480-485d-8661-054acf107b55"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3902), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3906), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3909), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3913), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3916), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("cea015a4-1942-430b-b50c-586035b8abc4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3920), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3930), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("07d761fd-818a-48ec-814c-a6f189b2c819"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 260, DateTimeKind.Unspecified).AddTicks(3961), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "CompanyPositions",
                columns: new[] { "CompanyId", "PositionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("c23ad557-618f-44ab-877b-00eaab5fa00e"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 254, DateTimeKind.Unspecified).AddTicks(3165), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e8b23a6c-d7ad-4b73-b789-7c3fb54a04b4"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("e5cab8b9-5639-4d01-af07-36b8a5ae3d57"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 254, DateTimeKind.Unspecified).AddTicks(3232), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1a426e17-3f3a-4c16-8dac-b725ec371e4a"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("71efb1e6-2952-4789-998a-f642aaef692b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 254, DateTimeKind.Unspecified).AddTicks(3238), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e63a59fb-74c8-42d6-9db1-4275e47ff1a6"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("4c7ef233-4f49-49df-950d-4f26a70d5575"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 254, DateTimeKind.Unspecified).AddTicks(3242), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b4b4eb9f-379d-47b1-b445-1ead70478915"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3496), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("14d44520-8b9d-49c8-9324-3476e444d2d7"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("0a9f02f3-cbf0-42c1-9d62-32d6fb2debcd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3500), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bc400fd7-da07-4c01-a131-4abd88dae249"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("7118e86f-2701-4269-8f5b-ee30e838ace6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3508), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cca4835b-1c5d-4bb3-a754-2d8468da21fd"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("99bbce70-6777-4a9f-bf0b-fddb30afa69e"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3511), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("82c5e1d5-18f6-441e-8276-efe7369ad2b7"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3517), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("29621cd7-a835-4b52-98bd-2c97a4d8b8c6"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3523), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0af2423a-301b-462c-81ba-9165088ddcdc"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("0fd1cf6b-1cec-4299-a4cb-0da75c47c62d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3527), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("06d940aa-d6f7-447b-8843-f13a64ceb390"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3534), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fb73b22a-d32c-4492-afa9-9a371bea36a0"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3486), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8304e797-1280-4860-8337-aefaee7afc02"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3539), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("da9c27d6-ded2-4a41-9732-6d4d8bee5333"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3617), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6ec035ab-b910-40bf-ae57-25a01f568d27"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("0a9f02f3-cbf0-42c1-9d62-32d6fb2debcd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3624), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("deb44565-62c3-46f7-9d0c-221f28d6185b"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("7118e86f-2701-4269-8f5b-ee30e838ace6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3628), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("34a498db-c1d5-4c83-9864-f10454b4d8a2"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("99bbce70-6777-4a9f-bf0b-fddb30afa69e"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3633), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9d16c2e9-34eb-4ea1-9e82-2c7376de80a6"), null, null, null },
                    { new Guid("b8da92c5-19f9-4b96-af66-cf0deff48da8"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3530), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6730677c-de4d-49eb-9c9c-1938b655afac"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3483), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d1752cdb-6260-41f8-80f0-192fb596fb8e"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("c26b2a61-91ec-42ae-9ea9-f7229aeb22df"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3458), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4d5c0602-453b-41a1-b58e-db10d839cf29"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3641), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ce041ce-dac8-4cd8-a719-cf1f02c17bd2"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3322), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d514d2ff-fadf-4e25-b7cc-a234861fed66"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("63cc7c42-e5f4-4f23-9421-2d01296d7cb6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3327), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("daf673ef-adf1-4796-a5ab-80667fe171c3"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("0ec5fb7a-8d94-4127-b583-8c8d155aa395"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3331), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c87b3ea3-f6c3-4318-9460-8092763886da"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3335), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("542eed19-e56f-44ea-97ba-d62a29583964"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("6877345f-79e9-4b2f-ba9f-5607c38d96f9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3340), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d96ae602-6fca-4c6a-b9a9-0bcb0a644613"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("f6126586-c089-4299-a1a9-a52bdf34f5e2"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3344), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f2cd8d0c-2fa1-469e-8c49-6db668ddb9d6"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3474), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ab4e203-b2ab-4348-b012-61008b5ab3a4"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3366), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("73d921b0-88c3-422b-abf9-2392ddb76222"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("7118e86f-2701-4269-8f5b-ee30e838ace6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3384), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ce783f76-282d-411d-8240-2f87972bde61"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("a77c2ef9-4b89-40d2-958c-82de2be718f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3393), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4828b0db-d46c-421c-8cd8-20d781dbcaa6"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("c46d0214-9e00-428d-9681-c41a620a2bef"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3401), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c656bec1-af83-4581-b336-f9a024d2c9f2"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3413), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9351a280-7568-400d-b4d9-181d403e5d4b"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3423), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b2f14c28-09be-4148-9538-5144e04ac72d"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("6dccda04-a57a-40db-b3d6-6629468b9e1b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3430), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("76040bcf-89d1-45da-a967-8d8defc339aa"), null, null, null },
                    { new Guid("8f71c728-9313-47b3-8714-1d9d054b7386"), new Guid("0a9f02f3-cbf0-42c1-9d62-32d6fb2debcd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3376), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b26ea49c-94ec-49d6-bc96-a33a41a750b7"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3647), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fa5c2054-70f4-42ea-85d6-3f3f03f92643"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3656), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e2db7c3a-7d9d-425f-a23d-49aebd046a25"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("b64110fb-cb9d-477f-b6df-8704caedf340"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3318), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("14681e9b-aaf5-40d7-b6b3-6b4f6308cef1"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3674), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f0575cc0-88f8-4079-8544-4fb262a6ba4f"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3680), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9e7eb8cd-9ab9-463e-b5db-5e2f5c8a6bd2"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3688), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7302654b-0079-434b-a3c3-2b5ca3262984"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("0fd1cf6b-1cec-4299-a4cb-0da75c47c62d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3693), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2198c310-e53d-428c-82f0-ebe4d5fb79e1"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("6dccda04-a57a-40db-b3d6-6629468b9e1b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3703), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("32f107d2-fc4d-4a45-810a-234830072954"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("c26b2a61-91ec-42ae-9ea9-f7229aeb22df"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3709), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0677b249-aded-45e8-a46e-91fa8d6aeb13"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3880), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d66e182b-e6ae-42a4-bfe3-b462fe3b6508"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("a96d7a71-4ed9-4b73-a444-6a0a58ebab2b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3714), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f6497509-9700-43a2-ae5d-2ffc9e847dba"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3723), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("937c30ae-4d26-4423-8f34-be5174d52317"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3729), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("22d37476-e6ba-46f9-8646-42bf19ab888b"), null, null, null },
                    { new Guid("07d761fd-818a-48ec-814c-a6f189b2c819"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3740), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("744efa8f-8937-4ae1-aa0d-a8f23cb49449"), null, null, null },
                    { new Guid("07d761fd-818a-48ec-814c-a6f189b2c819"), new Guid("6dccda04-a57a-40db-b3d6-6629468b9e1b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3746), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0b3b71e8-64af-4a47-be28-76637f36e9bf"), null, null, null },
                    { new Guid("07d761fd-818a-48ec-814c-a6f189b2c819"), new Guid("c26b2a61-91ec-42ae-9ea9-f7229aeb22df"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3751), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("effd1e8f-3cd3-403f-be64-75954cdd4bea"), null, null, null },
                    { new Guid("07d761fd-818a-48ec-814c-a6f189b2c819"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3755), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f76841e9-d407-43bb-9e73-6cfe9a68fe4d"), null, null, null },
                    { new Guid("2e588973-d404-4f48-8601-0038839bcb70"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3719), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1684902e-7c9c-4c5c-9455-c081c58f2996"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("0fd1cf6b-1cec-4299-a4cb-0da75c47c62d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3651), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("08855dae-9384-4f03-bb69-74fc43b68ee2"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3871), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3bac496-11b3-4493-bd45-cbe88a74a843"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("a96d7a71-4ed9-4b73-a444-6a0a58ebab2b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3837), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5b8e652d-7e62-4b9d-94d2-88be3f205c60"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3660), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fedb9c0b-99ab-477f-b051-3f3f26a485bb"), null, null, null },
                    { new Guid("cb0e17a8-115f-4b11-88d6-b4b0e4dcf1ca"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3667), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6fa4591d-adc9-443c-a550-e1a5edcfffd6"), null, null, null },
                    { new Guid("cea015a4-1942-430b-b50c-586035b8abc4"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3547), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("477ed2b0-5194-4425-9373-5793b81f645f"), null, null, null },
                    { new Guid("cea015a4-1942-430b-b50c-586035b8abc4"), new Guid("0a9f02f3-cbf0-42c1-9d62-32d6fb2debcd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3552), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("511ef0ab-4d3e-41be-83f3-9537ed20514e"), null, null, null },
                    { new Guid("cea015a4-1942-430b-b50c-586035b8abc4"), new Guid("7118e86f-2701-4269-8f5b-ee30e838ace6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3582), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("376c29a4-4156-441b-bc7a-908e51d4eff1"), null, null, null },
                    { new Guid("cea015a4-1942-430b-b50c-586035b8abc4"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3591), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("08e8413e-f09b-406f-8a90-96bcea992750"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3860), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("88394971-c662-452a-a092-d46e23f1b663"), null, null, null },
                    { new Guid("cea015a4-1942-430b-b50c-586035b8abc4"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3596), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("44e53254-de26-454d-8e70-086f1c8c7ff0"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3781), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1878f027-1717-4b5c-8d90-48125ef60bc4"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3786), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("548b5599-b5b4-49f3-96a4-7f76546fbde1"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3799), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f0c8de4e-8485-42f0-9f80-53300464d1f0"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("0fd1cf6b-1cec-4299-a4cb-0da75c47c62d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3807), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b2a07503-6c2b-485c-a5c1-11f0e3ef54f7"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("6dccda04-a57a-40db-b3d6-6629468b9e1b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3816), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2081ddc1-04b9-4cb0-a512-3b5aff8bd946"), null, null, null },
                    { new Guid("e31cf25c-b70e-497e-8321-7177144db20f"), new Guid("c26b2a61-91ec-42ae-9ea9-f7229aeb22df"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3828), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7d94c58e-63eb-4c6e-a644-0001be1024cd"), null, null, null },
                    { new Guid("cea015a4-1942-430b-b50c-586035b8abc4"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3604), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("21d97a7e-727c-4bd7-9ee4-9dd9b23ddbfe"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("db450937-a76e-413d-a1ef-08cf0b4df951"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3313), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("67b6e6ad-91f9-4a38-becc-8f3f76f3f747"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("a96d7a71-4ed9-4b73-a444-6a0a58ebab2b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3298), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d7c1339-9a2e-45d0-8ca1-4f480d68d04f"), null, null, null },
                    { new Guid("07d761fd-818a-48ec-814c-a6f189b2c819"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3760), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("16d0c9f0-d2ce-4247-8125-ae54861873b0"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("db450937-a76e-413d-a1ef-08cf0b4df951"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2808), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("748e34ec-3dd7-4606-9d5a-3c904cc4d852"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("b64110fb-cb9d-477f-b6df-8704caedf340"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2810), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d5dc361f-74a1-49fc-a924-3562049d99b5"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2813), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e59b2578-8076-4838-8258-bd865f3ace66"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("63cc7c42-e5f4-4f23-9421-2d01296d7cb6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2816), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a81765ca-203c-4aeb-818a-a29abbf3ec76"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("0ec5fb7a-8d94-4127-b583-8c8d155aa395"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2821), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80f66d61-aeb2-498d-bfbd-23dbd2a8318b"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2823), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bc40be24-5c27-41d7-ad27-f0494f70c394"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2805), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("67321284-5fc0-40a6-99ef-b6f899e65c33"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("6877345f-79e9-4b2f-ba9f-5607c38d96f9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2826), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b15d1ee3-7865-4536-949f-35faf8d7bf47"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("50bc3f50-a2a7-4018-919f-3c3f8a05ec72"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3052), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e5ab92f2-bbb0-498d-9b80-6c8bed59b171"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("604addbe-59fa-471d-a28b-6e0543bc48b8"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3057), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("682202e0-7d1a-4b55-a2af-47ae1a775855"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("759ff1f5-7476-4810-8f46-23b53d5f4c43"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3060), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15dfa678-5ad1-47b6-9ca6-57794ad1ac71"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3063), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ad46ac6e-af28-4759-b745-b3a43333e8e5"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("b3871f9b-8700-48b6-b7f1-96a77a9ecb5d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3068), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f6f9b56b-36ff-4906-a5d7-765e36022b3d"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("0a9f02f3-cbf0-42c1-9d62-32d6fb2debcd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3073), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("91bae260-066c-43d7-80a7-4c083225dc9a"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("f6126586-c089-4299-a1a9-a52bdf34f5e2"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2835), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6eb36219-fb14-4492-a70c-f92884666fc6"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("7118e86f-2701-4269-8f5b-ee30e838ace6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3076), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8e910390-91ed-456c-9061-10ef1898689f"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("a96d7a71-4ed9-4b73-a444-6a0a58ebab2b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2801), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("99e0ce7f-9571-4386-8959-0f3972419bf3"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("6dccda04-a57a-40db-b3d6-6629468b9e1b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2795), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("92aaf1ee-a327-498d-b7d0-14287439383d"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("50bc3f50-a2a7-4018-919f-3c3f8a05ec72"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2567), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cbafb958-f7a0-4e63-9f32-455173471d82"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("604addbe-59fa-471d-a28b-6e0543bc48b8"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2694), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f1fe7706-3a6c-412e-a735-d959c209708f"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("759ff1f5-7476-4810-8f46-23b53d5f4c43"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2707), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f06e0398-321e-4ea7-a0dd-b6c0e2a69235"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2732), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fb855e82-3e51-4b68-abea-06326710103c"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("b3871f9b-8700-48b6-b7f1-96a77a9ecb5d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2739), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("53239b05-82ff-4523-b2eb-b02393afff13"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("0a9f02f3-cbf0-42c1-9d62-32d6fb2debcd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2749), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c2753282-79e6-4933-a2b2-1411a0b4c2fa"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("c26b2a61-91ec-42ae-9ea9-f7229aeb22df"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2798), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("31f9efd6-42a9-4a83-a87b-a28c90944e0e"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("7118e86f-2701-4269-8f5b-ee30e838ace6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2766), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("acc51726-f0ac-4ded-a038-7dcc7ceeb9f1"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("a77c2ef9-4b89-40d2-958c-82de2be718f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2773), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8b0aa17d-bc2e-4a90-a8ae-9b770ddeb3c4"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("c46d0214-9e00-428d-9681-c41a620a2bef"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2777), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("79202009-c87a-459a-a6d1-473ab868e21e"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("bcb994d0-81ed-49be-a6f1-c6917cfc96e1"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2781), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bd29a716-e5a7-48fb-9c82-d3d853982f06"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2784), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d945a05a-dc93-44bd-bfbd-f68564d67f64"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2787), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("48f2e3ac-f2b8-47f7-845d-f917a51999d4"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("0fd1cf6b-1cec-4299-a4cb-0da75c47c62d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2790), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e75b9bc2-9ca8-49f4-9964-06631518c378"), null, null, null },
                    { new Guid("8c9d4121-f921-469f-8d23-14316b81ecb3"), new Guid("99bbce70-6777-4a9f-bf0b-fddb30afa69e"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(2769), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3fd66c9d-1640-4b49-9b2d-40a694b0f758"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3305), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("577a922c-bbff-4ee8-a5cb-bf4d2664bc67"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("99bbce70-6777-4a9f-bf0b-fddb30afa69e"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3079), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39bfa212-4d04-435e-851b-a52e3dfe5852"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("c46d0214-9e00-428d-9681-c41a620a2bef"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3088), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("00458719-8571-4ffe-8736-6d9586d6395b"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("759ff1f5-7476-4810-8f46-23b53d5f4c43"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3221), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5f779b36-a486-4091-88ac-6678ae6f8268"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("14ccc78e-defe-493f-8468-b03a490a970c"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3225), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("696352b7-df0c-4465-a933-36da2cfb4058"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("b3871f9b-8700-48b6-b7f1-96a77a9ecb5d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3230), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f59ee1c7-30e7-4f06-bee1-0e2a1e4f1dcb"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("0a9f02f3-cbf0-42c1-9d62-32d6fb2debcd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3236), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9e4aa28a-7b3b-4cb7-94df-6e3dbec6b924"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("7118e86f-2701-4269-8f5b-ee30e838ace6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3247), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cd419d91-3ed5-439d-8621-51a4521a9253"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("99bbce70-6777-4a9f-bf0b-fddb30afa69e"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3252), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("93764693-7588-43e7-a8c0-acc733043efa"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("604addbe-59fa-471d-a28b-6e0543bc48b8"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3212), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1d0b0a03-839a-404b-886d-3832363e7b4a"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("a77c2ef9-4b89-40d2-958c-82de2be718f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3256), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("645bafeb-7256-4734-a7f8-727aa14de83d"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("bcb994d0-81ed-49be-a6f1-c6917cfc96e1"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3271), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0920057b-3029-4c4d-81ef-6c3f3b8f3828"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3276), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("601fede6-da50-42d1-81dc-dcc4967e14df"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3280), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4bcded01-1bba-4db4-bd4a-e65a5fce35bd"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("0fd1cf6b-1cec-4299-a4cb-0da75c47c62d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3285), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c2e1af2e-b34a-442b-80f5-116e86a683ec"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("6dccda04-a57a-40db-b3d6-6629468b9e1b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3289), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("81623a47-0bfd-4a40-80f9-76a86b4b10f1"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("c26b2a61-91ec-42ae-9ea9-f7229aeb22df"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3294), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("664e2fc7-685c-4f99-9a72-5888f6edcd9c"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("c46d0214-9e00-428d-9681-c41a620a2bef"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3262), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9993c668-200e-4aaf-92a0-45652778d758"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("a77c2ef9-4b89-40d2-958c-82de2be718f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3082), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ff14cd7e-ccb2-45e4-8b47-be44ca4372eb"), null, null, null },
                    { new Guid("ecd81b0b-0f28-4c79-9381-4594726802c0"), new Guid("50bc3f50-a2a7-4018-919f-3c3f8a05ec72"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3206), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5053acd6-4593-4fc3-93cb-ac15d5420113"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("6877345f-79e9-4b2f-ba9f-5607c38d96f9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3184), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c20c7a5e-4a69-438a-af7a-6bbd21afbd77"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("bcb994d0-81ed-49be-a6f1-c6917cfc96e1"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3093), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1669aa19-5134-43ab-82e3-9fd6bd6c767c"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("767e08a2-86d1-441a-a731-468622d9e6f4"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3097), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3f608525-aada-4b5f-8b08-d4b4ca8bb8e1"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("6566ee5e-58d2-4a4e-8013-7a64bf0d11fd"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3103), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fb571f82-e5f2-400b-9b2e-adb78edd7c77"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("0fd1cf6b-1cec-4299-a4cb-0da75c47c62d"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3107), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d2e437a-9419-4ca3-abbd-9a2a8dead8b0"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("6dccda04-a57a-40db-b3d6-6629468b9e1b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3111), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bf18699d-4805-442b-b15d-a0dc00cdcc5f"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("c26b2a61-91ec-42ae-9ea9-f7229aeb22df"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3115), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a6f77e47-ccf4-4cb7-9296-1872afe7444e"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("f6126586-c089-4299-a1a9-a52bdf34f5e2"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3188), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9e4f4de0-37d0-44e4-be6f-9f80aa25bc96"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("a96d7a71-4ed9-4b73-a444-6a0a58ebab2b"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3118), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3a162fa-108d-42b1-bd08-e47b15ecbd8d"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("db450937-a76e-413d-a1ef-08cf0b4df951"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3129), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a4cd8272-e297-450d-83c7-bc574c5533a4"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("b64110fb-cb9d-477f-b6df-8704caedf340"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3152), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ec077fa4-0680-456a-94f8-dfb60530afeb"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("0258be77-b71d-4c46-83b7-2addeb9aa2d9"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3166), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("867e268f-ecd8-4de0-936f-5fe66d28dfad"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("63cc7c42-e5f4-4f23-9421-2d01296d7cb6"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3171), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("62205035-f9b2-47d3-a4ba-719b01ea7119"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("0ec5fb7a-8d94-4127-b583-8c8d155aa395"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3175), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b2deb84-d1d2-4145-9d47-27539caba3cb"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3179), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("58e29de3-8151-4d21-a4f8-589a844748fa"), null, null, null },
                    { new Guid("6045c72b-3f8f-49c9-bfc0-1dbf644e5dbb"), new Guid("4ea89fdf-fa85-4024-b8a0-28443d4cd849"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3124), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("539f32e3-aa25-4e3d-9003-6a4316bebe3f"), null, null, null },
                    { new Guid("07d761fd-818a-48ec-814c-a6f189b2c819"), new Guid("668480dc-d8dc-4917-b38c-a2ac65bc5de7"), null, new DateTimeOffset(new DateTime(2020, 10, 8, 4, 22, 41, 262, DateTimeKind.Unspecified).AddTicks(3766), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5caa1fe8-7f82-4e1a-97a5-d2b64d20a9be"), null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalPathItems_ApprovalPathId",
                table: "ApprovalPathItems",
                column: "ApprovalPathId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalPathItems_ApproverId",
                table: "ApprovalPathItems",
                column: "ApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvers_UserId",
                table: "Approvers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyDepartments_DepartmentId",
                table: "CompanyDepartments",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyPositions_PositionId",
                table: "CompanyPositions",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleTemplateColumnGroups_ModuleTemplateId",
                table: "ModuleTemplateColumnGroups",
                column: "ModuleTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleTemplateColumns_ColumnId",
                table: "ModuleTemplateColumns",
                column: "ColumnId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleTemplateColumns_ModuleTemplateGroupId",
                table: "ModuleTemplateColumns",
                column: "ModuleTemplateGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleTemplates_ModuleId",
                table: "ModuleTemplates",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectManagers_UserId",
                table: "ProjectManagers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportColumnGroups_ReportId",
                table: "ReportColumnGroups",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportColumns_ColumnId",
                table: "ReportColumns",
                column: "ColumnId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportColumns_ReportColumnGroupId",
                table: "ReportColumns",
                column: "ReportColumnGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFilterColumnGroups_ReportId",
                table: "ReportFilterColumnGroups",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFilters_ColumnId",
                table: "ReportFilters",
                column: "ColumnId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFilters_ReportFilterGroupId",
                table: "ReportFilters",
                column: "ReportFilterGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ModuleId",
                table: "Reports",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ModuleTemplateId",
                table: "Reports",
                column: "ModuleTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_UserId",
                table: "Reports",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserModuleApprovalPaths_ApprovalPathId",
                table: "UserModuleApprovalPaths",
                column: "ApprovalPathId");

            migrationBuilder.CreateIndex(
                name: "IX_UserModuleApprovalPaths_ModuleId",
                table: "UserModuleApprovalPaths",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserModuleApprovalPaths_UserId",
                table: "UserModuleApprovalPaths",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProjectManagers_ProjectManagerId",
                table: "UserProjectManagers",
                column: "ProjectManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CompanyId",
                table: "Users",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentId",
                table: "Users",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PositionId",
                table: "Users",
                column: "PositionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApprovalPathItems");

            migrationBuilder.DropTable(
                name: "CompanyDepartments");

            migrationBuilder.DropTable(
                name: "CompanyPositions");

            migrationBuilder.DropTable(
                name: "ModuleTemplateColumns");

            migrationBuilder.DropTable(
                name: "ReportColumns");

            migrationBuilder.DropTable(
                name: "ReportFilters");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "UserModuleApprovalPaths");

            migrationBuilder.DropTable(
                name: "UserProjectManagers");

            migrationBuilder.DropTable(
                name: "UserProjects");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Approvers");

            migrationBuilder.DropTable(
                name: "ModuleTemplateColumnGroups");

            migrationBuilder.DropTable(
                name: "ReportColumnGroups");

            migrationBuilder.DropTable(
                name: "Columns");

            migrationBuilder.DropTable(
                name: "ReportFilterColumnGroups");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "ApprovalPaths");

            migrationBuilder.DropTable(
                name: "ProjectManagers");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "ModuleTemplates");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Positions");
        }
    }
}
