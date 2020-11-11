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
                    Name = table.Column<string>(nullable: true),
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
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 554, DateTimeKind.Unspecified).AddTicks(1069), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 554, DateTimeKind.Unspecified).AddTicks(1145), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "CreatorId", "Description", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("e2218e7d-230b-43b6-b742-55c271c7b493"), 1, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 556, DateTimeKind.Unspecified).AddTicks(1435), new TimeSpan(0, 0, 0, 0, 0)), null, "This is the module for administrative related functions and services", "Administration", null, null, null },
                    { new Guid("635fccb7-ceaa-4073-be44-fabf4f34be4b"), 2, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 556, DateTimeKind.Unspecified).AddTicks(1753), new TimeSpan(0, 0, 0, 0, 0)), null, "This is the module for project related functions and services", "Project", null, null, null },
                    { new Guid("13bab239-8de0-4485-80ae-81b1c3e14eb0"), 3, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 556, DateTimeKind.Unspecified).AddTicks(1773), new TimeSpan(0, 0, 0, 0, 0)), null, "This is the module for timesheet related functions and services", "Timesheet", null, null, null },
                    { new Guid("e126df6f-ff3c-4487-bd75-84b9112a9cf3"), 4, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 556, DateTimeKind.Unspecified).AddTicks(1777), new TimeSpan(0, 0, 0, 0, 0)), null, "This is the module for timeoff related functions and services", "Timeoff", null, null, null },
                    { new Guid("bdbfa1b0-8df7-41b4-803b-980f854bad71"), 5, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 556, DateTimeKind.Unspecified).AddTicks(1782), new TimeSpan(0, 0, 0, 0, 0)), null, "This is the module for user related functions and services", "User", null, null, null },
                    { new Guid("191ff355-66b4-452c-9c7e-75e4960e7b9e"), 6, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 556, DateTimeKind.Unspecified).AddTicks(1785), new TimeSpan(0, 0, 0, 0, 0)), null, "This is the module for company related functions and services", "Company", null, null, null },
                    { new Guid("2b1218b0-a24d-4fc4-b8d8-79d79fcdac1b"), 7, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 556, DateTimeKind.Unspecified).AddTicks(1789), new TimeSpan(0, 0, 0, 0, 0)), null, "This is the module for department related functions and services", "Department", null, null, null },
                    { new Guid("30ce7479-5d6f-42e9-a25b-e62d1c140a0d"), 8, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 556, DateTimeKind.Unspecified).AddTicks(1792), new TimeSpan(0, 0, 0, 0, 0)), null, "This is the module for task related functions and services", "Task", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "CreatorId", "Description", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("32be24cb-9598-4d22-9ae2-cc7721d80d97"), 16, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5608), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("e5a31201-381c-418c-843a-26315269c3c1"), 18, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5612), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), 17, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5616), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("116d4bf9-2777-4720-8f88-dc6792dbc892"), 19, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5619), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("d6a428bd-3a4d-445e-a512-966e7a81a6d8"), 24, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5623), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), 23, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5629), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("a47cf65f-4faa-4c00-af97-e350a3598f62"), 30, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5659), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Positions", "PositionEdit", null, null, null },
                    { new Guid("d1be6d0b-10cb-48f4-94de-d58395a7b5d3"), 27, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5648), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Departments", "DepartmentEdit", null, null, null },
                    { new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), 26, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5652), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Departments", "DepartmentView", null, null, null },
                    { new Guid("3f14ffbc-23a3-437b-ad63-931d6398cffe"), 28, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5655), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Departments", "DepartmentManage", null, null, null },
                    { new Guid("b8aeff8b-81ce-4ef6-bed6-e58bfbc74a17"), 15, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5601), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), 29, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5663), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Positions", "PositionView", null, null, null },
                    { new Guid("407ee69a-c181-4e65-9e05-e9da410b1871"), 31, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5667), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Positions", "PositionManage", null, null, null },
                    { new Guid("03b0c3f5-af76-4b0c-a166-ba079f3df833"), 25, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5644), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("0c80f081-b6e1-4ae0-9bb5-ac1c3ff568ad"), 13, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5597), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), 14, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5604), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("8540de1c-0be8-48df-8abc-8e8b9430db66"), 12, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5587), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("6e904a06-58d4-4501-ab0b-5205a5b8b4a6"), 11, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5590), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("b0d8af3a-93a9-493f-b9ec-fb3c80dd6f42"), 2, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5528), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit approval-path list", "ApproverEdit", null, null, null },
                    { new Guid("5b980f8b-e4c9-4baa-9eb0-c5050c5eb9f4"), 3, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5533), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view the approval-path list", "ApprovalPathView", null, null, null },
                    { new Guid("7be97476-3d1f-46eb-af09-286b010b52f7"), 4, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5537), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit approval-path list", "ApprovalPathEdit", null, null, null },
                    { new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), 8, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5542), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view its own user profile", "UserView", null, null, null },
                    { new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), 9, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5546), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("f197caca-441a-46d2-8476-506280835cbb"), 10, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5550), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("7a878bb0-8a2c-4726-a86a-6c41c56cc602"), 1, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5452), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view the approval-path list", "ApproverView", null, null, null },
                    { new Guid("8701e9e7-157c-44ca-99be-dc559e3e5ddb"), 6, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5567), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("a26ec74a-c9f5-4829-aa17-9678d9f7aa41"), 7, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5570), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("0357c279-0aae-4c69-9fa4-48e2c5696b37"), 21, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5575), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("f4bd946b-b26e-4c31-9112-bb4fef0a631d"), 20, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5578), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("2197b78b-7715-4056-8b7f-728fb9e01985"), 22, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5582), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("8e927d6d-ef3c-4e1f-a66d-77ed92123eba"), 5, null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 558, DateTimeKind.Unspecified).AddTicks(5563), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Name", "Type", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("471dbc02-adb1-4c99-8b70-3e119f1a0517"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 549, DateTimeKind.Unspecified).AddTicks(4847), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("a346b94b-5fd2-4c42-b944-843a56345b15"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 553, DateTimeKind.Unspecified).AddTicks(4762), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null },
                    { new Guid("0fdcd9cf-c578-490b-a74a-aeee08c908f4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 553, DateTimeKind.Unspecified).AddTicks(4796), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("1f15f401-21a8-46e1-a4c2-85d24d7ecd4d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 553, DateTimeKind.Unspecified).AddTicks(4800), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Description", "IsSystemAdmin", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6796), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("ead6654b-c5b9-40b2-8134-6dc77eb942ea"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6780), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6776), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6773), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6701), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6767), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("d2cf5385-d0a7-47fd-9c2e-ab31c988725a"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6764), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6760), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6799), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6770), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("7fb2d6c3-bc01-4361-a935-391571196a01"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 561, DateTimeKind.Unspecified).AddTicks(6802), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "CompanyPositions",
                columns: new[] { "CompanyId", "PositionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("471dbc02-adb1-4c99-8b70-3e119f1a0517"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 554, DateTimeKind.Unspecified).AddTicks(2834), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("75cf2358-fa41-4312-9eba-85c6f253987c"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("a346b94b-5fd2-4c42-b944-843a56345b15"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 554, DateTimeKind.Unspecified).AddTicks(2919), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ce906a1-cf1a-4fa2-a816-0898f5e09f10"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("0fdcd9cf-c578-490b-a74a-aeee08c908f4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 554, DateTimeKind.Unspecified).AddTicks(2926), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8649367b-d984-4d4c-aff4-03e6b893666e"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("1f15f401-21a8-46e1-a4c2-85d24d7ecd4d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 554, DateTimeKind.Unspecified).AddTicks(2977), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bfff9ef8-43ac-40eb-ac8d-740737654ec4"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId", "CreatedBy", "CreatedOn", "CreatorId", "Id", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8348), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bb4f3ebd-4fd5-4b4d-b49f-932a88b91ebe"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8352), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("56513774-47ec-44d1-a7f4-0e88cb483052"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("6e904a06-58d4-4501-ab0b-5205a5b8b4a6"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8355), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6c66a4a5-8371-4090-88d7-8611723e118a"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("8540de1c-0be8-48df-8abc-8e8b9430db66"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8360), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a5f0ac3a-e792-4ff2-8031-b88c729acd04"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("0c80f081-b6e1-4ae0-9bb5-ac1c3ff568ad"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8368), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a3b91a22-95c6-4ecb-a309-a2976df7f144"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8372), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8271b58e-2beb-4bd3-83e2-522ccfd86288"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("e5a31201-381c-418c-843a-26315269c3c1"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8375), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e16a8820-74f3-4220-9cf7-d6354bdc2a28"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("116d4bf9-2777-4720-8f88-dc6792dbc892"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8378), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ccb22059-bc97-4942-af5a-22fb95a31409"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8385), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c5546710-9978-4fcd-832d-5eb29edcc500"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8342), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c07e8cb8-2030-4dd0-8e3c-7aa17cd8f883"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8388), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("124679e3-7524-4ef8-8261-35083660f4f0"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8394), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("93eb9f91-f585-4b17-be99-d800de39169f"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8428), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6321e3a4-b3da-4d3b-88d9-5423e67232db"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8432), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("99dddaf1-738a-4a46-9a69-912b969f05a0"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("6e904a06-58d4-4501-ab0b-5205a5b8b4a6"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8435), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1993531-c283-45ca-a9d4-b4c5f8e151f0"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("8540de1c-0be8-48df-8abc-8e8b9430db66"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8438), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("009fefa2-3f0d-420b-8b1c-ed584027af74"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("0c80f081-b6e1-4ae0-9bb5-ac1c3ff568ad"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8441), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("afc1fbcf-4501-4cc0-ac91-0f00381d9855"), null, null, null },
                    { new Guid("e897c0f4-660a-4d17-8338-f0bc135e961d"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8381), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0b1557ff-4e91-4cad-a363-2d8942d8c919"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8339), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f47b99d1-236d-4573-95b5-30855d673c09"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("0357c279-0aae-4c69-9fa4-48e2c5696b37"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8332), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("af62895d-17ea-4fc6-8831-13e7ddf451ae"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8445), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("60e1a39a-edc4-497d-904b-1a7743e3b1a1"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("d6a428bd-3a4d-445e-a512-966e7a81a6d8"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8269), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3c5e2632-a2f7-494e-9b85-1aa5df79b46d"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("03b0c3f5-af76-4b0c-a166-ba079f3df833"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8272), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c6de3bdd-f4ab-48fd-b4ad-bf378de7c83a"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8275), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9ddad1ba-32bd-45c7-b1aa-15725a69da2a"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("d1be6d0b-10cb-48f4-94de-d58395a7b5d3"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8278), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("49e28ef5-3298-43cf-8b54-833e83754c9c"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("3f14ffbc-23a3-437b-ad63-931d6398cffe"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8282), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5a9ee31f-3d3e-4a9b-a167-2fa8f9405c41"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8285), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1de848c6-ad2d-4d0f-8637-8b5ef1c52762"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("a47cf65f-4faa-4c00-af97-e350a3598f62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8288), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ecebd97c-3d17-4a25-b19f-3d875d736432"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("407ee69a-c181-4e65-9e05-e9da410b1871"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8291), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b51f9018-050c-4c88-a502-217fc0c73c03"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8300), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3f2b3806-f546-4a45-ac21-bffabb5ae278"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8304), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d1f0b2e8-c531-433a-af5c-5acc48811a14"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("6e904a06-58d4-4501-ab0b-5205a5b8b4a6"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8307), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("01501de8-6a55-4f90-bc6d-ce55b47dc745"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("8540de1c-0be8-48df-8abc-8e8b9430db66"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8310), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e07895c5-0f42-4c36-8e0f-cbca4fafbc2d"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8313), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("34a7257f-74a6-4d79-87b3-f18d0b034c59"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("b8aeff8b-81ce-4ef6-bed6-e58bfbc74a17"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8317), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a66315a4-cf6a-4792-a0ff-0d104fd9c656"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8320), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("01f53521-0400-48d2-bd56-3b639b972a14"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("e5a31201-381c-418c-843a-26315269c3c1"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8323), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("070b76c4-22ed-4291-88be-88a908725f60"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("f4bd946b-b26e-4c31-9112-bb4fef0a631d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8329), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f704e626-0d94-4766-bbee-41052a4bdd49"), null, null, null },
                    { new Guid("9c6b371d-e44c-47bb-9621-8cb8be1a8ccf"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8336), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ebe9f91-8693-4472-8281-e1a2e9e35e94"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("e5a31201-381c-418c-843a-26315269c3c1"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8449), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80d2a097-5aa8-4dda-83b9-8f199a3dc41e"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8457), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4acfc407-99e4-40ae-8127-6adbe46bdf03"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8264), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80c5f2b2-55cd-4a6d-bd43-3f4f05b66cc5"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8477), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("43b867b4-11c4-45ab-93bc-94c430ece81b"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8481), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8fa26ec0-8aef-422a-b860-d93a59b961ec"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8484), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("85790b2d-90ef-457b-9a97-ea1076ab54eb"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("e5a31201-381c-418c-843a-26315269c3c1"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8487), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fe08b706-871f-4c97-bd98-9da5b5397b27"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("116d4bf9-2777-4720-8f88-dc6792dbc892"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8492), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("61d1488a-dbd9-4b53-8f5f-306a8e6a4d4f"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("f4bd946b-b26e-4c31-9112-bb4fef0a631d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8496), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e040aa17-1b40-41a2-a717-382c9b1eec11"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("0357c279-0aae-4c69-9fa4-48e2c5696b37"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8499), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("90e8fefb-d9a8-4cd6-b7da-40820135073b"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("2197b78b-7715-4056-8b7f-728fb9e01985"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8502), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a366ba1c-ebeb-4e17-9106-2e7580dc09c0"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8505), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c9a7552b-9cc1-4883-8871-1236b105a33f"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8509), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dbf9d25a-33be-4ea7-9f09-05f451921a2b"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8512), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80663a92-61e9-4d7e-93f9-237fa9167112"), null, null, null },
                    { new Guid("bba0efdd-48bd-47d2-a160-b00adc52701c"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8515), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("416f4cdd-4df1-4793-a513-f9e3cdf3cfca"), null, null, null },
                    { new Guid("7fb2d6c3-bc01-4361-a935-391571196a01"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8522), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("07bff167-8755-4214-a48a-060bceb09391"), null, null, null },
                    { new Guid("7fb2d6c3-bc01-4361-a935-391571196a01"), new Guid("f4bd946b-b26e-4c31-9112-bb4fef0a631d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8525), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("266b95f2-7fb8-48a4-b375-a79fa4d5811c"), null, null, null },
                    { new Guid("7fb2d6c3-bc01-4361-a935-391571196a01"), new Guid("0357c279-0aae-4c69-9fa4-48e2c5696b37"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8529), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a73ad854-5a8a-40e5-b469-6cadcd3879d7"), null, null, null },
                    { new Guid("7fb2d6c3-bc01-4361-a935-391571196a01"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8532), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ee30fae-d49d-444a-acf0-f1639fa25fae"), null, null, null },
                    { new Guid("7fb2d6c3-bc01-4361-a935-391571196a01"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8535), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("14f7d454-6f0b-4c7d-9555-6af441435ccf"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8587), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("96ffec08-85cc-46e0-80b5-8f7d27197ef1"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8584), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ec7e7b41-26ce-4379-b034-5ba6aef3c03d"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8581), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("19ebf9b0-30e4-4686-84ee-2fc2b82e6502"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8575), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9cef2c7b-793b-40f3-b76a-2eba1d3f227c"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8461), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("772a01ea-eb5a-456f-9039-9c3420bedadf"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8464), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3b41540-b93c-460c-a969-e8e5f0e4f1a2"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8467), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("56b250a9-654b-45ab-b903-096b6148aec1"), null, null, null },
                    { new Guid("ead6654b-c5b9-40b2-8134-6dc77eb942ea"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8399), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3f5ed1b8-7bdc-41fb-9ad8-e237f631ddaa"), null, null, null },
                    { new Guid("ead6654b-c5b9-40b2-8134-6dc77eb942ea"), new Guid("6e904a06-58d4-4501-ab0b-5205a5b8b4a6"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8403), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a8d70122-7987-499d-b1f6-5c8bd28f95b7"), null, null, null },
                    { new Guid("ead6654b-c5b9-40b2-8134-6dc77eb942ea"), new Guid("8540de1c-0be8-48df-8abc-8e8b9430db66"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8406), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("468f51fe-b50f-40da-b977-0230ca0512e1"), null, null, null },
                    { new Guid("ead6654b-c5b9-40b2-8134-6dc77eb942ea"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8409), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2a64e523-f039-4ebb-aea1-eb7dcb246263"), null, null, null },
                    { new Guid("ead6654b-c5b9-40b2-8134-6dc77eb942ea"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8412), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0ea4af33-6e81-44b0-bd55-b698679d80d0"), null, null, null },
                    { new Guid("a388a09d-048d-4d8b-a04b-01709824a245"), new Guid("116d4bf9-2777-4720-8f88-dc6792dbc892"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8452), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("28e7da19-5545-46c0-8833-d4bc1f04f2b1"), null, null, null },
                    { new Guid("ead6654b-c5b9-40b2-8134-6dc77eb942ea"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8416), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6993f329-b317-409c-ad42-88ab1551d447"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8547), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4a4b3442-28f6-467f-9c76-1bcca64c03d4"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8553), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("be50e55f-fe34-4caf-8e09-4c556c9dbf66"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8556), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("74ba7745-b749-45a7-9904-c974baa6093f"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("e5a31201-381c-418c-843a-26315269c3c1"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8559), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("441bf114-59de-4a1a-b18e-143e3e8c2e50"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("116d4bf9-2777-4720-8f88-dc6792dbc892"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8562), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("940bf7ab-21f4-4f4e-9fa8-8bd09c9853a3"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("f4bd946b-b26e-4c31-9112-bb4fef0a631d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8566), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bb116cfb-f010-4c93-aa86-e156fe4aa1de"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("0357c279-0aae-4c69-9fa4-48e2c5696b37"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8569), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1850561e-2856-4c90-b3dd-9d2ddb696b2d"), null, null, null },
                    { new Guid("70aac70d-47e5-4b80-930b-cb5a3a021c03"), new Guid("2197b78b-7715-4056-8b7f-728fb9e01985"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8572), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6ce5de5b-7f0c-4f01-b48c-b336bfa15728"), null, null, null },
                    { new Guid("ead6654b-c5b9-40b2-8134-6dc77eb942ea"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8419), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0e6efe6e-9cbf-4e45-9f60-2e88bae4fb72"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("2197b78b-7715-4056-8b7f-728fb9e01985"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8261), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9700dcc1-e50c-4f68-a30b-8d310e2d2cea"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("f4bd946b-b26e-4c31-9112-bb4fef0a631d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8255), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("629849b8-1472-4057-abf3-c806a5fdc50c"), null, null, null },
                    { new Guid("7fb2d6c3-bc01-4361-a935-391571196a01"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8539), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("867e94ac-ed34-4a2f-b7ef-86d2e4a2b35e"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("2197b78b-7715-4056-8b7f-728fb9e01985"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7817), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d6e3f9e-2f4e-4804-9e44-da87a0ce55c6"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7820), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3155cb97-4c62-44b2-b730-52e480c4901e"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("d6a428bd-3a4d-445e-a512-966e7a81a6d8"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7824), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("65dd25f7-0cda-402f-90b1-c072c49e0c68"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("03b0c3f5-af76-4b0c-a166-ba079f3df833"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7827), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("257c37b3-ee54-4974-9761-229ed99dd5a6"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7830), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d6b38253-a8bd-4399-9b4b-556ef4481834"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("d1be6d0b-10cb-48f4-94de-d58395a7b5d3"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7833), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("987fae45-b05a-4bbd-b75f-76876e7d3d63"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("3f14ffbc-23a3-437b-ad63-931d6398cffe"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7836), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d645484-777c-434a-903f-68d86c6ae7e4"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7839), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8f8442aa-a608-4cd6-af1b-3e362b0f9db6"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("a47cf65f-4faa-4c00-af97-e350a3598f62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7845), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6d9e37cb-5be3-4b7f-9d5b-cedd83ac2f1e"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("407ee69a-c181-4e65-9e05-e9da410b1871"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7847), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("813578e6-4371-4093-ba29-477234238fd4"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("7a878bb0-8a2c-4726-a86a-6c41c56cc602"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8059), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fd8b28e6-6cf0-474f-a3a1-16ed657b5437"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("b0d8af3a-93a9-493f-b9ec-fb3c80dd6f42"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8065), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("64bc2dd4-90e1-40e6-9014-7a8e40838ff8"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("5b980f8b-e4c9-4baa-9eb0-c5050c5eb9f4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8068), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8bf311b3-b0d3-4a48-afff-0f7be374d544"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("7be97476-3d1f-46eb-af09-286b010b52f7"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8071), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("df0285a3-f48e-46e5-9264-856ffcfca374"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("8e927d6d-ef3c-4e1f-a66d-77ed92123eba"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8074), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6de275a1-3fbf-430d-a7da-f3e06c682452"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("8701e9e7-157c-44ca-99be-dc559e3e5ddb"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8078), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ed88cbfb-69d1-4458-8b57-d3991cef86e7"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("a26ec74a-c9f5-4829-aa17-9678d9f7aa41"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8086), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3a67a7ee-2e96-4dfe-8ff9-5257b611e371"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("0357c279-0aae-4c69-9fa4-48e2c5696b37"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7812), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3ca9900e-457a-49d4-a063-561cf551ff86"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8089), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0cad46d3-49cf-452d-bd08-385fcd143996"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("f4bd946b-b26e-4c31-9112-bb4fef0a631d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7809), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ff8906ce-2edb-4dda-872c-bf3139cafd91"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("e5a31201-381c-418c-843a-26315269c3c1"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7803), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("08d53a74-261b-41fb-b2e6-f54f7aa15892"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("7a878bb0-8a2c-4726-a86a-6c41c56cc602"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7657), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("567fd4cf-2caa-4a80-8ab3-ff64f94451aa"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("b0d8af3a-93a9-493f-b9ec-fb3c80dd6f42"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7728), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("666b77b1-a6c7-43c9-95fb-05f82f9604e2"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("5b980f8b-e4c9-4baa-9eb0-c5050c5eb9f4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7732), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("34f9dd3b-52d5-4528-a8af-a8f812014dd4"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("7be97476-3d1f-46eb-af09-286b010b52f7"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7744), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("02ff745a-3cab-4829-8885-92cb5b6dd3ea"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("8e927d6d-ef3c-4e1f-a66d-77ed92123eba"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7747), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("950f8b0b-6c38-4560-85b5-0ebe93990bdc"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("8701e9e7-157c-44ca-99be-dc559e3e5ddb"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7759), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6a6ee16b-9b4a-426f-8132-7b26aac5fab7"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("a26ec74a-c9f5-4829-aa17-9678d9f7aa41"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7762), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("154509b3-e651-4701-afcc-20a9a43e1ab9"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7766), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a469dced-db61-4698-a278-795728cee45d"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7769), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ade7c32d-1fde-45cd-ac69-ad3aba11d97b"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("f197caca-441a-46d2-8476-506280835cbb"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7773), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f1b9738f-4164-4deb-9981-46f343dd5be5"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("6e904a06-58d4-4501-ab0b-5205a5b8b4a6"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7777), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4c75b02b-4811-452e-8a1b-59def252634b"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("8540de1c-0be8-48df-8abc-8e8b9430db66"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7780), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0cfafba9-dd3b-4290-8420-bfc376c3cb1c"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("0c80f081-b6e1-4ae0-9bb5-ac1c3ff568ad"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7783), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e062354-3798-4ac2-a96b-441c111bb15b"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7789), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0749717b-1bc8-494e-bf43-7c9e5385d05c"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("b8aeff8b-81ce-4ef6-bed6-e58bfbc74a17"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7792), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f59159ac-ce7f-4697-92ad-b59c107cb1ec"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("32be24cb-9598-4d22-9ae2-cc7721d80d97"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7795), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ed852f4b-3c9b-45b9-a519-782104ec0e51"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7798), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f0dd5860-8322-4799-b1a9-cf7f2448c360"), null, null, null },
                    { new Guid("b97aec54-5ff8-4e30-a688-bd3e37f4c6d0"), new Guid("116d4bf9-2777-4720-8f88-dc6792dbc892"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(7806), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ce9c5846-6049-4ea9-904a-612229052d2f"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8098), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("04ecec6f-c7f4-40ef-8ef4-1438fafb79e7"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("f197caca-441a-46d2-8476-506280835cbb"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8102), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ac771e5b-222a-4ba1-a2c6-adbf0b2d58ca"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("6e904a06-58d4-4501-ab0b-5205a5b8b4a6"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8105), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("984ed223-fcb4-48c1-8d60-4dd0aae6c017"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("5b980f8b-e4c9-4baa-9eb0-c5050c5eb9f4"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8190), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b3ea778-f025-4c94-a29d-330c9bbcfc87"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("7be97476-3d1f-46eb-af09-286b010b52f7"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8193), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c04be3a6-563e-46ae-aafd-01f38d46b561"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("8e927d6d-ef3c-4e1f-a66d-77ed92123eba"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8196), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3fde76e9-b346-4557-8467-39ae43322f4b"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("8701e9e7-157c-44ca-99be-dc559e3e5ddb"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8200), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2a04fce8-d820-411c-8473-d0522afeba3b"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("a26ec74a-c9f5-4829-aa17-9678d9f7aa41"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8203), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("94f9c5ba-3f19-42de-b6f3-57e4ed883611"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("51fb7569-cfe0-4b92-86a8-644a52673522"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8209), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("46150d55-d74e-4925-accf-d7671e3a5e76"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("aa8bdb42-2c0b-4a60-b5f7-3c79a7f35404"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8212), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c890c458-c808-4c3c-933a-f942e345d234"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("f197caca-441a-46d2-8476-506280835cbb"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8216), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b9a3fcd7-7c79-45d9-ab37-b27e310433bb"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("6e904a06-58d4-4501-ab0b-5205a5b8b4a6"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8219), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1cf9fab3-c0d8-43a0-837b-0410327fc80d"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("8540de1c-0be8-48df-8abc-8e8b9430db66"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8222), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("872b4432-0d30-4cbd-b2c7-d30cd33fdbf4"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("0c80f081-b6e1-4ae0-9bb5-ac1c3ff568ad"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8225), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("24b61ed9-5419-4ad0-870e-71a315932fb5"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8228), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d444e6e8-63c5-491f-a871-c2beb884d096"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("b8aeff8b-81ce-4ef6-bed6-e58bfbc74a17"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8236), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3cdacf37-dbfa-45a2-b0df-01060890c4f8"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("32be24cb-9598-4d22-9ae2-cc7721d80d97"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8241), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5d9c61a2-f2fd-46f1-b381-9909b998fb53"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8244), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("41dd217c-683e-4c06-a1eb-b1af3fff83a3"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("e5a31201-381c-418c-843a-26315269c3c1"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8249), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e7a7d7b-a376-4452-b60f-36fdf864ebaf"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("116d4bf9-2777-4720-8f88-dc6792dbc892"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8252), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("67a67848-5d4e-4702-a94a-3abe09002b69"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("b0d8af3a-93a9-493f-b9ec-fb3c80dd6f42"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8187), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("69f54f56-4662-4da9-8a28-fada09413af5"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("7a878bb0-8a2c-4726-a86a-6c41c56cc602"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8183), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("912ddd35-74ae-48e6-b9d7-e2bc74173955"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("407ee69a-c181-4e65-9e05-e9da410b1871"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8174), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("08977458-e385-4a06-8679-44f4c6ad13b1"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("a47cf65f-4faa-4c00-af97-e350a3598f62"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8169), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ce5183cc-4d06-41c4-a24c-885d2df45557"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("8540de1c-0be8-48df-8abc-8e8b9430db66"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8108), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("685ea47e-ee5b-4f0f-bc09-a7b8f2b594f1"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("0c80f081-b6e1-4ae0-9bb5-ac1c3ff568ad"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8111), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("deedfa1e-0ff4-4a8b-ac87-27a20048d2cc"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("74232693-9799-46aa-8261-7d88e301f7e0"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8114), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("be3cfa93-65cb-4d5e-ac76-e7309db62a33"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("b8aeff8b-81ce-4ef6-bed6-e58bfbc74a17"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8119), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cc92d4a0-65ae-4987-9966-f0a18018322d"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("32be24cb-9598-4d22-9ae2-cc7721d80d97"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8123), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ce2d0d47-2287-4bf0-867c-a1f748bdfba1"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("0227744c-ab71-4196-a8ae-053d48479f26"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8126), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1b7be395-b5b9-483b-b11c-340a4302a0e9"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("e5a31201-381c-418c-843a-26315269c3c1"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8130), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8227ced9-8173-44bd-bd79-12b32035132a"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("116d4bf9-2777-4720-8f88-dc6792dbc892"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8133), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("111744d2-25d3-4a6f-aa79-a3a32dc4b3e0"), null, null, null },
                    { new Guid("c5e7d0f8-cf63-492c-882b-74a89af0eb87"), new Guid("0357c279-0aae-4c69-9fa4-48e2c5696b37"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8258), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5a25f85f-2dee-4452-aff6-62973797a529"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("f4bd946b-b26e-4c31-9112-bb4fef0a631d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8136), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e3aa3056-58b4-4d84-8653-eb83927efbd5"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("2197b78b-7715-4056-8b7f-728fb9e01985"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8143), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0bb467bc-3ed2-45e3-a018-c49ff31d6ecd"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("e6c9c749-ed06-4a7a-adf2-6282e6e16f52"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8148), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5f81ee94-7da9-4434-adaa-9f39a710fd48"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("d6a428bd-3a4d-445e-a512-966e7a81a6d8"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8151), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b665a8b2-416a-45c1-8568-036250eb1cf7"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("03b0c3f5-af76-4b0c-a166-ba079f3df833"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8154), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3881eba-932e-41f8-821e-b6f4a59249e3"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("453a1f05-e2ce-4d23-a2ad-c18796afe6e9"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8157), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("27e59b0d-2dba-4af5-a895-59a627da7648"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("d1be6d0b-10cb-48f4-94de-d58395a7b5d3"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8160), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f81754e5-7add-4577-9e00-44de7d9b8a5f"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("3f14ffbc-23a3-437b-ad63-931d6398cffe"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8163), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("20504cf3-512a-4825-baec-8977e306c676"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8166), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a184bcf6-845a-4ab8-9312-1ff15da45daf"), null, null, null },
                    { new Guid("981e7c66-47ea-44c3-b28b-689fe78f39bc"), new Guid("0357c279-0aae-4c69-9fa4-48e2c5696b37"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8140), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4ea89432-17fe-4bb4-b358-c91f20d26362"), null, null, null },
                    { new Guid("7fb2d6c3-bc01-4361-a935-391571196a01"), new Guid("862d1cf5-cac2-4083-aa3a-46b418a5d10d"), null, new DateTimeOffset(new DateTime(2020, 11, 10, 4, 10, 53, 562, DateTimeKind.Unspecified).AddTicks(8542), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5e64e1c1-13c2-4a27-9bc4-15be9e6c1bab"), null, null, null }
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
