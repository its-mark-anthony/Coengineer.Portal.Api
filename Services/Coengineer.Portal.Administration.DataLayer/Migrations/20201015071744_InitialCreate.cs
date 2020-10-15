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
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(7039), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(7098), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "CreatorId", "Description", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("1f6632b7-3d47-4d80-b3f6-a6f28a8f823c"), 27, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8238), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Positions", "PositionManage", null, null, null },
                    { new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), 25, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8234), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Positions", "PositionView", null, null, null },
                    { new Guid("42eebe8e-d82d-4421-a1f5-a9bea88f7729"), 26, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8228), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Positions", "PositionEdit", null, null, null },
                    { new Guid("b1195bb0-b0e4-4475-bfa6-72c5120498c0"), 24, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8224), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Departments", "DepartmentManage", null, null, null },
                    { new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), 22, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8221), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Departments", "DepartmentView", null, null, null },
                    { new Guid("6027b42e-e46e-4352-9bb7-8f3e2d5bed3d"), 23, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8217), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Departments", "DepartmentEdit", null, null, null },
                    { new Guid("725d37cd-ce75-4c34-94b4-e357482aa0ae"), 21, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8213), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("6674babc-bce4-4d6b-9074-8d521afdcb7d"), 20, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8197), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("9620f3f7-e55b-49e5-92c7-8b63bf598545"), 15, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8193), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), 13, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8187), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), 14, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8184), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("1d94eff6-ba5d-485e-b3d5-98c0b9ed65f8"), 12, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8180), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), 10, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8176), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), 19, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8209), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("e63d67be-1747-4e7e-ab2c-3ad87c2f4d75"), 9, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8168), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("ce07adce-d0cb-42e0-8b2f-bf3072717196"), 7, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8165), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("ff251e59-5db4-464e-acd5-78f76526e58a"), 8, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8161), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("fc49fe01-d453-422c-ae0d-e98044bffcf3"), 18, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8154), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("bc641d69-ef42-4a49-a641-d56f259b2924"), 16, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8150), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("1909443c-48dc-479f-ac49-8896884541ce"), 17, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8147), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("0b1781e6-ca09-43c3-9dc9-957fa79d0116"), 3, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8142), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("e43bb099-e750-407e-a4b5-739e856145e8"), 2, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8139), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("2f8473c2-a971-459e-b694-4ff3b24c4fdc"), 1, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8135), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("ae065eba-8bfc-4306-a9a2-a4f36a758895"), 6, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8131), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), 5, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8125), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), 4, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8045), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view its own user profile", "UserView", null, null, null },
                    { new Guid("59bd26a6-f1a3-472f-9605-2777780107c2"), 11, null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 590, DateTimeKind.Unspecified).AddTicks(8172), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Name", "Type", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("63c35095-d7c7-40d6-a665-a9a0c6ec07fa"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(922), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("7924115a-3b0f-4f25-b0b1-dbe3fcf1b3e6"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(918), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("5593f13d-ec2a-4f54-b0f3-971634c17ac3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 582, DateTimeKind.Unspecified).AddTicks(6675), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("7405cba3-1ee2-4e91-ae67-8764ff00da8f"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(881), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Description", "IsSystemAdmin", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7437), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7325), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7391), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("dbddd85f-1743-4414-a107-04dc92b36d46"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7395), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7399), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7402), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7404), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7420), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("e28c624a-3d31-4e8c-8828-c8484dd5da71"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7432), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7435), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("35c5ba3b-febe-49bb-b73e-ed96a7970085"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 593, DateTimeKind.Unspecified).AddTicks(7440), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "CompanyPositions",
                columns: new[] { "CompanyId", "PositionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("5593f13d-ec2a-4f54-b0f3-971634c17ac3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(8612), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5adc93a0-c9f6-4b1f-b45e-00159d0eb6c3"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("7405cba3-1ee2-4e91-ae67-8764ff00da8f"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(8722), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4f5d6214-d4b5-4f35-ac49-7f23ad19ab6b"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("7924115a-3b0f-4f25-b0b1-dbe3fcf1b3e6"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(8730), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("359e9741-86b4-404f-9087-29166f65d389"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("63c35095-d7c7-40d6-a665-a9a0c6ec07fa"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 587, DateTimeKind.Unspecified).AddTicks(8734), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9e8026e2-39f1-41de-8898-0582df2529f1"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8189), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2e6c4591-0489-4bb9-8d5c-a3b86eca25db"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8192), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("76923daa-dd4c-4895-af13-5c59e1810c48"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("9620f3f7-e55b-49e5-92c7-8b63bf598545"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8194), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4f9eb27c-c102-4ed2-a5d8-d58c74f96007"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8197), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("70651cbe-fb67-44e0-8934-b48b5ccfb409"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8201), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ae811f30-4304-4b5c-8a86-c65ffff7ac92"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8204), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("555e11d5-41a8-4f92-bf29-b277bc15207b"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8207), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8675704a-7565-4eab-9cd2-ab2433ddbffe"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8245), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("81b8e0e4-bbc0-4620-8240-9e7eac60a68e"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("e63d67be-1747-4e7e-ab2c-3ad87c2f4d75"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8183), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8e49a1e5-c7b4-4a4c-8919-dfa5bf471022"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("ce07adce-d0cb-42e0-8b2f-bf3072717196"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8250), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b78e0124-f986-4fb1-ad65-bdd7043d7257"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("ff251e59-5db4-464e-acd5-78f76526e58a"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8253), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6ff441cc-6347-4740-9d54-f17389ecd5c1"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("e63d67be-1747-4e7e-ab2c-3ad87c2f4d75"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8255), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8d59aee6-44e0-4c7c-9200-2df4cade2718"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8259), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2a919a50-cb97-48ef-9ac0-0aef31ac975a"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8262), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("543be933-89bc-41bb-920c-eb223ebc5f60"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("9620f3f7-e55b-49e5-92c7-8b63bf598545"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8265), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("481bbb60-bdf5-486e-92f7-67c7bdf89474"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8241), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("90311cb9-d580-45e6-b5ae-de2e523bb049"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("ff251e59-5db4-464e-acd5-78f76526e58a"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8180), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09bb5c94-7b6c-4ab2-a37e-4ca7de51f579"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8174), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c91f76b5-0f35-42c6-ad0e-83e95f909302"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8268), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("af376720-0a5e-40bf-94b9-e8eaacd7273c"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("42eebe8e-d82d-4421-a1f5-a9bea88f7729"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8111), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("04e04ac2-970c-4dc3-92e3-553949ab57f7"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("1f6632b7-3d47-4d80-b3f6-a6f28a8f823c"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8114), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("41bf2148-a8d4-4118-b066-5eb469f3c8e4"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8124), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a728f620-a195-422f-b1bb-6c351f2dfb31"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8128), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("35550bc4-5612-4139-8acb-316bd28386a5"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("ce07adce-d0cb-42e0-8b2f-bf3072717196"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8133), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39c96579-c2dd-4873-ba26-da370b128d09"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("ff251e59-5db4-464e-acd5-78f76526e58a"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8136), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("64b90037-9e46-461c-bc1d-74a083fd9785"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8139), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8f2e28e-4679-4d46-b38a-16b059ce20b8"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("ce07adce-d0cb-42e0-8b2f-bf3072717196"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8177), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("212701f6-e93d-4ea9-b413-ff1492a4a00a"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("59bd26a6-f1a3-472f-9605-2777780107c2"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8143), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5936fa1b-7a56-4a5a-8fe4-1bbc823e1532"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8148), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ba0ab93-bed2-4f67-8bec-6fe3f9792aa8"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("bc641d69-ef42-4a49-a641-d56f259b2924"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8151), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("98dd927c-a7e0-4e8d-985b-4632c4c19f69"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("1909443c-48dc-479f-ac49-8896884541ce"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8155), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d73fc69f-f8f5-4125-9904-eb80d7c258f4"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8159), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8eef5e07-6e2b-4582-b6fb-1102f2807254"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8162), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0a694add-4010-441e-93a3-04b3c386a5aa"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8165), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ddc8aa4-497f-4519-8f62-419237efd763"), null, null, null },
                    { new Guid("57e6f17e-c5de-4f26-9540-55f4deb3271c"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8170), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f620cb16-8abc-4a41-b827-2325bc4224bb"), null, null, null },
                    { new Guid("bb5fb755-4717-4455-9c4e-a10900c1b984"), new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8145), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2ebde7ec-8d3f-4801-8036-ef318e1dce2d"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8271), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c0fd543e-2d5f-402e-809c-598fa75e9988"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8279), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("36270507-cd3b-4735-849a-5df2821b13cd"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8108), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("472611f6-8fa5-4f02-acdd-b4f7bc1f99ba"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8288), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1a042c20-63ec-4220-a8fb-89b212a39947"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8290), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3c30fad6-11f1-4646-9479-c27a8b3d43a3"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8293), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6da0e4b5-4699-4585-b64c-f714fbcb98ac"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("9620f3f7-e55b-49e5-92c7-8b63bf598545"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8296), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("83bcbea6-810c-4108-9c00-eef32f69e9f1"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("bc641d69-ef42-4a49-a641-d56f259b2924"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8300), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c8ddaac2-0636-40b6-9a50-d60e052e93c3"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("1909443c-48dc-479f-ac49-8896884541ce"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8305), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("86816566-3ef3-4315-868c-db5fa494f116"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("fc49fe01-d453-422c-ae0d-e98044bffcf3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8308), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("709a968f-5254-4cb0-9341-fcd815a026b9"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8284), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("abb81a9f-3520-4e53-bd0c-8aa51f72abd9"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8310), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f566d921-c3a1-49cb-8113-4d6b94fb170e"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8317), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("791593b9-1783-4e60-9db6-4378862ccc01"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8319), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("899d2210-d352-4425-b5f5-f5bf766ce636"), null, null, null },
                    { new Guid("35c5ba3b-febe-49bb-b73e-ed96a7970085"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8324), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7042da32-6586-4241-8391-477e7a5057c1"), null, null, null },
                    { new Guid("35c5ba3b-febe-49bb-b73e-ed96a7970085"), new Guid("bc641d69-ef42-4a49-a641-d56f259b2924"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8328), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6075029e-38e0-4009-9426-005b98740b1c"), null, null, null },
                    { new Guid("35c5ba3b-febe-49bb-b73e-ed96a7970085"), new Guid("1909443c-48dc-479f-ac49-8896884541ce"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8333), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6487bedd-2c1a-4544-9581-b34337abbd6f"), null, null, null },
                    { new Guid("35c5ba3b-febe-49bb-b73e-ed96a7970085"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8336), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("548ee957-1f3e-43f3-8b89-37957c7d8c07"), null, null, null },
                    { new Guid("35c5ba3b-febe-49bb-b73e-ed96a7970085"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8338), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7f5ab597-0ac2-4358-8afa-15386d01e80f"), null, null, null },
                    { new Guid("acb85953-43f5-4f5b-9bf3-fab4c2d262d2"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8314), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2213d59d-8919-4f2d-84f1-ca6069cf8eb5"), null, null, null },
                    { new Guid("e850fd95-7a46-4463-89e4-0bfab0959aa0"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8276), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80f1ccbf-0dde-4620-ac35-cb60b2783b2f"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8392), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15027eb1-9bb7-4e24-b1ca-a22c866ffe05"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8384), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("96b87762-76fe-4549-8e73-a6b00b8e386a"), null, null, null },
                    { new Guid("e28c624a-3d31-4e8c-8828-c8484dd5da71"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8212), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e3c5b3b3-8cc4-47a2-ac70-c1cc8b9edbe7"), null, null, null },
                    { new Guid("e28c624a-3d31-4e8c-8828-c8484dd5da71"), new Guid("ce07adce-d0cb-42e0-8b2f-bf3072717196"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8217), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fb17b9f6-7716-4c2f-9f10-6bd2f8901aa7"), null, null, null },
                    { new Guid("e28c624a-3d31-4e8c-8828-c8484dd5da71"), new Guid("ff251e59-5db4-464e-acd5-78f76526e58a"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8220), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d9a6d4c-1f41-4c79-a01b-f1f5de3fc175"), null, null, null },
                    { new Guid("e28c624a-3d31-4e8c-8828-c8484dd5da71"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8223), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e87e292f-f506-45f2-b543-be1b3c64d2c5"), null, null, null },
                    { new Guid("e28c624a-3d31-4e8c-8828-c8484dd5da71"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8225), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e1b16994-53e2-4f8c-9ec3-08b8387914c4"), null, null, null },
                    { new Guid("e28c624a-3d31-4e8c-8828-c8484dd5da71"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8229), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9208d26c-b6d3-4d0f-ae37-8ce2f7dc3b53"), null, null, null },
                    { new Guid("e28c624a-3d31-4e8c-8828-c8484dd5da71"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8232), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("acfa17bc-229f-4f6a-bfe3-94bf5e14b69a"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8387), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("719f37e5-14e9-4671-ac52-b46e6b9acb36"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8350), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("365faa5f-cdf7-4203-b713-ce440258c5c7"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8360), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9770f397-eadb-417f-b4ec-aca0ad26682f"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8365), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("44a2da64-9b59-44fc-99ba-8e788e9e5dc3"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("9620f3f7-e55b-49e5-92c7-8b63bf598545"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8368), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b85c3347-0ca1-46ce-a2dd-d6aac385eb82"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("bc641d69-ef42-4a49-a641-d56f259b2924"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8372), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("34577c03-1895-4426-bb65-63fed072ade0"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("1909443c-48dc-479f-ac49-8896884541ce"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8375), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("22852de4-fbec-4f59-a4e8-f26a249201f3"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("fc49fe01-d453-422c-ae0d-e98044bffcf3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8377), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bf04f8e1-c1f6-4508-8205-1d2ee642f126"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8380), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b44c4937-8e7d-4e48-9591-c81c4382c26d"), null, null, null },
                    { new Guid("0b598882-36ac-4449-add4-f5c660b7b182"), new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8357), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bfdeb1f5-1c49-4fdf-9cb7-ac7b9230e107"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("b1195bb0-b0e4-4475-bfa6-72c5120498c0"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8105), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("94616be2-f18a-41be-98cb-fbb62da08c10"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8099), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("89ff4d19-bb64-4a8d-9010-f149d5f5e499"), null, null, null },
                    { new Guid("35c5ba3b-febe-49bb-b73e-ed96a7970085"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8342), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("677c2376-275d-4fe7-b558-df199e4c5a85"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("725d37cd-ce75-4c34-94b4-e357482aa0ae"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7729), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e62fe7e9-265e-4071-8ce7-259215306147"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7732), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ce8516d-a78b-43d8-9274-61b3b136ed12"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("6027b42e-e46e-4352-9bb7-8f3e2d5bed3d"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7735), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cd190514-7f3c-40b5-886c-10ac961cf865"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("b1195bb0-b0e4-4475-bfa6-72c5120498c0"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7738), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e359d715-59c4-44a4-9d26-9258cc474ae1"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7740), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("94010477-d27e-416c-9d91-9c4c29b6c00d"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("42eebe8e-d82d-4421-a1f5-a9bea88f7729"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7743), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("53c81755-bf25-47d3-b4e4-f241448c686e"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("1f6632b7-3d47-4d80-b3f6-a6f28a8f823c"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7746), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("07a0f89c-d199-44c9-91ca-f62ebdc77403"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("2f8473c2-a971-459e-b694-4ff3b24c4fdc"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7931), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aef178f1-30a7-4e5b-8a15-0a7f18aee4c4"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("e43bb099-e750-407e-a4b5-739e856145e8"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7937), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f12b5c75-9818-447c-8523-cd52778af1d8"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("0b1781e6-ca09-43c3-9dc9-957fa79d0116"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7940), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("61fedf9e-f3d5-432f-8090-4996a34b66dc"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7943), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bbddfec8-fe4f-47b8-9b99-4420022a26c8"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7945), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e9b7cd9b-20a9-499c-8e4e-fe251adb1e10"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("ae065eba-8bfc-4306-a9a2-a4f36a758895"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7949), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0fe62ea0-8048-4d36-a5d7-f3364738278c"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("ce07adce-d0cb-42e0-8b2f-bf3072717196"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7952), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4387e72b-504a-46f4-9f6b-0a3911595f2d"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("ff251e59-5db4-464e-acd5-78f76526e58a"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7955), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3ea815a4-e886-4154-8418-d53b59e9e58b"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("6674babc-bce4-4d6b-9074-8d521afdcb7d"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7726), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f270b7b8-7867-4d56-9df2-26012abd16aa"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7721), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3c64fff1-7ca6-41d3-b974-9e05d224dd71"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("fc49fe01-d453-422c-ae0d-e98044bffcf3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7718), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("190af977-b80f-4e15-b5d0-02ab27c40921"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("1909443c-48dc-479f-ac49-8896884541ce"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7714), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f32bfb2e-5fdb-4412-95e3-97977c82e65a"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("2f8473c2-a971-459e-b694-4ff3b24c4fdc"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7578), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("88286211-de84-4634-8d01-3fed1c4ef1ff"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("e43bb099-e750-407e-a4b5-739e856145e8"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7645), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8a065d8e-9893-45ad-8ac2-f4e57bdd0c14"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("0b1781e6-ca09-43c3-9dc9-957fa79d0116"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7650), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("68dc7a23-b18b-4d05-a7db-932d78011616"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7661), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("559b17da-b9a5-4e2b-864c-caafc4b98fc5"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7664), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e607c812-28f2-4dcb-a7d8-0c769610e4c9"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("ae065eba-8bfc-4306-a9a2-a4f36a758895"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7670), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("54d2b8f7-0d03-4bf8-b966-8447c7a1dccf"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("ce07adce-d0cb-42e0-8b2f-bf3072717196"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7673), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ab42d2ed-f74e-4b20-8996-058872169c4f"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("e63d67be-1747-4e7e-ab2c-3ad87c2f4d75"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7960), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eb0e8f5d-c200-4629-9862-7ff48b0be706"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("ff251e59-5db4-464e-acd5-78f76526e58a"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7676), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("499a0524-b4b6-4bb1-a995-6b211e7a346a"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7683), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("682af752-f123-4958-a294-1c5be1b1ecce"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("59bd26a6-f1a3-472f-9605-2777780107c2"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7687), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("32f762ba-96d9-495b-bfff-e42847259a41"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("1d94eff6-ba5d-485e-b3d5-98c0b9ed65f8"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7692), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bb310c31-5e95-4ebb-8a99-12fe51e7fbca"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7702), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4bb41a46-1270-4628-900c-63740a41bef1"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7705), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e4a8c1c2-1a79-49cb-b837-2e4548c39171"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("9620f3f7-e55b-49e5-92c7-8b63bf598545"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7708), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5dbb8c5f-5c15-489e-a537-b5b27fb4a3e4"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("bc641d69-ef42-4a49-a641-d56f259b2924"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7711), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1574bae-e365-4d7b-a40c-d5f222875dd6"), null, null, null },
                    { new Guid("af92a44b-7069-4d8a-bb76-9b69738e2440"), new Guid("e63d67be-1747-4e7e-ab2c-3ad87c2f4d75"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7679), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("963982c1-ded8-42f5-b281-4cafca379eae"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7964), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d9649a09-6d17-4ae6-bbd3-6943227dc90a"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("59bd26a6-f1a3-472f-9605-2777780107c2"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7967), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bf028dde-5277-4a7a-98e3-fdaaa07b7c25"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("1d94eff6-ba5d-485e-b3d5-98c0b9ed65f8"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7969), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("12bd665f-6b55-409a-a0a2-ae09a369f421"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("ae065eba-8bfc-4306-a9a2-a4f36a758895"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8048), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1201988c-f742-4532-9697-6e79c48dd30a"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("ce07adce-d0cb-42e0-8b2f-bf3072717196"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8051), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a80ab3a8-cdfc-45aa-bafd-680df6155057"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("ff251e59-5db4-464e-acd5-78f76526e58a"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8054), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("df58a052-0999-41b9-a429-633e5b7b26a1"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("e63d67be-1747-4e7e-ab2c-3ad87c2f4d75"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8057), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f21ce5ff-3295-485e-8448-d02c8478750a"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("fe728b07-0a96-4764-84bd-d6c01f2f6a48"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8061), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2bd456e4-16af-4487-bc7a-f1df39c93baf"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("59bd26a6-f1a3-472f-9605-2777780107c2"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8064), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5c88da31-7373-46d5-81ce-16435dfb16de"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("1d94eff6-ba5d-485e-b3d5-98c0b9ed65f8"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8067), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bdc56976-3d0d-4740-86a4-61f0ddb5da6a"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("d0223bd3-d03a-4fb6-8b71-573365066c96"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8043), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dbd30dd4-7c26-4906-ad3a-a0a9e47789da"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8070), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b3604d1-7d1a-484d-98c4-24f77e77cfc7"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("9620f3f7-e55b-49e5-92c7-8b63bf598545"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8077), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f36e8384-3bab-410d-9dc6-a6d602d5e0b8"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("bc641d69-ef42-4a49-a641-d56f259b2924"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8080), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ead054f-faeb-4c52-b295-d079d5eefb88"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("1909443c-48dc-479f-ac49-8896884541ce"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8083), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d7d7a30f-5892-4e76-8f23-77376ea34b2f"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("fc49fe01-d453-422c-ae0d-e98044bffcf3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8086), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d84f8d9e-b61b-4b4e-a753-bbbbdf745a1f"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8089), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8b8f51f1-6830-4401-833b-49634acc9d94"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("6674babc-bce4-4d6b-9074-8d521afdcb7d"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8092), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0b5b7c28-c1d0-4dae-aebb-a34caa0ef363"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("725d37cd-ce75-4c34-94b4-e357482aa0ae"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8095), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("68b0d5df-35d1-43d2-9fd5-98726419d151"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8074), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e2090ae9-e491-4ed6-9c0d-ce5f9e828a41"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("6027b42e-e46e-4352-9bb7-8f3e2d5bed3d"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8102), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b297dc2-f5f5-4922-a7ef-e5863f5e6b73"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("d99ea909-b2e1-4392-9ca2-c2a98e11d863"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8040), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6f9035c6-e1c8-45a7-8d04-38af68524fb1"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("e43bb099-e750-407e-a4b5-739e856145e8"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8034), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1b1b691a-89ad-47f7-8ae9-c6488df1d46c"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("634da9f5-753d-4245-bd28-8b0cbe46a692"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7972), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b74ac901-53f3-4d10-b8c2-494fe0431e0b"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("2f2ef470-9be2-441b-ad91-a9a68971f43b"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7975), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("df4091ca-8806-4c92-9dfb-5dff135cfa02"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("9620f3f7-e55b-49e5-92c7-8b63bf598545"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7978), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5b3e3ca0-c060-4811-bf01-37c21d717730"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("bc641d69-ef42-4a49-a641-d56f259b2924"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7980), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("650dbd0a-1a43-4507-9b92-19dde7fb9eb2"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("1909443c-48dc-479f-ac49-8896884541ce"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7985), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("01d2c1ce-4f49-475f-8174-51c8160db23a"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("fc49fe01-d453-422c-ae0d-e98044bffcf3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7989), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eb898af3-f9a4-4c45-98b9-730559742b5b"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("43669c66-6e03-43dd-a68f-5fc1202fe8e3"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7992), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0182fa95-e0ff-48ee-9d6f-e8cc4f13e770"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("0b1781e6-ca09-43c3-9dc9-957fa79d0116"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8037), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b803a38-3c34-4c2f-83db-8fbbf8df22e2"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("6674babc-bce4-4d6b-9074-8d521afdcb7d"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(7994), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d8c48a85-05ee-4f0c-9c7c-1475b3156d2c"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("5a08171a-7eb5-4f3c-9904-bae055a64142"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8005), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("914158fe-b0dc-46ae-9fea-54b290c89eb6"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("6027b42e-e46e-4352-9bb7-8f3e2d5bed3d"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8008), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("50c191bf-60a7-4e56-b07c-2f369228bc29"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("b1195bb0-b0e4-4475-bfa6-72c5120498c0"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8011), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2869ad61-3215-49b9-88bb-cc519a9f2785"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8016), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5c0a724e-bdd1-4cdc-924b-ba760d3501be"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("42eebe8e-d82d-4421-a1f5-a9bea88f7729"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8019), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1eec243-4b0d-484e-901d-e43a9f32893c"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("1f6632b7-3d47-4d80-b3f6-a6f28a8f823c"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8022), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66e16e8c-d248-4bda-9735-ebb334d5609c"), null, null, null },
                    { new Guid("a09a5e8d-93c2-4e09-883c-f3bb38ae0557"), new Guid("2f8473c2-a971-459e-b694-4ff3b24c4fdc"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8030), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fa9b96f6-5bfd-4a9f-bf76-f7f1977beeb4"), null, null, null },
                    { new Guid("c59a3eab-09bc-44d2-8a7f-830ecd68cdb0"), new Guid("725d37cd-ce75-4c34-94b4-e357482aa0ae"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8002), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b68bd9ab-cf6f-4cd6-b3c6-da057bd97966"), null, null, null },
                    { new Guid("35c5ba3b-febe-49bb-b73e-ed96a7970085"), new Guid("570fa628-6d41-4d8d-9e69-53fd6637df78"), null, new DateTimeOffset(new DateTime(2020, 10, 15, 7, 17, 43, 594, DateTimeKind.Unspecified).AddTicks(8345), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("70a4fb26-4028-4f2e-ae93-bc918cef4a40"), null, null, null }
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
