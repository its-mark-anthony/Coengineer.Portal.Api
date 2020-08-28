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
                    field = table.Column<string>(nullable: true),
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
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 39, DateTimeKind.Unspecified).AddTicks(4007), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 39, DateTimeKind.Unspecified).AddTicks(4071), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("d9029811-2ce4-4994-a195-75982afc5fae"), 20, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2830), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), 18, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2823), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("f6b945b8-34b0-4ccb-80dc-1ef820a21763"), 19, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2819), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), 12, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2811), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), 13, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2808), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("6bb2161b-4aac-47d9-bf82-9c55fc91f232"), 11, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2803), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("c7f550b8-1655-43b8-8c92-24793dc7defd"), 9, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2799), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("28ed7228-7dc5-4603-911c-93c259f91590"), 10, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2795), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("10b85817-86bd-41be-a362-f4c377e94b4d"), 8, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2789), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("10c4e4a1-7155-41f1-8ae9-950d64299063"), 14, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2815), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("1ea919d1-068c-4dcb-b7d9-bf3e7d6388c0"), 7, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2781), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("80e18513-7312-436f-8ee2-ed90de114c7f"), 17, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2777), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("2052bf7c-d1dd-4181-9312-c97fcbe47b16"), 15, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2773), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("3e0b3ef3-7bf5-434e-a6d6-1fad2ed29d06"), 16, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2769), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("3fb0805c-e591-4d6f-9eb5-ef89ce209228"), 3, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2765), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("34f7e557-62e3-4dbb-8806-d60017e08e1c"), 2, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2760), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("fde48b7b-e766-47cf-812a-d50ea23b92db"), 1, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2747), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("8b90fcaf-c2d5-4b15-bf44-4f3ae64dd9a7"), 5, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2740), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), 4, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2679), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("b184644b-a184-4e3e-b952-4c10fba88862"), 6, null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 42, DateTimeKind.Unspecified).AddTicks(2785), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "positions",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "name", "type", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("eacf32f9-25cc-49f8-9e15-3aac98348b45"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 38, DateTimeKind.Unspecified).AddTicks(7624), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("e9728ac2-093c-473c-b829-1878e057f4bc"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 38, DateTimeKind.Unspecified).AddTicks(7607), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("ca7f6175-4ca5-4c2b-8040-c19b83a62c22"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 34, DateTimeKind.Unspecified).AddTicks(6577), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("3788c3cc-94da-420c-a86e-ca633b91a308"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 38, DateTimeKind.Unspecified).AddTicks(7571), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4561), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4466), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4526), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("09dc05e4-13c1-4a7c-8a1c-dabc76444e00"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4532), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4535), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4538), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4541), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4544), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("f55740a2-aa2c-40dd-bc37-40f5f50ce3e9"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4555), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4558), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("9b67c1a2-9d60-4925-91a1-83b13073332f"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 45, DateTimeKind.Unspecified).AddTicks(4563), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "company_positions",
                columns: new[] { "company_id", "position_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("ca7f6175-4ca5-4c2b-8040-c19b83a62c22"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 39, DateTimeKind.Unspecified).AddTicks(5652), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2d07bb70-a0d6-4473-b834-2678f8b72b1f"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("3788c3cc-94da-420c-a86e-ca633b91a308"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 39, DateTimeKind.Unspecified).AddTicks(5726), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("12e14f7e-9f82-4b3b-8c79-210c48e79772"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("e9728ac2-093c-473c-b829-1878e057f4bc"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 39, DateTimeKind.Unspecified).AddTicks(5733), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2b8776b2-43dd-4f92-b520-d59d0ab9508f"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("eacf32f9-25cc-49f8-9e15-3aac98348b45"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 39, DateTimeKind.Unspecified).AddTicks(5738), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("47ad12ea-e5e8-4d81-801d-9d5f5390f7fc"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), new Guid("b184644b-a184-4e3e-b952-4c10fba88862"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7947), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("55efcb39-7061-4730-9626-70361e0e33ef"), null, null, null },
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7943), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9e864457-fb29-4cfb-a369-e0956f624b21"), null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7923), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c8267e8e-a0a4-4cd8-9c59-5fd335c7d93e"), null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), new Guid("10c4e4a1-7155-41f1-8ae9-950d64299063"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7920), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("436b21b2-f577-4c8e-9f22-c0b4f138e7f8"), null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7915), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("864c22ea-fc43-4c89-baaa-7e56ba239170"), null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7911), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("33fcb8fc-44ef-41a3-8889-c3eca753a90a"), null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), new Guid("10b85817-86bd-41be-a362-f4c377e94b4d"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7909), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c508d1b3-d85e-454c-9628-b2d7cfb91e25"), null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), new Guid("1ea919d1-068c-4dcb-b7d9-bf3e7d6388c0"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7906), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c36683a4-38c9-4f55-8b60-366bee191e49"), null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), new Guid("b184644b-a184-4e3e-b952-4c10fba88862"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7903), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1b54688f-09cd-4692-bd1c-d2b0fec6d812"), null, null, null },
                    { new Guid("a80aebd0-7e04-4fb7-99dc-3b6613f59d6f"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7899), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f6fa77d4-4716-42fc-8c10-5b41e17aa996"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7893), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2bfc49c4-880d-4352-a3fe-b4bfcd939763"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("3e0b3ef3-7bf5-434e-a6d6-1fad2ed29d06"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7890), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3a55a969-4f01-4ef1-ab45-4f9f128e71c0"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7881), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d2bb3e77-149e-4787-b8b5-fb8ec402b1f0"), null, null, null },
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), new Guid("1ea919d1-068c-4dcb-b7d9-bf3e7d6388c0"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7952), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66819662-2fdb-49a8-9b7f-e03e0645d1a1"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7879), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("684e6fcb-2c3e-41a6-81a1-a346629179e3"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("28ed7228-7dc5-4603-911c-93c259f91590"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7874), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a3c18521-6a51-4fd1-8be3-a60269f96930"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("c7f550b8-1655-43b8-8c92-24793dc7defd"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7872), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8cac53bd-d553-44c4-b366-7c12b0630aed"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("1ea919d1-068c-4dcb-b7d9-bf3e7d6388c0"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7869), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("98f28e9f-4186-4f77-a2ff-4753b373ea8b"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("b184644b-a184-4e3e-b952-4c10fba88862"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7866), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f11e96d5-a72f-49ad-9e56-65a5a5df6105"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7862), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b351f699-0e75-4056-8379-6a9ed87c48b1"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("d9029811-2ce4-4994-a195-75982afc5fae"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7847), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d2ff7d1-c856-4eab-89ce-4f5830d4f363"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("f6b945b8-34b0-4ccb-80dc-1ef820a21763"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7844), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b5458248-36e6-478f-aea5-f8b67e40311d"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7842), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("76f426c2-8aa2-43ef-b5c2-e46cafae8080"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("80e18513-7312-436f-8ee2-ed90de114c7f"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7837), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("898b77ba-58ea-448b-968b-b0ccfe9ef04b"), null, null, null },
                    { new Guid("08c59d67-dd2c-49bb-b5da-b2dcbc0b0898"), new Guid("2052bf7c-d1dd-4181-9312-c97fcbe47b16"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7884), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1c8fa4f1-b1c3-4389-aea6-02fcf0fc9c68"), null, null, null },
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), new Guid("10b85817-86bd-41be-a362-f4c377e94b4d"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7955), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b5bf712-60d9-46a2-a696-e1d0d9b3e0ef"), null, null, null },
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7966), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("89c45a6a-ab80-476e-b9ca-630b682d4c9f"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("3e0b3ef3-7bf5-434e-a6d6-1fad2ed29d06"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7835), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("425b3cc0-533f-48c8-b6c8-edc1fbd73872"), null, null, null },
                    { new Guid("9b67c1a2-9d60-4925-91a1-83b13073332f"), new Guid("2052bf7c-d1dd-4181-9312-c97fcbe47b16"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8010), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("69e8123a-4865-4a9e-b387-b4fd9c4b119c"), null, null, null },
                    { new Guid("9b67c1a2-9d60-4925-91a1-83b13073332f"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8006), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("12f69d5f-1573-4052-a9e2-2fbfca7541b6"), null, null, null },
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8001), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b7a208c-5d67-4f31-84d9-c7249ff6d53b"), null, null, null },
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), new Guid("80e18513-7312-436f-8ee2-ed90de114c7f"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7998), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b7e49aa7-c839-4801-8faa-8a4fe89f2469"), null, null, null },
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), new Guid("3e0b3ef3-7bf5-434e-a6d6-1fad2ed29d06"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7995), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("019aedbf-ba0c-44f9-a901-4aec2c1d7fad"), null, null, null },
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), new Guid("2052bf7c-d1dd-4181-9312-c97fcbe47b16"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7992), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d21c7af3-d950-4478-91ef-6651a4528300"), null, null, null },
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), new Guid("10c4e4a1-7155-41f1-8ae9-950d64299063"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7988), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3fc5e912-922f-4115-837d-1c46b274c9a2"), null, null, null },
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7985), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("766e6030-34ba-419f-8dfa-3d6b87f8cc77"), null, null, null },
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7980), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6e5f4c35-d398-4e73-8be9-231f1ca47c64"), null, null, null },
                    { new Guid("17d7210a-42bf-42d8-9c98-7b0f192ed562"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7977), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("faea5e88-e7bf-43fe-abac-b8ed822f0a0b"), null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8047), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d7e67645-c21f-43bd-b0d2-6dcd083fb24f"), null, null, null },
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7958), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("68129c60-1851-41ce-853f-1800cbb2fca2"), null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), new Guid("80e18513-7312-436f-8ee2-ed90de114c7f"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8044), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3840b8bd-c1cf-4bb6-a9b3-590afd6ee6a3"), null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), new Guid("2052bf7c-d1dd-4181-9312-c97fcbe47b16"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8035), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("24a63731-9802-44d6-bf14-c1829fb81258"), null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), new Guid("10c4e4a1-7155-41f1-8ae9-950d64299063"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8032), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cfd41cc8-0f30-4fa7-9a60-0d72fd1d07c8"), null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8029), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ec65fb14-a5ec-455c-a15b-44fcc52cd320"), null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8026), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0f87b877-08ab-44de-a2fa-d800e5ee486e"), null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8023), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1a6da6e-21d1-4994-a024-fd0aea03dfed"), null, null, null },
                    { new Guid("f55740a2-aa2c-40dd-bc37-40f5f50ce3e9"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7937), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a5ea5d11-5ad8-466d-b9b2-00ca935fc1f8"), null, null, null },
                    { new Guid("f55740a2-aa2c-40dd-bc37-40f5f50ce3e9"), new Guid("1ea919d1-068c-4dcb-b7d9-bf3e7d6388c0"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7934), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7a28f721-5063-419d-ac28-fc4e7011ed23"), null, null, null },
                    { new Guid("f55740a2-aa2c-40dd-bc37-40f5f50ce3e9"), new Guid("b184644b-a184-4e3e-b952-4c10fba88862"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7931), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d1510850-4ec9-4aa1-95fa-c8729788a1aa"), null, null, null },
                    { new Guid("f55740a2-aa2c-40dd-bc37-40f5f50ce3e9"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7928), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("69d41c18-ba30-4b4e-b284-8c812e209c52"), null, null, null },
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7972), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f24860ff-e051-4e5a-8ade-f16d12076b54"), null, null, null },
                    { new Guid("329c6255-3689-4d8b-9167-d35270444e06"), new Guid("10c4e4a1-7155-41f1-8ae9-950d64299063"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7969), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("046537a7-3cba-4585-b13b-f8c27f1afaa0"), null, null, null },
                    { new Guid("ec1b37e1-ddd3-43fb-a6dd-332002980b17"), new Guid("3e0b3ef3-7bf5-434e-a6d6-1fad2ed29d06"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8039), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e289b32d-194b-41f4-a7cf-aacfe7ecc002"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("2052bf7c-d1dd-4181-9312-c97fcbe47b16"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7832), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ccc6cea5-a22b-44e7-aec6-306073d23b47"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7826), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8d24854d-9718-48a4-9887-9e98342775e2"), null, null, null },
                    { new Guid("9b67c1a2-9d60-4925-91a1-83b13073332f"), new Guid("3e0b3ef3-7bf5-434e-a6d6-1fad2ed29d06"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8015), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7b830dac-f2e0-4c31-ae03-065b572120ab"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7632), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8ccc928e-5fb9-4fef-8340-5108bc5829d3"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("3fb0805c-e591-4d6f-9eb5-ef89ce209228"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7628), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a9ce8992-7f80-446a-9568-805a450768df"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("34f7e557-62e3-4dbb-8806-d60017e08e1c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7624), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d591ef3a-dea6-4fd4-8326-465a0c4ad21f"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("fde48b7b-e766-47cf-812a-d50ea23b92db"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7593), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c23eeff0-5d3b-4d02-b809-4ed177da4fe3"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("d9029811-2ce4-4994-a195-75982afc5fae"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7224), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8b60acb-26bd-4a23-99d4-9fd95c319344"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("f6b945b8-34b0-4ccb-80dc-1ef820a21763"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7220), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("00936ec1-c164-42a8-831e-f0f946c6a1ad"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7215), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4c9263f4-5c74-4f76-9f87-b6f3d810a481"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("80e18513-7312-436f-8ee2-ed90de114c7f"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7208), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dd90a6a0-d4ea-4571-a423-081be486ba66"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("3e0b3ef3-7bf5-434e-a6d6-1fad2ed29d06"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7204), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80fb6593-8ad7-4c30-a2ea-74ff07bb9351"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("2052bf7c-d1dd-4181-9312-c97fcbe47b16"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7199), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e1048daa-1547-441f-8066-d53d66793b2d"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("10c4e4a1-7155-41f1-8ae9-950d64299063"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7193), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2fe25da5-e9bf-42bb-8310-bfac4d4c2bdb"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("8b90fcaf-c2d5-4b15-bf44-4f3ae64dd9a7"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7635), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a6ea04ec-dfba-4425-8b8c-a06b7dbffe99"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7189), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("94bca16a-d499-4ebd-a89e-6a285da943e0"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("6bb2161b-4aac-47d9-bf82-9c55fc91f232"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7175), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("da38dee5-653a-403e-8c66-696712f1b4fb"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("28ed7228-7dc5-4603-911c-93c259f91590"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7170), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39cf8015-f814-4105-aca5-e29a4fef32a8"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("c7f550b8-1655-43b8-8c92-24793dc7defd"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7163), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("980261fb-517a-4b48-9fc9-84802b306a98"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("10b85817-86bd-41be-a362-f4c377e94b4d"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7159), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d956d690-2560-40c6-9e18-d6ec58880cd2"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("1ea919d1-068c-4dcb-b7d9-bf3e7d6388c0"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7154), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2a0e4490-4bd0-4a01-acce-71786f266bd6"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("b184644b-a184-4e3e-b952-4c10fba88862"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7150), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7df111fe-e9ff-4a50-97b1-4bfd514d94fb"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("8b90fcaf-c2d5-4b15-bf44-4f3ae64dd9a7"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7140), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("afdf80c0-b465-41cc-89a4-e55ccfa53356"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7126), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8d0d8d6e-e042-4e2d-9739-699a83b328b3"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("3fb0805c-e591-4d6f-9eb5-ef89ce209228"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7121), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c39741bc-c189-49cd-aeb8-8271e21c7b82"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("34f7e557-62e3-4dbb-8806-d60017e08e1c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7110), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aa721ebd-d5f7-4cec-8f4c-0c0f03ab05f8"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("fde48b7b-e766-47cf-812a-d50ea23b92db"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7007), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3bb658e6-8e1d-424c-8412-832678c12f8e"), null, null, null },
                    { new Guid("5d9d0182-f26c-42b9-8094-73190c4109c3"), new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7180), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ead11c0-5eda-44b6-8d5e-4a27c49f9170"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("10c4e4a1-7155-41f1-8ae9-950d64299063"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7829), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6bfe2b39-79e4-4c1b-8d42-8e5e16ae3fe3"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("b184644b-a184-4e3e-b952-4c10fba88862"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7640), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0e8f4f44-c5bc-44b2-a882-488248998eeb"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("10b85817-86bd-41be-a362-f4c377e94b4d"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7654), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80a8e0de-8a05-4479-b6db-fe58e20de43f"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7821), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5d66beec-3a07-4281-b2fb-d9656edc2b77"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("6bb2161b-4aac-47d9-bf82-9c55fc91f232"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7818), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fc2989c4-7515-4901-93c1-56b471d82c50"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("28ed7228-7dc5-4603-911c-93c259f91590"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7815), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("48427ea0-e7fd-4b7b-aa90-0ff02bbc8dd8"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("c7f550b8-1655-43b8-8c92-24793dc7defd"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7811), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("69bcd94c-f9b0-4c52-b75e-12759aba495f"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("10b85817-86bd-41be-a362-f4c377e94b4d"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7808), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a698ddcc-b07d-46cf-a537-46711b18a697"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("1ea919d1-068c-4dcb-b7d9-bf3e7d6388c0"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7805), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66bd14a8-fb04-4190-af98-6702c7d80bd3"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("b184644b-a184-4e3e-b952-4c10fba88862"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7802), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("87b8eab8-db3a-44a6-949e-e85096b0ca6b"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("8b90fcaf-c2d5-4b15-bf44-4f3ae64dd9a7"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7799), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("556d081c-2583-4ae9-83d0-b6faae2f368f"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("72f4e57a-3b4d-42ee-9379-0870e77405fb"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7793), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("51753b48-4431-41fd-8d57-5641bfdf2610"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("3fb0805c-e591-4d6f-9eb5-ef89ce209228"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7790), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f0105753-cae1-400a-a238-c79340ba7a9a"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("34f7e557-62e3-4dbb-8806-d60017e08e1c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7787), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6396ae7c-3f1e-4f4f-8cf7-2e6a4a8616a1"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("1ea919d1-068c-4dcb-b7d9-bf3e7d6388c0"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7651), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e6ae5ec9-a5a4-4672-bd15-30537a438da4"), null, null, null },
                    { new Guid("3009c5f5-9e8b-4539-bae4-4f20b153fef2"), new Guid("fde48b7b-e766-47cf-812a-d50ea23b92db"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7782), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3854265e-0e06-4a1f-be55-34749ab5fe23"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("f6b945b8-34b0-4ccb-80dc-1ef820a21763"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7696), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b61b08d4-4cf5-41ed-8dde-e767a4432b92"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7693), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("294372e4-dabb-4f63-af80-c389e9b955e7"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("80e18513-7312-436f-8ee2-ed90de114c7f"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7689), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9f44d63e-d0f8-4ae1-bc6b-3778f650a71e"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("3e0b3ef3-7bf5-434e-a6d6-1fad2ed29d06"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7684), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1447a6b3-6223-4206-a82a-2f1e48edf3fc"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("2052bf7c-d1dd-4181-9312-c97fcbe47b16"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7681), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("20022693-f6f5-4788-9dcd-60741133b0d3"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("10c4e4a1-7155-41f1-8ae9-950d64299063"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7678), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("af4ba02a-e6af-4a39-8071-f4fa8fcae9bd"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("926a7913-db8a-4f2d-985e-079b7e2c6c3b"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7675), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1431e3e8-2d4b-4d32-85a5-c91f35087de4"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("8c79ea3b-8ef7-4c14-bd96-d8049653ab7e"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7672), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eb94f71e-2b2a-4e40-91ba-503a5515e32d"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("6bb2161b-4aac-47d9-bf82-9c55fc91f232"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7670), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1fc7a3c5-cf1c-4dd9-b4af-e5381625e62e"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("28ed7228-7dc5-4603-911c-93c259f91590"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7666), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("70bf55c1-87be-4fab-8e3a-8c3236304ed9"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("c7f550b8-1655-43b8-8c92-24793dc7defd"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7662), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a921a9b1-b83f-4e47-a04f-644d54bc21e8"), null, null, null },
                    { new Guid("c75576cb-f092-4945-baf6-7a6066bbc37a"), new Guid("d9029811-2ce4-4994-a195-75982afc5fae"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(7699), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5523e2bd-b1eb-43ab-b84b-0bd00422b3bf"), null, null, null },
                    { new Guid("9b67c1a2-9d60-4925-91a1-83b13073332f"), new Guid("0a9bd894-c659-4a16-85ca-31f2892a2f0c"), null, new DateTimeOffset(new DateTime(2020, 8, 27, 2, 59, 55, 46, DateTimeKind.Unspecified).AddTicks(8018), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a629b389-78c9-4f24-ac10-3fc63257e5be"), null, null, null }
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
