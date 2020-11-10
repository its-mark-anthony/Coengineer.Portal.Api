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
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 468, DateTimeKind.Unspecified).AddTicks(2908), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 468, DateTimeKind.Unspecified).AddTicks(2976), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "CreatorId", "Description", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("e2218e7d-230b-43b6-b742-55c271c7b493"), 1, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 470, DateTimeKind.Unspecified).AddTicks(5731), new TimeSpan(0, 0, 0, 0, 0)), null, "Administration", null, null, null },
                    { new Guid("635fccb7-ceaa-4073-be44-fabf4f34be4b"), 2, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 470, DateTimeKind.Unspecified).AddTicks(6168), new TimeSpan(0, 0, 0, 0, 0)), null, "Project", null, null, null },
                    { new Guid("13bab239-8de0-4485-80ae-81b1c3e14eb0"), 3, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 470, DateTimeKind.Unspecified).AddTicks(6190), new TimeSpan(0, 0, 0, 0, 0)), null, "Timesheet", null, null, null },
                    { new Guid("e126df6f-ff3c-4487-bd75-84b9112a9cf3"), 4, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 470, DateTimeKind.Unspecified).AddTicks(6195), new TimeSpan(0, 0, 0, 0, 0)), null, "Timeoff", null, null, null },
                    { new Guid("bdbfa1b0-8df7-41b4-803b-980f854bad71"), 5, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 470, DateTimeKind.Unspecified).AddTicks(6199), new TimeSpan(0, 0, 0, 0, 0)), null, "User", null, null, null },
                    { new Guid("191ff355-66b4-452c-9c7e-75e4960e7b9e"), 6, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 470, DateTimeKind.Unspecified).AddTicks(6203), new TimeSpan(0, 0, 0, 0, 0)), null, "Company", null, null, null },
                    { new Guid("2b1218b0-a24d-4fc4-b8d8-79d79fcdac1b"), 7, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 470, DateTimeKind.Unspecified).AddTicks(6207), new TimeSpan(0, 0, 0, 0, 0)), null, "Department", null, null, null },
                    { new Guid("30ce7479-5d6f-42e9-a25b-e62d1c140a0d"), 8, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 470, DateTimeKind.Unspecified).AddTicks(6211), new TimeSpan(0, 0, 0, 0, 0)), null, "Task", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "CreatorId", "Description", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("98583622-bccc-4401-bfb1-eff30a46370f"), 16, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2728), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), 18, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2733), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), 17, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2737), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("d714c5f0-dd97-426b-9e09-edcf2b743d73"), 19, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2741), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("12fff1ea-6b85-4eab-94ec-261085c07b00"), 24, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2756), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("93566153-b9e7-443d-82db-db57281983db"), 23, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2760), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("3a33128b-1056-49e9-949d-a21b78683344"), 30, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2785), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Positions", "PositionEdit", null, null, null },
                    { new Guid("2007b34d-2b94-4def-b11c-efa6d1865af4"), 27, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2772), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Departments", "DepartmentEdit", null, null, null },
                    { new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), 26, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2776), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Departments", "DepartmentView", null, null, null },
                    { new Guid("f6ca4697-c361-491e-989d-5410ebee6c93"), 28, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2780), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Departments", "DepartmentManage", null, null, null },
                    { new Guid("69a01b6b-6f20-41b1-aac8-e82a6c401252"), 15, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2719), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), 29, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2789), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Positions", "PositionView", null, null, null },
                    { new Guid("fd31f590-75a9-475f-b45a-4445d40ebbf5"), 31, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2793), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Positions", "PositionManage", null, null, null },
                    { new Guid("1b510b70-3585-422c-a0ce-0f511fa28549"), 25, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2767), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("eb3454fc-4fb3-4aba-a3e8-86484620692a"), 13, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2712), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), 14, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2724), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("082368e6-7de5-4b5e-b17a-2d436820ebc0"), 12, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2703), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("4eb82f1e-1f6c-4da6-b7c4-95fea635fb62"), 11, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2707), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("1f8d9528-c774-4807-a319-5af593c931b8"), 2, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2638), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit approval-path list", "ApproverEdit", null, null, null },
                    { new Guid("63ccce46-4f95-4660-a6e6-f069c68ad81d"), 3, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2647), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view the approval-path list", "ApprovalPathView", null, null, null },
                    { new Guid("17798d74-b785-4f08-988f-c09a7f2d9ed4"), 4, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2652), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit approval-path list", "ApprovalPathEdit", null, null, null },
                    { new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), 8, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2656), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view its own user profile", "UserView", null, null, null },
                    { new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), 9, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2660), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("4c37fee7-55e4-488a-a361-7d879f4c1fe5"), 10, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2665), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("820dcb0c-fcfd-47a1-baab-9820cb0c1986"), 1, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2523), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view the approval-path list", "ApproverView", null, null, null },
                    { new Guid("69ac37ce-f332-47ba-8307-70914ea4681b"), 6, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2680), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("e854d3be-488c-4842-b469-7c43ad70ba29"), 7, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2685), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("13a41d6d-2af1-4ef1-a28e-9c83be765596"), 21, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2690), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("286cfbe1-86ec-4c73-a3d4-0301aa48585f"), 20, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2694), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("f2f2f122-88bf-4a89-af7e-6827ac3f09b9"), 22, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2698), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("fb452418-027c-4db4-871c-c6ce93ffed44"), 5, null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 473, DateTimeKind.Unspecified).AddTicks(2669), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Name", "Type", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("e734bc77-4242-459f-affd-080f16b1595b"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 462, DateTimeKind.Unspecified).AddTicks(8518), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("554f58f6-0f9b-446b-ade5-e049b992c504"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 467, DateTimeKind.Unspecified).AddTicks(5150), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null },
                    { new Guid("1f04125c-bc81-43b6-8d9b-683287cb0da4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 467, DateTimeKind.Unspecified).AddTicks(5189), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("36f5612f-d51e-42fe-9354-19eae91dcf1b"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 467, DateTimeKind.Unspecified).AddTicks(5193), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Description", "IsSystemAdmin", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1494), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("9cae0d47-f4b9-41f8-9168-ac899b72a1dd"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1491), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1487), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1469), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1355), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1462), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("9d4732ef-be36-4ebf-87b1-87227419a108"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1459), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1453), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1500), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1466), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("8427031b-832c-4278-a7e6-3bc12c7ba9e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 477, DateTimeKind.Unspecified).AddTicks(1503), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "CompanyPositions",
                columns: new[] { "CompanyId", "PositionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("e734bc77-4242-459f-affd-080f16b1595b"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 468, DateTimeKind.Unspecified).AddTicks(4700), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c41a5d01-fdfd-4b02-bb05-1015a409553c"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("554f58f6-0f9b-446b-ade5-e049b992c504"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 468, DateTimeKind.Unspecified).AddTicks(4790), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7d6cb948-9903-475d-a9ac-4b550b07e758"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("1f04125c-bc81-43b6-8d9b-683287cb0da4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 468, DateTimeKind.Unspecified).AddTicks(4798), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("91d889fa-8734-4abd-9bc0-2a143764588f"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("36f5612f-d51e-42fe-9354-19eae91dcf1b"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 468, DateTimeKind.Unspecified).AddTicks(4803), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("65308b1a-644b-4846-9af9-f163ae6d65cd"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5463), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("909f1a72-d8c7-41b3-84a7-d555427601e4"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5475), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("71b6d273-4f00-436f-b79b-ee06888f6ad5"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("4eb82f1e-1f6c-4da6-b7c4-95fea635fb62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5478), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("822f25a7-2d47-4f69-b632-714609f4e2be"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("082368e6-7de5-4b5e-b17a-2d436820ebc0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5481), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9d9904f5-d84b-4801-a95d-8f9e10947c6b"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("eb3454fc-4fb3-4aba-a3e8-86484620692a"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5487), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("52bfad47-b547-412d-94c6-0df732880208"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5492), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b1933d05-ab6c-42dc-89f6-e665497e8687"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5496), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b3916d33-78e4-40e8-824d-6563d494c891"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("d714c5f0-dd97-426b-9e09-edcf2b743d73"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5499), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("43e7029a-7b5d-43de-9543-6d954b33095a"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5507), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8dfa66bb-6339-4156-a3ed-367c1699ce3f"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5457), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7de163bd-9e9c-4209-81c7-487b9b786d85"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5511), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2294b426-8b82-4ca1-9091-bc48d9cfd58b"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5514), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2643376c-b78d-48bd-a307-efcb54d0b390"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5554), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4ed05d1a-1246-422c-8e37-8be3c9818bc1"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5561), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("700d01c8-df8a-401c-9bba-9f299770b590"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("4eb82f1e-1f6c-4da6-b7c4-95fea635fb62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5565), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7acf5706-ab70-4dd6-a86e-658e9214f49d"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("082368e6-7de5-4b5e-b17a-2d436820ebc0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5568), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a9a6e941-2819-4ea4-8688-fdbefbf5d2c1"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("eb3454fc-4fb3-4aba-a3e8-86484620692a"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5572), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ea204379-aa47-4282-95a1-1bc4efcd17d9"), null, null, null },
                    { new Guid("88144bd0-51e7-478c-a3ff-b88cae3d1184"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5503), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b4200620-d174-474d-b90b-d96bcb3f8c78"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5454), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0ca4a7e3-eb51-4173-9a22-74f66899f3b9"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("13a41d6d-2af1-4ef1-a28e-9c83be765596"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5447), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5d6ae819-307f-470d-82ce-35ed038fb5b7"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5576), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15f8b3c8-d0ff-4b8d-9b12-873b1e083da4"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("12fff1ea-6b85-4eab-94ec-261085c07b00"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5368), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e089a30-e27f-4025-b4d5-0783c37c0e2a"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("1b510b70-3585-422c-a0ce-0f511fa28549"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5374), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("51293974-9ef6-4e71-a2e8-e7a2d7783786"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5377), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("217b489e-32d1-406b-b66b-7cc11a484a72"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("2007b34d-2b94-4def-b11c-efa6d1865af4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5381), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d9c655d3-7f32-4f0e-bd7b-acbe682f0b57"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("f6ca4697-c361-491e-989d-5410ebee6c93"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5385), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d4dae362-7d73-4702-befa-794ba75c5676"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5388), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("50c28847-23a5-40d1-b73e-07198a9020b1"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("3a33128b-1056-49e9-949d-a21b78683344"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5392), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ce54165-8e5a-427b-966c-5563b355d405"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("fd31f590-75a9-475f-b45a-4445d40ebbf5"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5396), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("543536f9-bebc-4e04-a602-cc103dbf9f5c"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5406), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("45451ca9-6b33-4b75-ba4b-48badb4092b9"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5413), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b912cbb-5c14-4c72-91a8-c1920b5923e1"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("4eb82f1e-1f6c-4da6-b7c4-95fea635fb62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5417), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ea329949-891a-4182-980f-ce154dc243b5"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("082368e6-7de5-4b5e-b17a-2d436820ebc0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5420), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9c2a69ec-abeb-4148-b26d-6cf0656b9bfc"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5424), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39a5facb-c52a-4cb0-b1e7-cd032dd93fa4"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("69a01b6b-6f20-41b1-aac8-e82a6c401252"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5428), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8e12ebb1-e495-452e-b4d4-cdd6b3140a42"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5432), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9464676f-3cfe-4874-bde5-cb9239f0bb12"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5436), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7a507844-e13a-4fbe-8a60-d7ec35f71328"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("286cfbe1-86ec-4c73-a3d4-0301aa48585f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5439), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("460267bf-a8b5-4d79-9cd0-ccd903a5a3e6"), null, null, null },
                    { new Guid("40a08814-f763-4eef-b4a6-306a0d7721fb"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5450), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b46f4c3e-ae94-4630-9ea6-a5d1ef2d5d38"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5580), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9be9a097-dd21-4823-9e2c-7419ec370b66"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5587), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6f18d800-c777-4f99-b3ad-7be34f2d540a"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5364), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f3bb8677-e252-40a0-b4bd-6e580cf8d3d6"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5612), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8b9e5340-3ac3-41ad-adb0-02e554dc1dc0"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5616), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ed954e68-1eda-42c5-a798-852a5ca39669"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5620), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f135dc51-2f72-491d-b1e5-fdfaefabf65c"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5624), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8c60de0-accb-45f9-a4a2-dadca11a9829"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("d714c5f0-dd97-426b-9e09-edcf2b743d73"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5627), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b807e877-c672-4145-8248-3f86920b94e0"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("286cfbe1-86ec-4c73-a3d4-0301aa48585f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5634), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("63f85689-bcb6-47ac-8c1e-617c3b764bd4"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("13a41d6d-2af1-4ef1-a28e-9c83be765596"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5638), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cbf50fa2-c5dc-46c5-898a-43f2110e9f44"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("f2f2f122-88bf-4a89-af7e-6827ac3f09b9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5642), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("181d5963-f6db-4019-9ddc-c559c17f3f20"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5645), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b2684ea0-d004-4fa7-b658-f8291d2232e1"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5650), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7eec6185-b373-4dc2-8fd8-87339f334088"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5653), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5326971b-393b-44de-9a5b-d89ab3398b97"), null, null, null },
                    { new Guid("b0837782-d54e-46ae-97a6-18fbc3c406d4"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5657), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("78b2f956-400b-4c23-9d46-ffa5c0e6b349"), null, null, null },
                    { new Guid("8427031b-832c-4278-a7e6-3bc12c7ba9e0"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5662), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d64076b7-d3b3-43df-aed9-d9c0768cc576"), null, null, null },
                    { new Guid("8427031b-832c-4278-a7e6-3bc12c7ba9e0"), new Guid("286cfbe1-86ec-4c73-a3d4-0301aa48585f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5669), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d8bedb97-48df-47cb-bd56-a77dfe0263b4"), null, null, null },
                    { new Guid("8427031b-832c-4278-a7e6-3bc12c7ba9e0"), new Guid("13a41d6d-2af1-4ef1-a28e-9c83be765596"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5672), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("22e0314c-1768-4245-9c4d-ceb07adc87fa"), null, null, null },
                    { new Guid("8427031b-832c-4278-a7e6-3bc12c7ba9e0"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5676), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fcf2c86a-1bae-43c7-a5c5-4abee57d4d3d"), null, null, null },
                    { new Guid("8427031b-832c-4278-a7e6-3bc12c7ba9e0"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5679), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("340487dd-94e0-472e-a12d-002c48e9da50"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5740), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f9cc73ce-fdd7-48e2-b96d-9210eba25b3c"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5736), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1b8129cf-1a71-40ba-94ba-6caeca361663"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5730), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("242199ca-de94-42fe-b720-0d97fc3c5fb3"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5726), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9ef791e4-35b8-4362-9363-60bb98df3274"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5594), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("114bc801-633c-4336-b521-7571951f6588"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5602), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4210c633-9a5c-44d1-bc9c-19e612c27727"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5606), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f12b8df1-2afc-42ad-bd2d-dee4fd5c48f2"), null, null, null },
                    { new Guid("9cae0d47-f4b9-41f8-9168-ac899b72a1dd"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5523), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("33ea316a-a6f4-4fc7-8463-eb5e3b594099"), null, null, null },
                    { new Guid("9cae0d47-f4b9-41f8-9168-ac899b72a1dd"), new Guid("4eb82f1e-1f6c-4da6-b7c4-95fea635fb62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5528), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5640daf9-1986-4c66-bdbd-3e4ae4d6cce5"), null, null, null },
                    { new Guid("9cae0d47-f4b9-41f8-9168-ac899b72a1dd"), new Guid("082368e6-7de5-4b5e-b17a-2d436820ebc0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5531), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b3c6bd9f-582d-4550-bf53-631dde73b38d"), null, null, null },
                    { new Guid("9cae0d47-f4b9-41f8-9168-ac899b72a1dd"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5535), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5bb492da-207a-411c-91f3-79a07083925e"), null, null, null },
                    { new Guid("9cae0d47-f4b9-41f8-9168-ac899b72a1dd"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5538), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d496b6e-d915-4f89-a674-438d54b2b9d2"), null, null, null },
                    { new Guid("31475526-9aaa-4acd-a764-014a99d644eb"), new Guid("d714c5f0-dd97-426b-9e09-edcf2b743d73"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5583), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b200b6d5-9119-43a9-98a8-7b9568f739aa"), null, null, null },
                    { new Guid("9cae0d47-f4b9-41f8-9168-ac899b72a1dd"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5543), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6807f291-a255-4041-8df8-330649d10c44"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5693), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fe85dae6-3cfa-4de1-a294-327dd33b425b"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5698), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3de905a8-b318-422d-bdf2-79d9aa0fc267"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5704), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2afe338c-2325-41cb-a94c-3131c06d5796"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5707), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("223c9bd5-ec41-412e-babd-77d1c4b1579a"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("d714c5f0-dd97-426b-9e09-edcf2b743d73"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5711), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b8f5c4bb-f1b2-4b64-adda-fc80a1628318"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("286cfbe1-86ec-4c73-a3d4-0301aa48585f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5715), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("df60aa94-f31f-47de-880b-2b4978647be2"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("13a41d6d-2af1-4ef1-a28e-9c83be765596"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5719), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ff4576b-a2ba-442c-8ac9-a14d50cd97d5"), null, null, null },
                    { new Guid("6f10346e-ec64-4b0e-8e02-bac11d5f3f5f"), new Guid("f2f2f122-88bf-4a89-af7e-6827ac3f09b9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5722), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("765d3a67-2659-4fdb-9f7d-f1963316ecfb"), null, null, null },
                    { new Guid("9cae0d47-f4b9-41f8-9168-ac899b72a1dd"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5546), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("92640a22-9eab-480f-bc92-c36b2ba29d96"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("f2f2f122-88bf-4a89-af7e-6827ac3f09b9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5361), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("791d71c2-005b-45ed-aea2-84e7a44fc635"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("286cfbe1-86ec-4c73-a3d4-0301aa48585f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5354), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ef40f765-eeb9-40e6-b7a5-9cabdd8a3464"), null, null, null },
                    { new Guid("8427031b-832c-4278-a7e6-3bc12c7ba9e0"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5684), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b390c13b-e7b6-4060-ae4b-4a7f74598046"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("f2f2f122-88bf-4a89-af7e-6827ac3f09b9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4817), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("54002d7c-2c8d-4e4c-baf2-7a5be8ab702f"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4823), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e7429409-bdde-44db-b99b-d1944c02481e"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("12fff1ea-6b85-4eab-94ec-261085c07b00"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4827), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("886acc31-2aee-47fe-856a-831d05855dd3"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("1b510b70-3585-422c-a0ce-0f511fa28549"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4830), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6df3a574-2bff-4bd8-981f-91b92d9669ad"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4834), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ddf78c06-9f9f-46b3-b2ce-505ce15e4881"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("2007b34d-2b94-4def-b11c-efa6d1865af4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4837), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("98fb81cb-2085-4d5b-8781-d659917d0691"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("f6ca4697-c361-491e-989d-5410ebee6c93"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4841), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09c738ef-ee27-4b73-8e4d-2b2ee8d7a02d"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4844), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9d4dbfea-5ee0-4c39-ac2d-681ccac97540"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("3a33128b-1056-49e9-949d-a21b78683344"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4848), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5c8f14bd-2aae-4fee-8e0a-e14a8eaf0f60"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("fd31f590-75a9-475f-b45a-4445d40ebbf5"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4854), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bc1dde61-5394-4bca-8172-028bf18493bd"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("820dcb0c-fcfd-47a1-baab-9820cb0c1986"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5077), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dafe37d4-e92b-4a1a-9139-1f6c2cacdc41"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("1f8d9528-c774-4807-a319-5af593c931b8"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5084), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f371fdeb-57ad-41a2-9c20-2b6b03c70993"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("63ccce46-4f95-4660-a6e6-f069c68ad81d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5088), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("57619b94-47ef-4cd7-b42d-26150024ac2a"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("17798d74-b785-4f08-988f-c09a7f2d9ed4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5091), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("221c31c5-7bea-485a-9e30-efa89145d1b3"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("fb452418-027c-4db4-871c-c6ce93ffed44"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5094), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("62bc3d95-7686-4a29-b6bf-593529ca5f59"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("69ac37ce-f332-47ba-8307-70914ea4681b"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5099), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bc49b240-e8df-427d-9720-fd4b56d4c3b5"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("e854d3be-488c-4842-b469-7c43ad70ba29"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5102), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2c4fad90-8744-4a56-9f1d-874ebf1f0211"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("13a41d6d-2af1-4ef1-a28e-9c83be765596"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4813), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ea04b158-3569-492a-a0ad-77a4ef5b511b"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5108), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("38056449-fa93-43c1-b837-385bde3a20ce"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("286cfbe1-86ec-4c73-a3d4-0301aa48585f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4810), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80dc942c-c7f4-4201-a28d-23e225a9719a"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4802), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d13aad0-5fd3-4976-8cdd-49579ae92341"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("820dcb0c-fcfd-47a1-baab-9820cb0c1986"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4631), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5476e394-ef0f-4efc-8f5a-6ecb5d314f26"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("1f8d9528-c774-4807-a319-5af593c931b8"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4721), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0471e9af-2ca1-4d75-8c0e-bf4fbb402320"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("63ccce46-4f95-4660-a6e6-f069c68ad81d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4727), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0851297b-078f-4934-92de-79dba90fe3b2"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("17798d74-b785-4f08-988f-c09a7f2d9ed4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4732), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5065261c-c0ac-457d-9c4d-f57120554458"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("fb452418-027c-4db4-871c-c6ce93ffed44"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4736), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a87bd728-7c81-40e9-a715-9de6aac534dd"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("69ac37ce-f332-47ba-8307-70914ea4681b"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4744), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("328cda55-bb03-4a9c-a552-e64f9adbe303"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("e854d3be-488c-4842-b469-7c43ad70ba29"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4756), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d7570877-65d5-452f-a1a1-2db54b49581f"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4760), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("95f024b3-3e9f-4709-bfe1-5d2856539ef5"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4763), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80440d26-b27b-48de-bdbc-38bc2626513e"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("4c37fee7-55e4-488a-a361-7d879f4c1fe5"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4769), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d159f55-a892-451a-9326-b046704e8e1d"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("4eb82f1e-1f6c-4da6-b7c4-95fea635fb62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4773), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("31f6dbb7-ef82-483c-b1f4-2d7948019f40"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("082368e6-7de5-4b5e-b17a-2d436820ebc0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4776), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ca6aba05-1ea4-4af9-b80e-454be2a4ecd4"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("eb3454fc-4fb3-4aba-a3e8-86484620692a"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4780), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1058f70-3241-49d0-9a5b-93d4cc6a1008"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4784), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a4253803-7b73-4128-8d74-8a8b3a984fc2"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("69a01b6b-6f20-41b1-aac8-e82a6c401252"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4790), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("238e7239-4817-432a-af12-86e343e5c429"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("98583622-bccc-4401-bfb1-eff30a46370f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4794), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8531fa48-0bce-4195-af7f-d081f21af223"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4798), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bedead8c-74ba-47b2-ac1a-c30967ce1a9e"), null, null, null },
                    { new Guid("302740a4-4ca6-4d95-a0c1-9305e31205b4"), new Guid("d714c5f0-dd97-426b-9e09-edcf2b743d73"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(4806), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09cbbeeb-75e7-4c1f-a348-98f1701ceea5"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5117), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1a9e8847-bd71-4c40-8afd-69ab4c90436f"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("4c37fee7-55e4-488a-a361-7d879f4c1fe5"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5121), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6bb82e02-f5dc-42f3-b2ea-4377baa754b0"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("4eb82f1e-1f6c-4da6-b7c4-95fea635fb62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5125), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2571533d-cd64-4bf9-8a1a-328a55b0203f"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("63ccce46-4f95-4660-a6e6-f069c68ad81d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5279), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("90add9cc-b0b1-4425-a6be-3c5827ebab26"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("17798d74-b785-4f08-988f-c09a7f2d9ed4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5283), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ae1a814f-94d1-4558-ba64-01d1acf450cc"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("fb452418-027c-4db4-871c-c6ce93ffed44"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5287), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b8e5c20b-b7c1-4a16-9ba0-ca6f59782f91"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("69ac37ce-f332-47ba-8307-70914ea4681b"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5291), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("753fc417-30bf-4816-a31f-d420b49eb12f"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("e854d3be-488c-4842-b469-7c43ad70ba29"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5295), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e7e305a3-d249-4225-bca6-32a7efc536cc"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("4862a099-9a09-4e86-ac4a-e17f981b000d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5299), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9e6e7215-0db7-4762-8d2f-58338927177d"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("9ec09b07-20df-423c-b3e7-db4da861470d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5305), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("629dc63d-2cb1-4bc2-8f06-d44e6742b0dd"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("4c37fee7-55e4-488a-a361-7d879f4c1fe5"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5309), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09de035e-4f1e-479d-8084-aaa5a65bfe21"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("4eb82f1e-1f6c-4da6-b7c4-95fea635fb62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5313), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("51d2e91e-ff63-4b41-9ff3-30ccdee29eff"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("082368e6-7de5-4b5e-b17a-2d436820ebc0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5316), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ee495d7e-ca40-4dc8-bc2f-80972dcc4c28"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("eb3454fc-4fb3-4aba-a3e8-86484620692a"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5325), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("692ad747-a5b9-47ca-b2a9-9d6112e3bb9e"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5329), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("16fe723c-3126-45ad-96a9-f3f4cef2912e"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("69a01b6b-6f20-41b1-aac8-e82a6c401252"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5332), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d04ee518-8f6b-4096-afe0-b2a0d81ff5eb"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("98583622-bccc-4401-bfb1-eff30a46370f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5335), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f3ad77dd-7357-4cc2-9228-d3fd0de40ea0"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5342), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cc6aa0ae-29cf-43e9-a462-c8a0b2f8d8dd"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5346), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("278bb365-ac1a-484f-b4d1-84df127e8cb6"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("d714c5f0-dd97-426b-9e09-edcf2b743d73"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5350), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fe9c5cc6-83a2-428a-b60d-dbe910d7062a"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("1f8d9528-c774-4807-a319-5af593c931b8"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5276), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8d85af3d-6a5f-4326-8e07-e9f87ac940f0"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("820dcb0c-fcfd-47a1-baab-9820cb0c1986"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5270), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0ee3bce0-ce05-4748-adef-bb066aa1fc62"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("fd31f590-75a9-475f-b45a-4445d40ebbf5"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5195), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f9e1d5d7-7f37-4507-b01a-c1400ad28e6c"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("3a33128b-1056-49e9-949d-a21b78683344"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5192), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fc6fa206-2392-4936-93b2-8d0e8177e6c7"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("082368e6-7de5-4b5e-b17a-2d436820ebc0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5128), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5d7f0065-0fb8-4e22-8a6b-70d32c7db67a"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("eb3454fc-4fb3-4aba-a3e8-86484620692a"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5131), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c379a418-092e-49a1-b1c4-740bd66a0c84"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("b84ee23d-be18-42b2-8c70-347d1212caf9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5134), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("98d25b1c-c36a-4c94-964b-940a0ad61d81"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("69a01b6b-6f20-41b1-aac8-e82a6c401252"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5138), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e81bb498-d2b2-4e05-9097-4395c806bd44"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("98583622-bccc-4401-bfb1-eff30a46370f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5143), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4d3c4d92-83ed-44d4-bf9b-6f7653b755b4"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("b3575e91-d545-434e-90f0-e9a1a100b043"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5147), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9c13fc13-7cdf-4ea0-8c9d-c33ffb5cd49e"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("e812d096-b01c-4ce6-bb75-9d24262dd219"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5151), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7241f229-1ca0-446e-b126-a302530bd0b4"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("d714c5f0-dd97-426b-9e09-edcf2b743d73"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5154), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7b23550f-c054-4da8-8918-7e4e83ecc960"), null, null, null },
                    { new Guid("c7a69645-0ea4-46fa-a2a5-8281b7335ebe"), new Guid("13a41d6d-2af1-4ef1-a28e-9c83be765596"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5357), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b5a1cc46-d05f-4641-8e24-8fcc246525d4"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("286cfbe1-86ec-4c73-a3d4-0301aa48585f"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5157), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("144895be-a5ba-4539-8bc4-45c980cf0309"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("f2f2f122-88bf-4a89-af7e-6827ac3f09b9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5164), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("75a33d70-84f8-4a87-9e73-4b7a8c6bc29a"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("93566153-b9e7-443d-82db-db57281983db"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5167), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("639f4457-ebd5-42e3-b26e-52e256afda07"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("12fff1ea-6b85-4eab-94ec-261085c07b00"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5173), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2ffcecb2-b130-49d0-a689-0671557f0b07"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("1b510b70-3585-422c-a0ce-0f511fa28549"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5176), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fd9e2483-5785-45fb-95b2-ebe545cc994d"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("0c16efea-60fc-4502-9f1d-78fa899fde2c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5179), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6e16a568-d6a0-4794-92bf-93cc6217b4d1"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("2007b34d-2b94-4def-b11c-efa6d1865af4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5182), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("439573d3-76f9-4fda-b959-4d369d4db67b"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("f6ca4697-c361-491e-989d-5410ebee6c93"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5186), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4ebcf8b1-3868-4d54-903d-2fb79d36a460"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5189), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ba2a8061-026b-46d8-8638-74318f5bae80"), null, null, null },
                    { new Guid("020e6a1a-4cef-4c68-b62c-833192e6dbc6"), new Guid("13a41d6d-2af1-4ef1-a28e-9c83be765596"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5160), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1507bb30-b3b2-4a53-a66d-fd0d6f6d7483"), null, null, null },
                    { new Guid("8427031b-832c-4278-a7e6-3bc12c7ba9e0"), new Guid("0a4d59b4-0acc-47ed-b336-44024e21bdab"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 3, 9, 38, 478, DateTimeKind.Unspecified).AddTicks(5687), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7cb63d0e-a232-45ca-abaa-f84fe1147ee4"), null, null, null }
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
