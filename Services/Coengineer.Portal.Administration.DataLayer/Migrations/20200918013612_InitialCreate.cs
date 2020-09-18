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
                    field = table.Column<string>(nullable: true),
                    name = table.Column<string>(nullable: true),
                    type = table.Column<int>(nullable: false),
                    entity_type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_columns", x => x.id);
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
                    employee_id = table.Column<string>(nullable: true),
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
                    @operator = table.Column<int>(name: "operator", nullable: false),
                    display_order = table.Column<int>(nullable: false)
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
                    @operator = table.Column<int>(name: "operator", nullable: false),
                    display_order = table.Column<int>(nullable: false)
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
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 570, DateTimeKind.Unspecified).AddTicks(8951), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 570, DateTimeKind.Unspecified).AddTicks(9005), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("29a9ef23-8c47-4b78-989c-f4e2d368c84b"), 26, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8563), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Positions", "PositionManage", null, null, null },
                    { new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), 24, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8559), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Positions", "PositionView", null, null, null },
                    { new Guid("bbef8ba5-4f20-4d10-8dff-78c627ffd387"), 25, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8555), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Positions", "PositionEdit", null, null, null },
                    { new Guid("119c8fc7-d406-4a82-9e44-b7268d79df59"), 23, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8552), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Departments", "DepartmentManage", null, null, null },
                    { new Guid("ac675d61-1555-406d-af86-0d42267b6892"), 21, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8548), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Departments", "DepartmentView", null, null, null },
                    { new Guid("e2e4903f-3c0e-41a1-8e14-407813232b6e"), 22, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8542), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Departments", "DepartmentEdit", null, null, null },
                    { new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), 18, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8535), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("2b951bc1-5896-47f1-bfc4-16b09f6fa45e"), 19, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8531), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("215cd165-922c-485a-a73c-c4bdc70005e7"), 14, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8528), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), 12, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8524), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), 13, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8520), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("b10f952c-693a-4ae0-9861-7b4846e7dcba"), 11, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8517), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("fd9f5e65-7f0f-41a7-a152-968c2697261a"), 20, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8539), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("99fd89f3-da96-4d6c-8d85-74bddb0174d8"), 10, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8507), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("a328f4ea-4cd4-4e56-9939-8ad88e3587f6"), 8, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8503), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("c54e1d7a-9817-4270-93d8-fe8d4b8fa432"), 6, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8499), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("fff9db3b-6e4b-4178-9f13-2626f13a619a"), 7, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8496), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("a6fcfa90-2f44-412b-8db7-fb3bcdbc05b0"), 17, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8492), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("0d01dede-e791-4640-9546-8dcd45b43c7f"), 15, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8488), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("32236259-ffe7-48c8-ab21-df6a2513a543"), 16, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8484), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("f6705d0e-a13c-4feb-b93f-c1a1bfa517d2"), 3, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8457), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("ac7436c1-6568-4f90-8a00-2b00db660d35"), 2, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8453), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("c9bd64c9-5d5e-4e6b-af54-05975d0e2ce9"), 1, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8449), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("e30db9d7-c43f-4a62-b9e2-f07edbf68744"), 5, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8443), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), 4, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8381), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("76375ff0-0145-4a35-a73d-634006425380"), 9, null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 573, DateTimeKind.Unspecified).AddTicks(8511), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "positions",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "name", "type", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("490487df-25df-480d-9a73-7426316b2ce8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 570, DateTimeKind.Unspecified).AddTicks(2935), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("b2e07c80-dd5b-4b26-a51d-1254332b5dad"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 570, DateTimeKind.Unspecified).AddTicks(2932), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("1ed6d026-b2bc-42e3-bbfc-ef52992e9de8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 566, DateTimeKind.Unspecified).AddTicks(6358), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("950ea826-6180-409d-8156-0a4a991e2c66"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 570, DateTimeKind.Unspecified).AddTicks(2904), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7155), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7061), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7122), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("b4bcc2a9-a135-4a6b-8851-90d8f1a98682"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7126), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7139), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7142), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7144), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7147), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("6c6b7ac5-6571-4978-925b-4d4dba5e540d"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7150), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7152), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("f64f13b0-84d4-49ac-ad1a-a2f0ff371188"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 576, DateTimeKind.Unspecified).AddTicks(7158), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "company_positions",
                columns: new[] { "company_id", "position_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("1ed6d026-b2bc-42e3-bbfc-ef52992e9de8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 571, DateTimeKind.Unspecified).AddTicks(368), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5da8bfa5-261f-4fb0-90ef-bd742b47337b"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("950ea826-6180-409d-8156-0a4a991e2c66"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 571, DateTimeKind.Unspecified).AddTicks(448), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4fe19c3b-0338-4e5d-92fc-67f592994dd9"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("b2e07c80-dd5b-4b26-a51d-1254332b5dad"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 571, DateTimeKind.Unspecified).AddTicks(455), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("18e7f17a-7ede-4ae6-822a-3e9747ccf527"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("490487df-25df-480d-9a73-7426316b2ce8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 571, DateTimeKind.Unspecified).AddTicks(458), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("632149b5-7e8f-4483-a9db-1126d72a7c33"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8071), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("77958359-ede3-4edc-a00b-414200e16eac"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("c54e1d7a-9817-4270-93d8-fe8d4b8fa432"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8074), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4e8ad64c-bf9f-4f99-84f0-7919af4d8c2f"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("fff9db3b-6e4b-4178-9f13-2626f13a619a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8077), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("91702eef-df0c-42fc-b297-afa0f010e149"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("a328f4ea-4cd4-4e56-9939-8ad88e3587f6"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8080), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("18b628c6-6187-4f1c-a577-bca9b6f5bdb8"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8082), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e7d6066a-5d59-48fc-97ff-b8eaf7b76eb8"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8085), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c887b44b-4fe6-4101-9be9-b1ee80aa950f"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("215cd165-922c-485a-a73c-c4bdc70005e7"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8090), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4896fec9-876a-480a-82b6-8decfb4e2f78"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8096), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("05618035-6867-48c0-ae74-25f3bb5b8216"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8066), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c9ebe6a8-ec9f-47eb-ac67-07d7dee30344"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8103), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("33933f4c-fd24-4d25-9b3b-e670fb0fc50f"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8130), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("db3ef4e9-a097-4067-9623-3633204dadc6"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("c54e1d7a-9817-4270-93d8-fe8d4b8fa432"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8134), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1dc235ec-2c0a-46ee-805e-d60544e2a5d5"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("fff9db3b-6e4b-4178-9f13-2626f13a619a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8136), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("992eeb67-c6af-4a0c-be3d-1affa80b781e"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("a328f4ea-4cd4-4e56-9939-8ad88e3587f6"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8139), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bb328db1-d05b-4840-b482-a27a2bb4bb0b"), null, null, null },
                    { new Guid("8bd59b6c-f635-4f80-a73a-80977c3e07cb"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8093), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2de4f019-f9a3-4549-bbd0-6590d1ea7621"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8063), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1b4168f9-f0f2-4333-9d5b-1fa305a54d8e"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("32236259-ffe7-48c8-ab21-df6a2513a543"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8055), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e41fc73-324d-4c55-9e12-125a0fc97098"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8142), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("91884101-efbd-42ab-891a-5d5945ba747a"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8011), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("045c795e-d842-455a-9e24-72438057b301"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("e2e4903f-3c0e-41a1-8e14-407813232b6e"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8014), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5481d585-0ce0-4050-82e3-51b72497e1f4"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("119c8fc7-d406-4a82-9e44-b7268d79df59"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8016), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8feac201-1024-40e4-8078-4b16a7489fe3"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8019), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5f19df25-8dc5-4465-94a7-e0733f88b7df"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("bbef8ba5-4f20-4d10-8dff-78c627ffd387"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8022), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6714433d-5bba-4e38-b534-64fb8bbe7dc7"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("29a9ef23-8c47-4b78-989c-f4e2d368c84b"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8025), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("354f7da5-3e5d-4dc6-bffd-6883ae629453"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8059), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("60d9cb79-c05f-4b66-8d06-07a6bc65fe3d"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8031), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("95eacca0-557d-4bc5-bf46-dfc30721df2e"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("fff9db3b-6e4b-4178-9f13-2626f13a619a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8039), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("64a7a6a6-0d68-4986-b668-b2233e41b2d9"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("76375ff0-0145-4a35-a73d-634006425380"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8041), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e52e4563-998e-4da9-846b-f21453dc84ee"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("99fd89f3-da96-4d6c-8d85-74bddb0174d8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8044), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("17a65e31-094c-433d-93a3-bbe8b3d7d728"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8047), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1983f275-394e-4f3f-878b-4c40dc745c10"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8050), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("56281d0b-2939-45ff-adc5-d01a491ff756"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("0d01dede-e791-4640-9546-8dcd45b43c7f"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8053), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e1f81e91-f845-489a-ac24-d8f54de7ad3c"), null, null, null },
                    { new Guid("92dca67e-fdfc-4fec-8a63-451bf229da4b"), new Guid("c54e1d7a-9817-4270-93d8-fe8d4b8fa432"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8034), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("900021a6-43da-4e32-a3eb-0f794e7413c5"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8145), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9a5df9cb-f400-41e9-a406-32703d886763"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8152), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("af20e68d-19ad-4fc9-b5a2-527298f766d7"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("fd9f5e65-7f0f-41a7-a152-968c2697261a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8006), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6606fd81-631a-495c-9fc6-bde72e5d2d05"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8163), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("64a64e61-8840-4b04-9d70-6a79eac37a46"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8167), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("283bcee5-0905-450f-aee6-b6a4fce22919"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8169), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6b0419b6-f975-4727-8e21-9338d65b4f3d"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("215cd165-922c-485a-a73c-c4bdc70005e7"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8172), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("87c08c85-a831-44b0-9527-77412c477e64"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("0d01dede-e791-4640-9546-8dcd45b43c7f"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8176), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b0183136-f050-4805-a358-f257647b0f55"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("32236259-ffe7-48c8-ab21-df6a2513a543"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8180), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("390f5764-0a17-4294-bf25-ed0bd3a988b9"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8249), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e38fd4c4-eda7-406b-8407-13fd2cf70671"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("a6fcfa90-2f44-412b-8db7-fb3bcdbc05b0"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8182), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8018becd-b26e-45b3-9c81-fd8dcbe38fb6"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8187), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5be8e530-2680-435f-8077-1d879531953d"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8191), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7700c262-eee8-44f3-b0aa-95f736d25e5c"), null, null, null },
                    { new Guid("f64f13b0-84d4-49ac-ad1a-a2f0ff371188"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8195), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bbbd94dc-3992-4586-9ff4-87f543799928"), null, null, null },
                    { new Guid("f64f13b0-84d4-49ac-ad1a-a2f0ff371188"), new Guid("0d01dede-e791-4640-9546-8dcd45b43c7f"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8203), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4a7bf51d-8da7-4ce1-b28e-bffeeb3cc237"), null, null, null },
                    { new Guid("f64f13b0-84d4-49ac-ad1a-a2f0ff371188"), new Guid("32236259-ffe7-48c8-ab21-df6a2513a543"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8208), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("51c3a83d-6bbc-4190-a158-e0340ca77753"), null, null, null },
                    { new Guid("f64f13b0-84d4-49ac-ad1a-a2f0ff371188"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8210), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("91587d34-eb8b-4d61-8966-6d7761c5634e"), null, null, null },
                    { new Guid("9eb19fb8-f23d-4b44-8cc8-7c403cdd8f83"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8185), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8e6ee6aa-f5fc-4de7-8e55-019b7887ebf9"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("215cd165-922c-485a-a73c-c4bdc70005e7"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8150), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b8079bae-012c-4bce-b74b-f9369f0e1473"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8246), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("83a39f85-a4ef-4f0d-b3f7-e1944ffe12f9"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("a6fcfa90-2f44-412b-8db7-fb3bcdbc05b0"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8241), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2f481840-469c-40af-9dbf-7e816af60901"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8155), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("21ff64ac-1336-4940-a315-bb8e6dad5455"), null, null, null },
                    { new Guid("a4c1aa40-3ecd-4c7f-8628-dcb7f9f1eccf"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8159), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("16eb2623-fd1b-4022-b01c-250bc2fc3942"), null, null, null },
                    { new Guid("6c6b7ac5-6571-4978-925b-4d4dba5e540d"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8108), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("61dbe236-5b55-404e-95d1-c0ae858734ff"), null, null, null },
                    { new Guid("6c6b7ac5-6571-4978-925b-4d4dba5e540d"), new Guid("c54e1d7a-9817-4270-93d8-fe8d4b8fa432"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8111), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dd413c84-86e4-46c0-84b1-3268b1d09a04"), null, null, null },
                    { new Guid("6c6b7ac5-6571-4978-925b-4d4dba5e540d"), new Guid("fff9db3b-6e4b-4178-9f13-2626f13a619a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8114), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c5092ab9-cf42-465e-a2d2-a356068bb212"), null, null, null },
                    { new Guid("6c6b7ac5-6571-4978-925b-4d4dba5e540d"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8116), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("555ce085-229f-4eea-82ca-d88cb2678963"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8243), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7dc4a376-8cb8-49c0-b432-8144e1f08061"), null, null, null },
                    { new Guid("6c6b7ac5-6571-4978-925b-4d4dba5e540d"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8121), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8ae9fca-a1e6-4114-b999-1ee6dbee3066"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8221), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8a6259c0-2b95-414c-be5e-b73ef76d69f4"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8224), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3e1912ad-aa7b-4991-b75d-cec63a405172"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8227), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5c1b996e-e47d-41d2-a09e-4557a14d3b31"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("215cd165-922c-485a-a73c-c4bdc70005e7"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8230), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("85ef36c3-8874-41b1-8303-cbdf636a58c4"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("0d01dede-e791-4640-9546-8dcd45b43c7f"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8235), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("16919dc9-38a5-4943-b0d6-a3d471914c0d"), null, null, null },
                    { new Guid("33f4ed62-a0b7-4194-b1c6-22854110f98c"), new Guid("32236259-ffe7-48c8-ab21-df6a2513a543"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8238), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c7c08030-b7f6-41ac-935a-105c641e514a"), null, null, null },
                    { new Guid("6c6b7ac5-6571-4978-925b-4d4dba5e540d"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8125), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9cf14dae-762c-4c2e-a71f-b2c7719d47e7"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("2b951bc1-5896-47f1-bfc4-16b09f6fa45e"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8004), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8485dba8-61ea-4406-a638-14039b178f76"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("a6fcfa90-2f44-412b-8db7-fb3bcdbc05b0"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7997), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("87aa47bb-d9dd-43bd-b8f2-7d1d67784c07"), null, null, null },
                    { new Guid("f64f13b0-84d4-49ac-ad1a-a2f0ff371188"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8213), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d55d86b3-e989-4e6a-93b1-bd2cc5cec9a2"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("2b951bc1-5896-47f1-bfc4-16b09f6fa45e"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7671), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("436570a4-3d42-46f7-aadd-b6a4bc2a5d5f"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("fd9f5e65-7f0f-41a7-a152-968c2697261a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7673), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f4778c36-b439-4482-8407-a39fb0ad9556"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7676), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("03116ce6-a822-4a0d-9845-873091ed3d19"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("e2e4903f-3c0e-41a1-8e14-407813232b6e"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7679), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0853e589-74ae-451b-a097-c6720ff36d00"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("119c8fc7-d406-4a82-9e44-b7268d79df59"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7681), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6f089f03-bd6d-4216-81f7-4fe6d25333c6"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7684), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("65a51782-f440-477e-9d2f-9a1594147db1"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7668), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8a92096-df0e-4e7d-9a40-de3580bc444c"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("bbef8ba5-4f20-4d10-8dff-78c627ffd387"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7689), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a2e4b177-1386-4e69-a7c2-2ad581e821d6"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("c9bd64c9-5d5e-4e6b-af54-05975d0e2ce9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7848), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e6f4e169-ead3-4a17-b2d5-a5f1d70adc55"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("ac7436c1-6568-4f90-8a00-2b00db660d35"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7853), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("38889d13-08fb-4b67-8dc9-40653f5f35e3"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("f6705d0e-a13c-4feb-b93f-c1a1bfa517d2"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7856), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1f889c16-eea5-461c-86e0-672e5e755750"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7865), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5bf0cdac-6440-4638-84d6-155d9da99b14"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("e30db9d7-c43f-4a62-b9e2-f07edbf68744"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7868), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8f5a7f1f-dbe0-429f-8ef0-758fc5b11968"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("c54e1d7a-9817-4270-93d8-fe8d4b8fa432"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7872), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f3a1b6e8-15c3-40f1-b732-95b0425ea53f"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("29a9ef23-8c47-4b78-989c-f4e2d368c84b"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7691), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b64b0cf5-e2be-4059-b0d1-45a05ada6e4c"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("fff9db3b-6e4b-4178-9f13-2626f13a619a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7877), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("83fad279-c00c-4b27-aa9d-27fdb61f51c5"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("a6fcfa90-2f44-412b-8db7-fb3bcdbc05b0"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7664), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1cbd7649-8b27-4086-9bb5-5fa069a4c23a"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("0d01dede-e791-4640-9546-8dcd45b43c7f"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7656), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("37ae1aee-1234-407a-9274-48a2a1084036"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("c9bd64c9-5d5e-4e6b-af54-05975d0e2ce9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7546), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09758c41-fd64-47ea-9965-8d5a417becd1"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("ac7436c1-6568-4f90-8a00-2b00db660d35"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7608), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("da42e446-65ce-4b17-b285-73b3b914a59f"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("f6705d0e-a13c-4feb-b93f-c1a1bfa517d2"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7613), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1c1bf8aa-9273-410d-a209-e8b83642ecdf"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7616), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ad55e8b8-ea10-4501-9739-e4ae0534589a"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("e30db9d7-c43f-4a62-b9e2-f07edbf68744"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7619), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a3bc02df-5ece-4d90-a8c8-621b93d92cc6"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("c54e1d7a-9817-4270-93d8-fe8d4b8fa432"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7624), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("89cc91d9-ede2-42f9-bdb4-003e922f1b03"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("32236259-ffe7-48c8-ab21-df6a2513a543"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7659), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3f82328b-5a32-40c7-a171-67ceddcd57e5"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("fff9db3b-6e4b-4178-9f13-2626f13a619a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7627), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0db78ea7-be91-498e-b810-54221e0f8648"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("76375ff0-0145-4a35-a73d-634006425380"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7638), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7add97bf-b7d3-49f2-bb89-4f6c8ee5bea0"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("99fd89f3-da96-4d6c-8d85-74bddb0174d8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7642), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c8ee6931-2ca2-41ad-8566-659710cc872b"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("b10f952c-693a-4ae0-9861-7b4846e7dcba"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7645), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("99b84d5f-f2ae-4724-a1de-2d81889626fa"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7648), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f4b5720f-740e-45ff-bd1e-d9a26c468395"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7651), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9488f7c9-ec5e-4b35-b92a-81c457605476"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("215cd165-922c-485a-a73c-c4bdc70005e7"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7654), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("36689258-3304-44d5-b37b-2fa1329749e2"), null, null, null },
                    { new Guid("1a41f32b-40b3-4559-b996-08a0b0fc70b0"), new Guid("a328f4ea-4cd4-4e56-9939-8ad88e3587f6"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7630), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("45d820a6-3b96-4bc2-ad4d-bf035fafc5a0"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8001), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a912972f-4c8b-4402-9f3c-7503c46c3c8e"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("a328f4ea-4cd4-4e56-9939-8ad88e3587f6"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7880), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e48be34f-0b5f-4c57-8204-993b2d6244c4"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("99fd89f3-da96-4d6c-8d85-74bddb0174d8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7886), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("26093f48-536d-4519-a125-bcf9121be252"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("f6705d0e-a13c-4feb-b93f-c1a1bfa517d2"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7949), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2439098e-3558-4951-a6e4-5cdca81d8205"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("2d4a07e2-0cb7-49d1-82c8-27cbf1fa28e9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7952), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b8b26cd8-be7b-44f4-8fa8-7f45a2a5d287"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("e30db9d7-c43f-4a62-b9e2-f07edbf68744"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7957), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("96497b1d-bf57-4de2-aa33-8de4c1f3f54b"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("c54e1d7a-9817-4270-93d8-fe8d4b8fa432"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7960), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("74215e1d-f02c-48ea-91d2-092bbebc57b7"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("fff9db3b-6e4b-4178-9f13-2626f13a619a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7963), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c9039e85-9d59-401c-aa67-57d8a0f1c966"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("a328f4ea-4cd4-4e56-9939-8ad88e3587f6"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7966), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("83d11f01-8fd6-44d7-a8d4-8a92aa8bedc0"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("ac7436c1-6568-4f90-8a00-2b00db660d35"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7946), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("91c8de19-2c2a-4130-9ea4-269361e55b3d"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("76375ff0-0145-4a35-a73d-634006425380"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7968), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f70dab6a-d755-4d0f-86f2-c480434d0b04"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("b10f952c-693a-4ae0-9861-7b4846e7dcba"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7974), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8c92718c-64df-40f9-aa29-813f96b19433"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7977), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d2269969-f103-47bd-9825-97b1a00d0d8e"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7982), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2d95ac34-58c2-4384-ba7f-9150ecc2a64f"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("215cd165-922c-485a-a73c-c4bdc70005e7"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7984), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e458fdc5-4abe-4702-a737-d8544c06329d"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("0d01dede-e791-4640-9546-8dcd45b43c7f"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7992), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b76e83c1-87fc-4dea-88d2-589ac6c9e257"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("32236259-ffe7-48c8-ab21-df6a2513a543"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7995), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a33e2eca-0e49-4387-802e-b27db62474cb"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("99fd89f3-da96-4d6c-8d85-74bddb0174d8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7972), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b3afaf1-48c3-48d5-91c9-dc25058cf890"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("76375ff0-0145-4a35-a73d-634006425380"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7882), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9366bd77-614c-4674-aa33-bcea30993eab"), null, null, null },
                    { new Guid("f8cb440d-90a0-4e5d-8712-f4128dc4e6dd"), new Guid("c9bd64c9-5d5e-4e6b-af54-05975d0e2ce9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7943), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bcbc92fd-49ba-4e8b-881a-f7058beb40ee"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("bbef8ba5-4f20-4d10-8dff-78c627ffd387"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7932), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c343359d-af1b-4186-b695-98bb44f647fc"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("b10f952c-693a-4ae0-9861-7b4846e7dcba"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7889), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a89fe651-957d-4df6-a360-6e70da16c730"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("191b0620-69cf-4946-8c06-dc496d5095a4"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7891), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9ee63789-c9f3-4aff-8679-3427e4e802c8"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("51e834f6-fddd-46e8-bcb6-7c20fcd15c8c"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7894), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c9d29b18-6373-4e8f-a073-3e05185c13b9"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("215cd165-922c-485a-a73c-c4bdc70005e7"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7897), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("29318e6f-c0dc-484a-8f95-db66dd8fd753"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("0d01dede-e791-4640-9546-8dcd45b43c7f"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7902), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("40ce3444-8ab4-445f-8312-d6f1d044afda"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("32236259-ffe7-48c8-ab21-df6a2513a543"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7904), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4ffd1bfc-1a7c-4c80-ba3a-d046369969a1"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("29a9ef23-8c47-4b78-989c-f4e2d368c84b"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7935), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a59883d2-6cd2-4003-939b-b0d0d5101897"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("a6fcfa90-2f44-412b-8db7-fb3bcdbc05b0"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7907), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("214986c6-47e7-4447-afc5-070580465d72"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("2b951bc1-5896-47f1-bfc4-16b09f6fa45e"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7914), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1e5dd263-c15b-4817-8a90-c6463c95fa12"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("fd9f5e65-7f0f-41a7-a152-968c2697261a"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7916), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("75928d88-ba36-46d8-8bbe-0a744e5e3871"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("ac675d61-1555-406d-af86-0d42267b6892"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7919), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7d9a3b91-5846-43aa-828f-853c9f9cf70c"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("e2e4903f-3c0e-41a1-8e14-407813232b6e"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7922), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("055a2a04-177f-4dc3-a155-57f576b04d96"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("119c8fc7-d406-4a82-9e44-b7268d79df59"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7927), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("518d096d-f040-4d47-9c70-67e814ceb61a"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7929), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f3ada1cb-201f-4b3c-ac3b-86732d7a3e07"), null, null, null },
                    { new Guid("2365c44e-4cff-42d0-852b-a32e457f3cb0"), new Guid("4ed6b772-00b9-4da0-8a2c-883260ac07b8"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(7911), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d56fc32a-afff-4eb5-9d67-61848d921067"), null, null, null },
                    { new Guid("f64f13b0-84d4-49ac-ad1a-a2f0ff371188"), new Guid("f9085ddb-f01f-4f16-84d9-b7eeace2a2a9"), null, new DateTimeOffset(new DateTime(2020, 9, 18, 1, 36, 12, 577, DateTimeKind.Unspecified).AddTicks(8216), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("94275815-653e-4111-94d2-dca5bb8378a1"), null, null, null }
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
