using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Administration.DataLayer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "approval_paths",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_approval_paths", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "companies",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    name = table.Column<string>(nullable: true),
                    description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_companies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    name = table.Column<string>(nullable: true),
                    description = table.Column<string>(nullable: true),
                    type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "modules",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    code = table.Column<int>(nullable: false),
                    description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_modules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permissions",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    name = table.Column<string>(nullable: true),
                    description = table.Column<string>(nullable: true),
                    code = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_permissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "positions",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    name = table.Column<string>(nullable: true),
                    type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_positions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    name = table.Column<string>(nullable: true),
                    description = table.Column<string>(nullable: true),
                    is_system_admin = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "company_departments",
                columns: table => new
                {
                    company_id = table.Column<Guid>(nullable: false),
                    department_id = table.Column<Guid>(nullable: false),
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_company_departments", x => new { x.company_id, x.department_id });
                    table.ForeignKey(
                        name: "FK_company_departments_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_company_departments_departments_department_id",
                        column: x => x.department_id,
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "columns",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    module_id = table.Column<Guid>(nullable: false),
                    name = table.Column<string>(nullable: true),
                    type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_columns", x => x.id);
                    table.ForeignKey(
                        name: "FK_columns_modules_module_id",
                        column: x => x.module_id,
                        principalTable: "modules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "report_templates",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    name = table.Column<string>(nullable: true),
                    description = table.Column<string>(nullable: true),
                    module_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_templates", x => x.id);
                    table.ForeignKey(
                        name: "FK_report_templates_modules_module_id",
                        column: x => x.module_id,
                        principalTable: "modules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "company_positions",
                columns: table => new
                {
                    company_id = table.Column<Guid>(nullable: false),
                    position_id = table.Column<Guid>(nullable: false),
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_company_positions", x => new { x.company_id, x.position_id });
                    table.ForeignKey(
                        name: "FK_company_positions_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_company_positions_positions_position_id",
                        column: x => x.position_id,
                        principalTable: "positions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    first_name = table.Column<string>(nullable: true),
                    middle_name = table.Column<string>(nullable: true),
                    last_name = table.Column<string>(nullable: true),
                    email = table.Column<string>(nullable: true),
                    mobile_phone = table.Column<string>(nullable: true),
                    time_zone = table.Column<string>(nullable: true),
                    status = table.Column<int>(nullable: false),
                    last_login_on = table.Column<DateTimeOffset>(nullable: true),
                    company_id = table.Column<Guid>(nullable: true),
                    department_id = table.Column<Guid>(nullable: true),
                    position_id = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.ForeignKey(
                        name: "FK_users_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_users_departments_department_id",
                        column: x => x.department_id,
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_users_positions_position_id",
                        column: x => x.position_id,
                        principalTable: "positions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "role_permissions",
                columns: table => new
                {
                    role_id = table.Column<Guid>(nullable: false),
                    permission_id = table.Column<Guid>(nullable: false),
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_permissions", x => new { x.role_id, x.permission_id });
                    table.ForeignKey(
                        name: "FK_role_permissions_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_role_permissions_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "report_template_columns",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    report_template_id = table.Column<Guid>(nullable: false),
                    column_id = table.Column<Guid>(nullable: false),
                    @operator = table.Column<int>(name: "operator", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_template_columns", x => x.id);
                    table.ForeignKey(
                        name: "FK_report_template_columns_columns_column_id",
                        column: x => x.column_id,
                        principalTable: "columns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_report_template_columns_report_templates_report_template_id",
                        column: x => x.report_template_id,
                        principalTable: "report_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "approvers",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    user_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_approvers", x => x.id);
                    table.ForeignKey(
                        name: "FK_approvers_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "project_managers",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    user_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_project_managers", x => x.id);
                    table.ForeignKey(
                        name: "FK_project_managers_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "reports",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    name = table.Column<string>(nullable: true),
                    description = table.Column<string>(nullable: true),
                    user_id = table.Column<Guid>(nullable: false),
                    module_id = table.Column<Guid>(nullable: false),
                    report_template_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reports", x => x.id);
                    table.ForeignKey(
                        name: "FK_reports_modules_module_id",
                        column: x => x.module_id,
                        principalTable: "modules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reports_report_templates_report_template_id",
                        column: x => x.report_template_id,
                        principalTable: "report_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reports_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_module_approval_paths",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    approval_path_id = table.Column<Guid>(nullable: false),
                    user_id = table.Column<Guid>(nullable: false),
                    module_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_module_approval_paths", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_module_approval_paths_approval_paths_approval_path_id",
                        column: x => x.approval_path_id,
                        principalTable: "approval_paths",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_module_approval_paths_modules_module_id",
                        column: x => x.module_id,
                        principalTable: "modules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_module_approval_paths_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_projects",
                columns: table => new
                {
                    user_id = table.Column<Guid>(nullable: false),
                    project_id = table.Column<Guid>(nullable: false),
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_projects", x => new { x.user_id, x.project_id });
                    table.ForeignKey(
                        name: "FK_user_projects_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(nullable: false),
                    role_id = table.Column<Guid>(nullable: false),
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "FK_user_roles_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "approval_path_items",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    approval_path_id = table.Column<Guid>(nullable: false),
                    approver_id = table.Column<Guid>(nullable: false),
                    approval_order_number = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_approval_path_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_approval_path_items_approval_paths_approval_path_id",
                        column: x => x.approval_path_id,
                        principalTable: "approval_paths",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_approval_path_items_approvers_approver_id",
                        column: x => x.approver_id,
                        principalTable: "approvers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_project_managers",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    project_manager_id = table.Column<Guid>(nullable: false),
                    project_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_project_managers", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_project_managers_project_managers_project_manager_id",
                        column: x => x.project_manager_id,
                        principalTable: "project_managers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "report_columns",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    report_id = table.Column<Guid>(nullable: false),
                    column_id = table.Column<Guid>(nullable: false),
                    @operator = table.Column<int>(name: "operator", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_columns", x => x.id);
                    table.ForeignKey(
                        name: "FK_report_columns_columns_column_id",
                        column: x => x.column_id,
                        principalTable: "columns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_report_columns_reports_report_id",
                        column: x => x.report_id,
                        principalTable: "reports",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "companies",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 623, DateTimeKind.Unspecified).AddTicks(9118), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 623, DateTimeKind.Unspecified).AddTicks(9172), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("23b1658e-f464-454d-bc8a-d58aac4e686f"), 20, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8902), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), 18, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8899), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("aac882e0-add3-46a6-89c7-5c1227416cca"), 19, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8895), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), 12, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8889), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), 13, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8883), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("b9921a0e-c3a7-458c-bcb0-476508e35a11"), 11, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8880), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("23fc6fc3-d79b-4fe7-b197-082b2ba0bad9"), 9, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8877), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("779abdac-41a0-4763-a466-28f843f6c133"), 10, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8873), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("3fac2471-ab3b-4910-b4e0-37aca43256e5"), 8, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8870), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("0513e6e9-4391-4f7d-881c-5bf949ae57d1"), 14, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8892), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("d3b65c65-9a8a-4b2c-9262-d6bed55f43f4"), 7, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8864), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("f3bb66b6-0917-4d52-a5c5-2e468dfde9aa"), 17, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8861), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("e7398795-57af-439a-99c5-30cfd6378ff3"), 15, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8850), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("002f0d40-c0b4-4999-ad0c-2096ed7285f8"), 16, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8846), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("68e30956-1d4c-4670-8b78-6ece6efc225f"), 3, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8843), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("653f5222-e94b-4dd6-9a65-6f94ff138e08"), 2, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8839), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("0adc8f8e-6bf1-4358-bc69-d4fca78590ca"), 1, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8836), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("50df640a-1007-4f2e-94d4-33b8debe77fe"), 5, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8831), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), 4, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8756), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("3a47dc03-b127-49b0-ae7c-c2d01749b63d"), 6, null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 626, DateTimeKind.Unspecified).AddTicks(8867), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "positions",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "name", "type", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("5b618c8e-89e2-466c-b7eb-5bde3748cf98"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 623, DateTimeKind.Unspecified).AddTicks(1565), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("61addf9f-c067-4988-b6ed-945e8616f860"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 623, DateTimeKind.Unspecified).AddTicks(1561), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("2ddf154c-5fec-4798-8dea-be379d248074"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 618, DateTimeKind.Unspecified).AddTicks(203), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("5c73cd68-b28a-4bbd-8697-bbed0eda062e"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 623, DateTimeKind.Unspecified).AddTicks(1515), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7789), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7678), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7758), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("305dfd47-10e5-4033-bad7-c4f9fd884437"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7762), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7774), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7777), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7779), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7782), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("c1c68db8-191c-4a50-b0b7-153857f08ae0"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7784), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7786), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("683d5f2e-da60-4875-b7e2-48846d3b30ca"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 629, DateTimeKind.Unspecified).AddTicks(7792), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "company_positions",
                columns: new[] { "company_id", "position_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("2ddf154c-5fec-4798-8dea-be379d248074"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 624, DateTimeKind.Unspecified).AddTicks(1255), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9242099b-c7c4-42cf-afbe-d545848c082f"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("5c73cd68-b28a-4bbd-8697-bbed0eda062e"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 624, DateTimeKind.Unspecified).AddTicks(1329), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d061ae81-7d50-43be-9453-6cf153a6394e"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("61addf9f-c067-4988-b6ed-945e8616f860"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 624, DateTimeKind.Unspecified).AddTicks(1334), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("500d5b00-a109-4b8b-995f-12c3427f7d1e"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("5b618c8e-89e2-466c-b7eb-5bde3748cf98"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 624, DateTimeKind.Unspecified).AddTicks(1347), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("580b8241-7db7-4047-a14c-4eac5e130740"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), new Guid("3a47dc03-b127-49b0-ae7c-c2d01749b63d"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1102), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1d584799-0114-40d9-ade7-cdf099c3bd17"), null, null, null },
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1099), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4d81bc64-5efc-4cd1-8cd4-a97371d01c18"), null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1076), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("efb0191a-68b9-4d5f-80ef-f6e9b914f16a"), null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), new Guid("0513e6e9-4391-4f7d-881c-5bf949ae57d1"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1073), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d9e4ce2c-aca1-4a5c-b1e1-23b4cdd63d27"), null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1071), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e59972bf-9848-4e5c-bb0e-648e76416652"), null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1067), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("302e9319-acd9-40fe-9111-3ea560b4a4b7"), null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), new Guid("3fac2471-ab3b-4910-b4e0-37aca43256e5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1065), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("94f1cbfa-c751-4f57-9b24-9c541a2f5cdb"), null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), new Guid("d3b65c65-9a8a-4b2c-9262-d6bed55f43f4"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1062), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e52f1e9-7322-4bd1-bf54-04703f6b8a77"), null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), new Guid("3a47dc03-b127-49b0-ae7c-c2d01749b63d"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1058), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80ceff0d-49e4-4c09-a629-951bbb431b14"), null, null, null },
                    { new Guid("dc121212-746e-4ff7-b6df-84a683432eab"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1055), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("36e53e49-6aa4-4640-a22b-6a951b0caa53"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1050), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("16236ece-20e7-4827-a045-a1b8bb037edc"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("002f0d40-c0b4-4999-ad0c-2096ed7285f8"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1046), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cf6a161e-5b99-4a18-854e-31d99b333f86"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1042), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e90520af-1d6a-456f-9193-c39de04d99fb"), null, null, null },
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), new Guid("d3b65c65-9a8a-4b2c-9262-d6bed55f43f4"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1105), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e87b6fe0-0d82-4c2a-bb8a-dc5cf6955758"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1039), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2da99813-614f-4d4c-bee8-fd54e4c19cc6"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("779abdac-41a0-4763-a466-28f843f6c133"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1036), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d0cdf990-34f6-4ab9-bc74-ec00ce151673"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("23fc6fc3-d79b-4fe7-b197-082b2ba0bad9"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1031), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("48012983-5356-4694-81b2-d29728b9a569"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("d3b65c65-9a8a-4b2c-9262-d6bed55f43f4"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1029), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9fe54a89-9f89-4d9e-b764-22c95fe18a9a"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("3a47dc03-b127-49b0-ae7c-c2d01749b63d"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1026), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4285e0c0-9700-4c63-9c7f-45d442321e33"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1023), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cd3e0feb-98f0-4796-8057-5caa06aea479"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("23b1658e-f464-454d-bc8a-d58aac4e686f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1017), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("72343130-3222-4829-bcdb-8908d62ca1eb"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("aac882e0-add3-46a6-89c7-5c1227416cca"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1014), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0cba4a25-b2cd-42bd-88eb-295a60f9052b"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1012), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d150df87-3df2-491f-89ae-de2b99664f2e"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("f3bb66b6-0917-4d52-a5c5-2e468dfde9aa"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1008), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c5f6d9b9-393f-43c5-a378-7235f38cd1e7"), null, null, null },
                    { new Guid("d4ee2778-76f0-4ffc-9d42-9d9d902c0966"), new Guid("e7398795-57af-439a-99c5-30cfd6378ff3"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1044), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("46eed5c0-2b7e-4af9-877d-3eff9b700d03"), null, null, null },
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), new Guid("3fac2471-ab3b-4910-b4e0-37aca43256e5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1107), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9d531b5a-15c7-4576-b53f-881cdd64fdfa"), null, null, null },
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1113), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("81fe9c11-efcc-4add-a908-c5ea711fafb9"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("002f0d40-c0b4-4999-ad0c-2096ed7285f8"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1004), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a5803b24-22e8-473e-815d-0769235bcf14"), null, null, null },
                    { new Guid("683d5f2e-da60-4875-b7e2-48846d3b30ca"), new Guid("e7398795-57af-439a-99c5-30cfd6378ff3"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1152), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1f6c1498-327a-46c8-8476-046307390926"), null, null, null },
                    { new Guid("683d5f2e-da60-4875-b7e2-48846d3b30ca"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1149), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0dc6cb7e-ccca-4b9f-8bda-c4a3ea7d9ea9"), null, null, null },
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1145), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dc8a681c-db7f-4fb4-8530-06999a66da2e"), null, null, null },
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), new Guid("f3bb66b6-0917-4d52-a5c5-2e468dfde9aa"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1142), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ace31266-8e0c-4e09-882e-cecd9cad2d86"), null, null, null },
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), new Guid("002f0d40-c0b4-4999-ad0c-2096ed7285f8"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1138), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2779ea8e-ca7a-459c-b04c-1c6b761f674c"), null, null, null },
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), new Guid("e7398795-57af-439a-99c5-30cfd6378ff3"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1135), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e384cbdd-a33b-463a-89f8-b4cdd6ed205d"), null, null, null },
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), new Guid("0513e6e9-4391-4f7d-881c-5bf949ae57d1"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1132), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("95a01f53-d2d2-4c8e-b8b3-7d9de52490b3"), null, null, null },
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1130), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39b0fdc1-cee1-4771-b9e1-110cfa1ba9cf"), null, null, null },
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1128), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("755a82ad-5819-4709-a3b4-a37f46d08e8a"), null, null, null },
                    { new Guid("e96190e1-6568-48b2-828b-fad29b5af5cd"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1124), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("85a3133a-9863-447a-a87b-3462b5f2fcea"), null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1182), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("782c32db-441d-4513-b717-08c26d00177e"), null, null, null },
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1110), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1d342e96-276f-4c0a-be0c-de8fcc20ce22"), null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), new Guid("f3bb66b6-0917-4d52-a5c5-2e468dfde9aa"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1180), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c37b1ebd-c36e-45a7-bbd4-e9afb066610c"), null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), new Guid("e7398795-57af-439a-99c5-30cfd6378ff3"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1174), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6ea524bb-273b-4f7e-bf13-91566f501308"), null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), new Guid("0513e6e9-4391-4f7d-881c-5bf949ae57d1"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1171), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5600e58d-36c4-416a-98e4-5f853445ffad"), null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1169), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e51ee238-478f-49f8-8929-87341298fca9"), null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1165), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e117b2e2-82e8-47bb-b731-3f46697a62f9"), null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1161), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("24787657-36e9-4fa3-9041-03a39efd277b"), null, null, null },
                    { new Guid("c1c68db8-191c-4a50-b0b7-153857f08ae0"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1090), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ecb986a1-9d46-4982-8412-ea4b19d701be"), null, null, null },
                    { new Guid("c1c68db8-191c-4a50-b0b7-153857f08ae0"), new Guid("d3b65c65-9a8a-4b2c-9262-d6bed55f43f4"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1088), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("780eff81-39a5-4459-839e-3b0d484c35db"), null, null, null },
                    { new Guid("c1c68db8-191c-4a50-b0b7-153857f08ae0"), new Guid("3a47dc03-b127-49b0-ae7c-c2d01749b63d"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1083), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("841c9967-1697-4b7e-91ac-f81e94f92c69"), null, null, null },
                    { new Guid("c1c68db8-191c-4a50-b0b7-153857f08ae0"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1080), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("68229a0f-a892-46e0-b526-a67237d089fa"), null, null, null },
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1120), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ccfdc3a-dc17-4b91-a4d2-76836f7750a0"), null, null, null },
                    { new Guid("2500b775-e540-4a3a-87fb-38b6631dde5a"), new Guid("0513e6e9-4391-4f7d-881c-5bf949ae57d1"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1118), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3e1bed44-5e8f-483f-b199-7690f0548061"), null, null, null },
                    { new Guid("e0a0a9b9-0cd8-4444-ab92-f26c5ecd6616"), new Guid("002f0d40-c0b4-4999-ad0c-2096ed7285f8"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1177), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e4b92f64-4cf9-422f-b902-4200d8834d3f"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("e7398795-57af-439a-99c5-30cfd6378ff3"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1002), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bba26f2a-9d73-4434-9087-e202f8dd9ce7"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(992), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6cd58fe6-a926-466d-99b2-6dcf0bb0fc33"), null, null, null },
                    { new Guid("683d5f2e-da60-4875-b7e2-48846d3b30ca"), new Guid("002f0d40-c0b4-4999-ad0c-2096ed7285f8"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1155), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ec6cded-1a47-464c-8acd-ea70de500ae1"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(898), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("50edcf9b-ef25-461e-b40c-f5cd6c1a9be5"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("68e30956-1d4c-4670-8b78-6ece6efc225f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(896), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d4b19abe-9013-4a25-a8fb-c39fe6a1ce17"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("653f5222-e94b-4dd6-9a65-6f94ff138e08"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(893), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("67360074-f81f-48ea-95de-169a1a9486f9"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("0adc8f8e-6bf1-4358-bc69-d4fca78590ca"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(888), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d1bddbff-84a6-4ef0-bbb1-976cb40e7ba0"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("23b1658e-f464-454d-bc8a-d58aac4e686f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(704), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ffc2df1-2232-4527-96af-f418b20634fa"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("aac882e0-add3-46a6-89c7-5c1227416cca"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(701), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6d756ebd-c220-4b07-90cf-47e71d72fa6e"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(698), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f48aabed-e588-476b-ac31-1b4e84661bcc"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("f3bb66b6-0917-4d52-a5c5-2e468dfde9aa"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(695), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4f5802da-2615-405a-b8a0-9d25fdedd27f"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("002f0d40-c0b4-4999-ad0c-2096ed7285f8"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(690), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a09883e3-4b2c-4886-ac8f-09fa00ae727c"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("e7398795-57af-439a-99c5-30cfd6378ff3"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(687), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("68a91a34-79ab-4707-a791-e8f2f535c4e7"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("0513e6e9-4391-4f7d-881c-5bf949ae57d1"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(685), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("84f860ca-bfe8-4196-8b6c-788db93763a8"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("50df640a-1007-4f2e-94d4-33b8debe77fe"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(904), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e0364e50-073e-4fab-9143-8287d64f3734"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(682), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fe2a5547-6560-495f-a1d6-2db8e243336f"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("b9921a0e-c3a7-458c-bcb0-476508e35a11"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(677), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("53bcc42c-e430-469a-b028-4218d0869f32"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("779abdac-41a0-4763-a466-28f843f6c133"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(674), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3eda4c9d-ba09-4720-ada1-50f0e7ba242e"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("23fc6fc3-d79b-4fe7-b197-082b2ba0bad9"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(670), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5b2f94ec-28aa-4c46-b05f-d3387e1298d0"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("3fac2471-ab3b-4910-b4e0-37aca43256e5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(663), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6e74f386-5a9e-40d6-bca8-70d0497c805d"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("d3b65c65-9a8a-4b2c-9262-d6bed55f43f4"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(660), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3685b13a-89c0-4365-ace8-a6a6fec82d5a"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("3a47dc03-b127-49b0-ae7c-c2d01749b63d"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(657), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("12e47f61-d4a9-4459-944e-249db9a6a955"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("50df640a-1007-4f2e-94d4-33b8debe77fe"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(652), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e0f3514-bded-456f-ba16-5ab3f7e5a7da"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(649), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66ba471a-79b8-414f-abf3-28410d3d4e60"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("68e30956-1d4c-4670-8b78-6ece6efc225f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(646), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b9abfbc9-5f65-4ca5-925f-3f518cd4e03d"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("653f5222-e94b-4dd6-9a65-6f94ff138e08"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(641), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7d5b5acf-5734-4ae0-b4e6-4349a23e7618"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("0adc8f8e-6bf1-4358-bc69-d4fca78590ca"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(574), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a8d7a3aa-362a-4c09-9fad-b6cbf86dd4af"), null, null, null },
                    { new Guid("4c680c2c-bae9-42e4-a869-5ff694830460"), new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(679), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("df66c0b4-fc36-451f-96f8-9e2c242c9a46"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("0513e6e9-4391-4f7d-881c-5bf949ae57d1"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(999), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a6dd9e01-461b-420a-8b3c-d1e1df6fa4a9"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("3a47dc03-b127-49b0-ae7c-c2d01749b63d"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(908), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ddb4d226-dfdd-4675-89f9-7bf09a4e009b"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("3fac2471-ab3b-4910-b4e0-37aca43256e5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(913), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3aa5a1bb-f470-4f5d-bb9a-a7de773b5c20"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(989), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("428ed7e7-ceb5-43c0-ad4c-c72a362ee298"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("b9921a0e-c3a7-458c-bcb0-476508e35a11"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(987), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("46922849-c49c-4519-8440-a209481902f1"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("779abdac-41a0-4763-a466-28f843f6c133"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(985), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15235401-a041-48a7-a88a-814d4281346a"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("23fc6fc3-d79b-4fe7-b197-082b2ba0bad9"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(981), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f2d1d6ec-fe3d-4021-b241-55da2792e5ca"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("3fac2471-ab3b-4910-b4e0-37aca43256e5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(977), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("781c1fb8-0c3b-4524-aabe-8876f9479931"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("d3b65c65-9a8a-4b2c-9262-d6bed55f43f4"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(974), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("653835fd-b804-465d-90eb-e429703ce701"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("3a47dc03-b127-49b0-ae7c-c2d01749b63d"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(972), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("19a45dcf-c326-4aaa-b67b-9dd8e854aea3"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("50df640a-1007-4f2e-94d4-33b8debe77fe"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(968), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ddd2365f-221d-4a96-8c5d-888e09bf796a"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("2760fa21-f30d-49bd-8bbe-0f4b900e3e6f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(966), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7aa81633-2e75-4fb3-8872-722288b538e8"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("68e30956-1d4c-4670-8b78-6ece6efc225f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(964), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15d8b38e-ac4b-4b42-9302-eee59344257e"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("653f5222-e94b-4dd6-9a65-6f94ff138e08"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(961), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4a9cb88a-ddae-4437-a6ce-e3b56768d454"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("d3b65c65-9a8a-4b2c-9262-d6bed55f43f4"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(910), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1f57a214-8765-4a1a-90d6-b557ddda295b"), null, null, null },
                    { new Guid("3b3c8171-7032-45ba-973d-788f55e3a8c5"), new Guid("0adc8f8e-6bf1-4358-bc69-d4fca78590ca"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(958), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8a5af332-0bc6-441f-a44d-53a09f751ee3"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("aac882e0-add3-46a6-89c7-5c1227416cca"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(945), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("42dbdc09-f21d-491d-a954-a28b86fa71c0"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(942), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5cc940ab-6776-4e42-a104-c3f69f4dcea0"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("f3bb66b6-0917-4d52-a5c5-2e468dfde9aa"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(939), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d8eac62b-4712-4b3e-b65e-efbb0894af72"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("002f0d40-c0b4-4999-ad0c-2096ed7285f8"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(936), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("08c846b1-ae67-4b2e-87a6-6f34086ec2a0"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("e7398795-57af-439a-99c5-30cfd6378ff3"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(933), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15ca47df-920c-4048-86bd-ecb86b6bc467"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("0513e6e9-4391-4f7d-881c-5bf949ae57d1"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(931), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fa547910-2c59-42bc-a769-c3934bfd086a"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("afcbd165-83fb-475d-8431-ac09cc4a5cfb"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(928), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("686bb47b-f3b0-4f0d-b2b5-72606bbb9251"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("8bd80887-3398-428f-8e6a-862a1c46aaa5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(924), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("52b1ca2d-70e8-4360-b33f-4edeec3a8040"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("b9921a0e-c3a7-458c-bcb0-476508e35a11"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(921), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("427714d1-73da-4617-8848-798e89ac9aae"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("779abdac-41a0-4763-a466-28f843f6c133"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(919), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a0e04904-9501-40ee-93df-65c77313b45d"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("23fc6fc3-d79b-4fe7-b197-082b2ba0bad9"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(915), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("faaef2c6-b08b-4996-be26-20000eba016b"), null, null, null },
                    { new Guid("ca9565b9-45b2-4878-9603-0e551dcc757d"), new Guid("23b1658e-f464-454d-bc8a-d58aac4e686f"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(947), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("536a0fdc-5917-4555-8dae-0f3e81919f86"), null, null, null },
                    { new Guid("683d5f2e-da60-4875-b7e2-48846d3b30ca"), new Guid("4db73b42-ef8c-4d4f-a31e-f48e4e9234f5"), null, new DateTimeOffset(new DateTime(2020, 8, 25, 8, 55, 48, 631, DateTimeKind.Unspecified).AddTicks(1157), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dc569a13-04a9-4d05-8f14-60ac0ba11843"), null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "ix_approval_path_items_approval_path_id",
                table: "approval_path_items",
                column: "approval_path_id");

            migrationBuilder.CreateIndex(
                name: "ix_approval_path_items_approver_id",
                table: "approval_path_items",
                column: "approver_id");

            migrationBuilder.CreateIndex(
                name: "ix_approvers_user_id",
                table: "approvers",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_columns_module_id",
                table: "columns",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "ix_company_departments_department_id",
                table: "company_departments",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_company_positions_position_id",
                table: "company_positions",
                column: "position_id");

            migrationBuilder.CreateIndex(
                name: "ix_project_managers_user_id",
                table: "project_managers",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_report_columns_column_id",
                table: "report_columns",
                column: "column_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_columns_report_id",
                table: "report_columns",
                column: "report_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_template_columns_column_id",
                table: "report_template_columns",
                column: "column_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_template_columns_report_template_id",
                table: "report_template_columns",
                column: "report_template_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_templates_module_id",
                table: "report_templates",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "ix_reports_module_id",
                table: "reports",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "ix_reports_report_template_id",
                table: "reports",
                column: "report_template_id");

            migrationBuilder.CreateIndex(
                name: "ix_reports_user_id",
                table: "reports",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_role_permissions_permission_id",
                table: "role_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_module_approval_paths_approval_path_id",
                table: "user_module_approval_paths",
                column: "approval_path_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_module_approval_paths_module_id",
                table: "user_module_approval_paths",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_module_approval_paths_user_id",
                table: "user_module_approval_paths",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_project_managers_project_manager_id",
                table: "user_project_managers",
                column: "project_manager_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_role_id",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_company_id",
                table: "users",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_department_id",
                table: "users",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_position_id",
                table: "users",
                column: "position_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "approval_path_items");

            migrationBuilder.DropTable(
                name: "company_departments");

            migrationBuilder.DropTable(
                name: "company_positions");

            migrationBuilder.DropTable(
                name: "report_columns");

            migrationBuilder.DropTable(
                name: "report_template_columns");

            migrationBuilder.DropTable(
                name: "role_permissions");

            migrationBuilder.DropTable(
                name: "user_module_approval_paths");

            migrationBuilder.DropTable(
                name: "user_project_managers");

            migrationBuilder.DropTable(
                name: "user_projects");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "approvers");

            migrationBuilder.DropTable(
                name: "reports");

            migrationBuilder.DropTable(
                name: "columns");

            migrationBuilder.DropTable(
                name: "permissions");

            migrationBuilder.DropTable(
                name: "approval_paths");

            migrationBuilder.DropTable(
                name: "project_managers");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "report_templates");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "modules");

            migrationBuilder.DropTable(
                name: "companies");

            migrationBuilder.DropTable(
                name: "departments");

            migrationBuilder.DropTable(
                name: "positions");
        }
    }
}
