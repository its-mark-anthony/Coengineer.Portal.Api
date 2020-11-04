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
                    Name = table.Column<string>(nullable: true),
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
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 671, DateTimeKind.Unspecified).AddTicks(7618), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 671, DateTimeKind.Unspecified).AddTicks(7676), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "CreatorId", "Description", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("16764b76-c75e-4717-9912-d7c32325d174"), 14, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8657), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("7eecc144-a661-4e0f-8412-029bb81303a5"), 16, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8660), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), 18, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8664), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), 17, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8667), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("48da54b6-6abb-4228-8ad3-1c8049030923"), 24, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8676), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), 23, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8679), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("e22bb945-4d39-40b3-9acc-c52b74b3d5d3"), 25, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8682), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("2cac61f8-f396-4a20-a4d0-156520360ceb"), 27, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8685), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Departments", "DepartmentEdit", null, null, null },
                    { new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), 26, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8688), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Departments", "DepartmentView", null, null, null },
                    { new Guid("b56414d9-f0ef-4869-92b7-5a4b637b69b5"), 28, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8692), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Departments", "DepartmentManage", null, null, null },
                    { new Guid("dd6ca6a7-fbc9-47ab-9972-370c2ccff877"), 30, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8695), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Positions", "PositionEdit", null, null, null },
                    { new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), 29, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8700), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Positions", "PositionView", null, null, null },
                    { new Guid("e88d0643-d02c-49d3-947f-5df60cfa381c"), 31, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8703), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Positions", "PositionManage", null, null, null },
                    { new Guid("819be882-1c22-418b-86c9-43d385cb019f"), 15, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8654), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("8971bdda-8fdc-4cee-9e65-9e3983ba71fb"), 13, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8651), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("b223c989-773a-4157-9ddc-2d6c3332f034"), 19, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8673), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("51561a45-eb11-4dac-ae47-a4b7a779939f"), 12, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8644), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("7593a869-3a54-4ecb-b442-6f5c763daf99"), 11, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8648), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("5943cb7b-5d16-4625-bd8d-46297329f5a1"), 2, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8592), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit approval-path list", "ApproverEdit", null, null, null },
                    { new Guid("7b4b82c3-57ee-4f4f-8635-8e110a4a476c"), 3, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8598), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view the approval-path list", "ApprovalPathView", null, null, null },
                    { new Guid("0a16e167-b98b-415d-8ac4-2b61672896e2"), 4, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8602), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit approval-path list", "ApprovalPathEdit", null, null, null },
                    { new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), 8, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8605), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view its own user profile", "UserView", null, null, null },
                    { new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), 9, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8615), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("982c318c-faee-40ee-a86e-8c74e7495cdb"), 10, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8618), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("6bbd472b-8037-4517-be3a-c5db091c2988"), 1, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8514), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view the approval-path list", "ApproverView", null, null, null },
                    { new Guid("36608490-b3e8-48e8-8f23-b44a7077367e"), 6, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8625), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("7b7ead0a-349f-4bc0-bd74-8b180020d603"), 7, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8628), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("d1eff729-a496-4041-b1ec-0bb8c07b96c4"), 21, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8632), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("376a3015-4055-4904-b8c4-7ed0a4cb9c13"), 20, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8635), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("2f76bec3-7835-4860-ae3b-93ef06318971"), 22, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8639), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("fcbf38bb-1294-41e1-8af3-2768b0620bf8"), 5, null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 675, DateTimeKind.Unspecified).AddTicks(8621), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Name", "Type", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("4ccfe4b5-9cd8-4f88-915d-563db59892b9"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 665, DateTimeKind.Unspecified).AddTicks(2661), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("ab3e19b7-6f45-4fba-a045-f6d69c45145d"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 670, DateTimeKind.Unspecified).AddTicks(9401), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null },
                    { new Guid("00ac9e5f-8ed3-4842-96cf-e7b230e51a51"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 670, DateTimeKind.Unspecified).AddTicks(9444), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("b72d5909-a465-4ee7-a367-0942769bff19"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 670, DateTimeKind.Unspecified).AddTicks(9447), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Description", "IsSystemAdmin", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8587), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("ff6bdf3c-1c36-4b7a-b676-fda2baef2c4d"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8585), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8582), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8573), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8488), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8568), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("8b5f6521-c469-4232-bcd9-3875b3e2ce51"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8566), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8562), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8590), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8571), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("361b87e2-6772-425a-a26f-d2549e344027"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 679, DateTimeKind.Unspecified).AddTicks(8592), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "CompanyPositions",
                columns: new[] { "CompanyId", "PositionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("4ccfe4b5-9cd8-4f88-915d-563db59892b9"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 671, DateTimeKind.Unspecified).AddTicks(9781), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2bd6c0d0-f3d3-4f45-9845-79d14d82af56"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("ab3e19b7-6f45-4fba-a045-f6d69c45145d"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 671, DateTimeKind.Unspecified).AddTicks(9863), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3f255e05-6ef4-464b-834a-3323f0653048"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("00ac9e5f-8ed3-4842-96cf-e7b230e51a51"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 671, DateTimeKind.Unspecified).AddTicks(9869), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b2279b10-fedc-4bfb-92a5-18ab5a8cd0ff"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("b72d5909-a465-4ee7-a367-0942769bff19"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 671, DateTimeKind.Unspecified).AddTicks(9873), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e0c7c1ee-38c6-40b3-9b7b-f003f1035aa3"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4908), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("61f3543d-dcb0-4d23-a134-2cbd876ae953"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4913), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7dd069b1-ef3f-4272-abb9-7bed68cd5ba0"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("7593a869-3a54-4ecb-b442-6f5c763daf99"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4915), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ac6b47ca-9e75-4196-bceb-7ea903c993d1"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("51561a45-eb11-4dac-ae47-a4b7a779939f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4918), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("851c25c5-043e-492b-83c1-7092b7465f15"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("8971bdda-8fdc-4cee-9e65-9e3983ba71fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4920), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("29c59b12-ccc3-4ab4-8cea-ec58af5da052"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4924), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("70deaa6d-46aa-4cf0-a4f8-50d4329d2960"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4926), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("db7bd1c5-3f97-4442-89e6-a42bcc47cce2"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("b223c989-773a-4157-9ddc-2d6c3332f034"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4928), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e4e1a2f8-c1fc-4e49-956c-5b39332a6d7f"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4936), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9181c6ff-f3ab-4421-b3fe-7461962413bd"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4902), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("38058ff6-d743-4093-84a2-70c7c0718260"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4939), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cdf6735a-d99b-4926-ad4b-90a1c9aab422"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4941), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("85899f81-6112-43bd-a29d-b9472ef4863e"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4974), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4ab3a4a7-acff-4cfc-8fda-4802923590eb"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4977), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1b9d1c7-5c4e-4ea1-bce1-e4206131eff7"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("7593a869-3a54-4ecb-b442-6f5c763daf99"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4980), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6395bb63-a119-4b41-8c97-75adc2305b3f"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("51561a45-eb11-4dac-ae47-a4b7a779939f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4982), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9fbbfb97-c6ee-4680-acbc-1949a810d086"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("8971bdda-8fdc-4cee-9e65-9e3983ba71fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4985), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d3a31ef-c860-42fa-9aa6-7f6de24fe59d"), null, null, null },
                    { new Guid("17d8f1dd-74d7-4ef1-8812-04784865c3b5"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4931), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a98c7423-4d1f-4e69-9eb4-f8beec5b39a6"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4900), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7071a7c2-65b3-4be6-82ce-8c877f91ea0d"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("d1eff729-a496-4041-b1ec-0bb8c07b96c4"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4895), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66c6c11b-1c9e-4e31-adce-90601d981b87"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4988), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("72d54879-7434-4b58-b55d-f5f0e8fb3883"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("48da54b6-6abb-4228-8ad3-1c8049030923"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4832), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("32863be4-9a82-4194-98b7-a0dc1649585b"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("e22bb945-4d39-40b3-9acc-c52b74b3d5d3"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4834), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dad0e0fe-d2ab-4a3c-8e13-00cdf447eb84"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4837), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8e0e5bb-86ad-4c19-8678-4c302978e2a1"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("2cac61f8-f396-4a20-a4d0-156520360ceb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4840), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e6f5dac6-c46a-4b26-873b-95c3d006f5ee"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("b56414d9-f0ef-4869-92b7-5a4b637b69b5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4842), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f58fd287-b52d-48ce-b069-833fd9a4f954"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4845), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3b3150f-6e13-4691-82f8-b65c3dd3475b"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("dd6ca6a7-fbc9-47ab-9972-370c2ccff877"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4849), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("df72b830-1b75-4a2a-a29d-2f9bb1f45476"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("e88d0643-d02c-49d3-947f-5df60cfa381c"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4851), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2a9763ee-78ac-4590-9163-ba24365f5b12"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4868), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("54611553-ea8b-4703-8d5c-3b867eb93c2f"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4872), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("99255b1e-d367-4374-98ff-bd750165c7d5"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("7593a869-3a54-4ecb-b442-6f5c763daf99"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4874), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("54b248e7-3b3e-40e2-a17b-33502bc3459d"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("51561a45-eb11-4dac-ae47-a4b7a779939f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4877), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3591e839-b567-454d-985e-2b02f472ca1a"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4879), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3089cd31-6e35-441e-b1e1-ccfad776bbc9"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("819be882-1c22-418b-86c9-43d385cb019f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4883), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("21eafb54-e7dc-4a91-955d-7ea6da370c6a"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4887), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f521bc9c-e759-4fe9-b506-aa78535fd4a2"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4889), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("813d72cb-9d7a-40de-900b-93cc0857a8b9"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("376a3015-4055-4904-b8c4-7ed0a4cb9c13"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4892), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7570dd8b-9bb7-40cc-81de-874af8ec3cf1"), null, null, null },
                    { new Guid("e16969dd-1319-4f40-9661-b640bf6fa37d"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4898), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5f0a9c28-7204-40bc-a63f-3978b83610f3"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4992), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2061e9b7-2874-493c-99fa-034e0e7dcfc9"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4997), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("21168f90-88f6-452f-8ac7-ff39bfb2361e"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4830), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2b0074ea-adf5-4dc5-9422-ab45e923df6a"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5010), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3a9afc97-76a1-4307-acfc-56b988375f47"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5013), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("06c625e2-91f5-4205-aa87-090fc7585388"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5017), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f861b20b-b1e2-4f0c-8fc7-48d130cec5ef"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5020), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3a8709a4-bd81-4fa9-898b-179d1fbd3676"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("b223c989-773a-4157-9ddc-2d6c3332f034"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5022), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("34ca7679-78e7-4e65-9387-aec4352aeabe"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("376a3015-4055-4904-b8c4-7ed0a4cb9c13"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5026), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7dbf131a-38d3-457b-b9b0-1bcd666cc6af"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("d1eff729-a496-4041-b1ec-0bb8c07b96c4"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5028), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("191167db-c973-4a83-b91d-b4cb266c9002"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("2f76bec3-7835-4860-ae3b-93ef06318971"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5030), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cc271a57-0df9-456b-9181-4fa7652fb2c8"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5033), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("24a7f505-f5a2-4903-84ce-a01e7cb59a9a"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5036), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a55e5ff7-fcea-4d25-8647-a6e5b2a84a46"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5040), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("98f0cba7-ef97-4cfd-8cd0-a1af1f4602cd"), null, null, null },
                    { new Guid("0170ec1c-72bb-47e1-bd18-8021748906c8"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5043), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("50dff04b-68e7-4f4e-8fdd-6b2aa7cfe249"), null, null, null },
                    { new Guid("361b87e2-6772-425a-a26f-d2549e344027"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5047), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ede5b0a0-ac7e-48c2-b21d-a298be7ac28b"), null, null, null },
                    { new Guid("361b87e2-6772-425a-a26f-d2549e344027"), new Guid("376a3015-4055-4904-b8c4-7ed0a4cb9c13"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5050), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9c97e639-145f-4f8b-9f40-1dd4f226c42b"), null, null, null },
                    { new Guid("361b87e2-6772-425a-a26f-d2549e344027"), new Guid("d1eff729-a496-4041-b1ec-0bb8c07b96c4"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5052), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dad95235-59c2-4333-91f3-ddf55b225880"), null, null, null },
                    { new Guid("361b87e2-6772-425a-a26f-d2549e344027"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5055), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2cab7376-19a5-41bc-8383-f6e79f56244e"), null, null, null },
                    { new Guid("361b87e2-6772-425a-a26f-d2549e344027"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5057), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ace252d8-9f77-46dc-b8dd-b7cb8de17972"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5163), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1c3d4e0c-40db-4a14-ae90-3ba4165715ad"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5160), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4bf211ea-84ab-49b3-9c82-061927e05064"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5158), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1991e777-b141-419f-8f7d-bbdd6b2d767b"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5154), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("19bd499b-7138-48c8-954f-b6ea57724f29"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5000), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("46b5c0ad-bec1-4abc-bf74-ed61cbfec7d4"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5003), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1a83edca-6d58-4561-8398-16c35067ffbf"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5005), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b4146b67-bb12-4e9f-a1f8-6939c1e93d16"), null, null, null },
                    { new Guid("ff6bdf3c-1c36-4b7a-b676-fda2baef2c4d"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4945), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("29ccae0a-7665-4030-bda4-ebe3749df68c"), null, null, null },
                    { new Guid("ff6bdf3c-1c36-4b7a-b676-fda2baef2c4d"), new Guid("7593a869-3a54-4ecb-b442-6f5c763daf99"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4948), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8d5a2214-45e7-4ed2-b461-5e2db6f4700d"), null, null, null },
                    { new Guid("ff6bdf3c-1c36-4b7a-b676-fda2baef2c4d"), new Guid("51561a45-eb11-4dac-ae47-a4b7a779939f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4951), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("08b2fa3c-a390-4073-9df8-92897e75933e"), null, null, null },
                    { new Guid("ff6bdf3c-1c36-4b7a-b676-fda2baef2c4d"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4953), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e0ff8913-662b-442d-aaa3-4af6be027c85"), null, null, null },
                    { new Guid("ff6bdf3c-1c36-4b7a-b676-fda2baef2c4d"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4956), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("64c81e8b-e8d5-4549-8bcd-cfa3246701ce"), null, null, null },
                    { new Guid("a4cc47c9-b88d-4897-bf94-382692ab73da"), new Guid("b223c989-773a-4157-9ddc-2d6c3332f034"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4995), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09e28845-fb4d-45dd-979f-44ff7a091852"), null, null, null },
                    { new Guid("ff6bdf3c-1c36-4b7a-b676-fda2baef2c4d"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4961), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("49787b42-238a-4b12-9a66-c4babddf01d2"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5130), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("60ba5a40-d085-488c-adf1-dd4308b319e9"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5133), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f4bc27f1-be04-446a-975c-e221cb932fb5"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5136), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0474b844-60fc-4f3b-8dca-a3a339aadfd6"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5138), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4f948705-4fc7-4027-b089-d4236f4df8d4"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("b223c989-773a-4157-9ddc-2d6c3332f034"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5141), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a0fdc643-587e-4c19-841e-ec57752cdaeb"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("376a3015-4055-4904-b8c4-7ed0a4cb9c13"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5144), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8dffd36c-067c-457a-b93a-935597f7ee04"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("d1eff729-a496-4041-b1ec-0bb8c07b96c4"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5147), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("afbcd745-ea5a-44c8-a5aa-be1448263964"), null, null, null },
                    { new Guid("d33702a2-f03b-4ab7-a6ed-b2ab7f870385"), new Guid("2f76bec3-7835-4860-ae3b-93ef06318971"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5151), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f5572487-953d-4026-9b42-d5cd2f0c2734"), null, null, null },
                    { new Guid("ff6bdf3c-1c36-4b7a-b676-fda2baef2c4d"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4963), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("45e688cd-1735-400b-ad6e-649d8764b67a"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("2f76bec3-7835-4860-ae3b-93ef06318971"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4827), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("df12d326-c911-4bbf-b3ed-2f46ebd55f27"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("376a3015-4055-4904-b8c4-7ed0a4cb9c13"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4820), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8a8e9c5c-38b3-45dd-b8c1-08c407c6eeb8"), null, null, null },
                    { new Guid("361b87e2-6772-425a-a26f-d2549e344027"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5061), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7f153c1b-ad14-484c-8c1b-ca3340515fc5"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("2f76bec3-7835-4860-ae3b-93ef06318971"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4306), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5d3621dc-7b94-4943-b08a-f89fd57025cc"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4308), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("13fc4b9b-af74-4dcb-b30a-a41079120602"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("48da54b6-6abb-4228-8ad3-1c8049030923"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4311), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6c35c085-52ab-44a4-8219-ae5bb7d1292d"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("e22bb945-4d39-40b3-9acc-c52b74b3d5d3"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4313), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8ce738d4-c32b-46c3-a6f4-6c65c775fd74"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4316), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6083c243-2e2f-48d9-8507-5abd7802c895"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("2cac61f8-f396-4a20-a4d0-156520360ceb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4318), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("874edbb8-b032-4723-b103-6b5e34d21655"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("b56414d9-f0ef-4869-92b7-5a4b637b69b5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4322), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("293fd0e2-9aea-4b4c-9a7d-0313616d75ad"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4325), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3e761631-2a3d-4090-94ce-fe7afce5185f"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("dd6ca6a7-fbc9-47ab-9972-370c2ccff877"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4327), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9cfca9e2-43e9-47bb-8e29-3ce2638c8c1b"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("e88d0643-d02c-49d3-947f-5df60cfa381c"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4330), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("812f0d30-04c6-4900-a600-508306fc0a15"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("6bbd472b-8037-4517-be3a-c5db091c2988"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4492), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d69c26b-c1ea-4c9d-a89d-ab1adf307623"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("5943cb7b-5d16-4625-bd8d-46297329f5a1"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4499), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6feaf840-457b-4a00-963f-8ad39022bf06"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("7b4b82c3-57ee-4f4f-8635-8e110a4a476c"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4503), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3d9e8a0-dfed-4da8-8d49-4ff6ba4faf6e"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("0a16e167-b98b-415d-8ac4-2b61672896e2"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4507), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c931f6b6-5be5-4423-95b7-f5812d9851e7"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("fcbf38bb-1294-41e1-8af3-2768b0620bf8"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4514), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("21e41a4f-3c43-4e31-be20-f07fb696be9b"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("36608490-b3e8-48e8-8f23-b44a7077367e"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4520), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1c284ac-1030-48ad-819c-736fb846e16f"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("7b7ead0a-349f-4bc0-bd74-8b180020d603"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4525), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("43b0c346-86e3-433c-975a-ad85e1ab6bf7"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("d1eff729-a496-4041-b1ec-0bb8c07b96c4"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4296), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("319b7755-9ef9-43c2-873a-7ad05dad4719"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4529), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b9c8d347-e814-423d-b0c1-9bd1ad8de9df"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("376a3015-4055-4904-b8c4-7ed0a4cb9c13"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4293), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("42d807c2-326d-4758-bf01-6708c286348e"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4287), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0ba99b5e-7f22-4c06-92d8-ebdba0a2c12e"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("6bbd472b-8037-4517-be3a-c5db091c2988"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4161), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("134b1d77-ea2d-4eff-8143-7f877fe65d6f"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("5943cb7b-5d16-4625-bd8d-46297329f5a1"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4229), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("87116fbb-904e-4ce1-9e1b-10e3c60a5bb7"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("7b4b82c3-57ee-4f4f-8635-8e110a4a476c"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4234), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("08da6c70-c0e8-41d4-a08a-4ee69c03b510"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("0a16e167-b98b-415d-8ac4-2b61672896e2"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4243), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fdfc28e9-4fce-4d9c-ba13-662200a4226b"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("fcbf38bb-1294-41e1-8af3-2768b0620bf8"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4246), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("357dfecd-68e0-4505-b31c-454e85384fa5"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("36608490-b3e8-48e8-8f23-b44a7077367e"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4252), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("acef766f-57ef-49b4-a31f-97053361f771"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("7b7ead0a-349f-4bc0-bd74-8b180020d603"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4254), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4ecf9be0-396d-43d1-b3a1-1f8f30f79972"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4257), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1f3dcb80-3f5a-4270-9d9a-ada8c203089b"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4260), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("28f2ca76-916e-4906-af27-d72a91118657"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("982c318c-faee-40ee-a86e-8c74e7495cdb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4263), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cda63ceb-f72e-4792-a89e-545bd80f6f61"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("7593a869-3a54-4ecb-b442-6f5c763daf99"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4266), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0a00a78e-ccc6-4236-9ab1-fac4f4bb2441"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("51561a45-eb11-4dac-ae47-a4b7a779939f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4271), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("536a355a-098c-42dd-a574-37fd44c044e1"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("8971bdda-8fdc-4cee-9e65-9e3983ba71fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4273), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5578f0cf-b91c-4d98-89ed-4f28ee7f41bc"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4276), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1e2c58b-fc07-420d-be86-446a9cfebb62"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("819be882-1c22-418b-86c9-43d385cb019f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4278), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("17a52398-7521-4a75-8a5e-63bf822584d7"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("7eecc144-a661-4e0f-8412-029bb81303a5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4281), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3fc3ece1-5958-46e3-a740-6326382949b6"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4283), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c2ce81b4-910b-4582-a64a-05d8d2eea092"), null, null, null },
                    { new Guid("52047a38-726b-4546-b9b7-2a15e13357f3"), new Guid("b223c989-773a-4157-9ddc-2d6c3332f034"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4289), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eda597b1-6f18-486b-b661-b59e47d139ec"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4532), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("efeede8c-9926-48b8-9245-6c633d1bac94"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("982c318c-faee-40ee-a86e-8c74e7495cdb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4538), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("13d3b630-006b-4b13-a671-075d9ff1890b"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("7593a869-3a54-4ecb-b442-6f5c763daf99"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4542), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a5bd54ba-5c2b-4aa2-a0a7-9c621aaddb6e"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("7b4b82c3-57ee-4f4f-8635-8e110a4a476c"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4715), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cf37ef3a-fbd0-478a-92a0-870b69e457a5"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("0a16e167-b98b-415d-8ac4-2b61672896e2"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4719), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1d27ec4f-8450-499a-9d5d-8e708ea3254b"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("fcbf38bb-1294-41e1-8af3-2768b0620bf8"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4723), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a10f9bf4-b700-49ee-84de-43965c6de4a5"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("36608490-b3e8-48e8-8f23-b44a7077367e"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4735), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8f3b34ce-53ab-45e0-9842-4ac17d456369"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("7b7ead0a-349f-4bc0-bd74-8b180020d603"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4758), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fe612d92-3d57-4f4c-a4be-7b2aea7050ab"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("96d26d42-fdce-4902-90d3-3b34dfc53bb0"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4767), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e24ff16f-56af-4b2a-bd16-8e3ba6f0cbed"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("f94efb45-525c-442a-b972-c28f53e9e0fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4771), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("beb50129-4ddf-49f7-b955-c3394716ca90"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("982c318c-faee-40ee-a86e-8c74e7495cdb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4780), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("20c297aa-64b0-45e0-b587-14220e939817"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("7593a869-3a54-4ecb-b442-6f5c763daf99"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4784), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8f1c41b2-5f3e-42c2-a2eb-83bc85a77705"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("51561a45-eb11-4dac-ae47-a4b7a779939f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4788), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0769cf43-6b10-4c71-8844-deef1d42c8f0"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("8971bdda-8fdc-4cee-9e65-9e3983ba71fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4792), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5f2c6b95-a280-4eb8-b5ca-1eff3c7ac6f2"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4800), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2c443daf-cdbe-4bb2-93b8-2c57cea31901"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("819be882-1c22-418b-86c9-43d385cb019f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4805), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("96b89fcb-335e-4a22-8dc7-4aab8a55d869"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("7eecc144-a661-4e0f-8412-029bb81303a5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4808), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0c3b939a-bb85-472f-8db9-5b1bbcb1c9b3"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4811), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("48a5c753-fea0-417a-9889-0f6f08c17633"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4815), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e2c60240-9da9-464d-8579-be02c833bd91"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("b223c989-773a-4157-9ddc-2d6c3332f034"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4818), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("04f43fe5-a518-4897-80b0-bb897f97d27e"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("5943cb7b-5d16-4625-bd8d-46297329f5a1"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4711), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("77fe9263-9d81-4bd3-9b95-0aeb07318632"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("6bbd472b-8037-4517-be3a-c5db091c2988"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4701), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f4c39515-7294-4f40-ab19-982b4f5537e2"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("e88d0643-d02c-49d3-947f-5df60cfa381c"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4681), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("88dce9c5-2786-4f8b-bdc1-8f51cc13ab60"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("dd6ca6a7-fbc9-47ab-9972-370c2ccff877"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4677), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39216be8-0317-445e-8ce9-45ff639470f4"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("51561a45-eb11-4dac-ae47-a4b7a779939f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4546), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b59faee5-b624-4a52-a72f-8d8a3848949c"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("8971bdda-8fdc-4cee-9e65-9e3983ba71fb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4553), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a863fd7e-16dd-4d3c-b318-e0594a6cec7c"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("16764b76-c75e-4717-9912-d7c32325d174"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4556), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("99934f7c-464c-4eeb-ad02-3f952f6e6c11"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("819be882-1c22-418b-86c9-43d385cb019f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4560), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("faa20eb8-45fe-4c49-9b0f-a210f8afbaf9"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("7eecc144-a661-4e0f-8412-029bb81303a5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4564), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d24eb171-3bcb-4131-b1e2-a9367826b0e2"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("2f594deb-4e92-4293-9b9b-9dd00475e42f"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4567), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dc55f6b2-d4cd-4532-ad02-6d880acbfb24"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("d89b48ef-7144-43b4-8089-7caf117d77ad"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4596), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9dbb092c-5059-41d1-9335-852b079669fd"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("b223c989-773a-4157-9ddc-2d6c3332f034"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4603), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8adf3b0c-12a6-4e77-8635-267d68c43ef4"), null, null, null },
                    { new Guid("c453fb8a-8c57-4679-985c-08d988319ed4"), new Guid("d1eff729-a496-4041-b1ec-0bb8c07b96c4"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4823), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8b8785c9-f1c3-4a75-a887-8a7e77305c4d"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("376a3015-4055-4904-b8c4-7ed0a4cb9c13"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4607), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7b9c9e2e-c192-46d5-919a-d2826b87453d"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("2f76bec3-7835-4860-ae3b-93ef06318971"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4627), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b34ef118-5e7d-4c66-a2ab-efec8bbc765d"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("3ea7c1c2-6e1f-419d-90b4-5e243c9a5303"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4633), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("77147263-424d-4491-a66a-60514876cef7"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("48da54b6-6abb-4228-8ad3-1c8049030923"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4636), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a79ee92e-e077-45f9-a2c4-81294b600805"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("e22bb945-4d39-40b3-9acc-c52b74b3d5d3"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4640), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("961cee03-9cfe-4d69-8552-437a85a84c85"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("6fc9671b-ed5f-46d9-bb32-fbd52feb3a11"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4643), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e9d8015d-45c3-483a-9ab4-00db56fab817"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("2cac61f8-f396-4a20-a4d0-156520360ceb"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4647), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bd76ce15-54bb-4e8f-b2a2-b4d469bbfeff"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("b56414d9-f0ef-4869-92b7-5a4b637b69b5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4651), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a9d2e92e-4d32-4229-91af-db3dc752d9b3"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4671), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d05165b0-948b-4d97-8fe4-6282313f2449"), null, null, null },
                    { new Guid("070ff654-8a5c-4164-b469-7e1572b597c1"), new Guid("d1eff729-a496-4041-b1ec-0bb8c07b96c4"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(4618), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9a1b909a-511f-4361-a18f-849464cff7e4"), null, null, null },
                    { new Guid("361b87e2-6772-425a-a26f-d2549e344027"), new Guid("9dd314ec-d4f3-4200-a26e-f590ed9c2ec5"), null, new DateTimeOffset(new DateTime(2020, 11, 3, 6, 25, 42, 681, DateTimeKind.Unspecified).AddTicks(5124), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d4648c98-4fe4-4c7f-bad3-c5edb050bc86"), null, null, null }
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
