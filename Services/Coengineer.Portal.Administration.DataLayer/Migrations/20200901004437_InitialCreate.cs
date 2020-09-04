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
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 660, DateTimeKind.Unspecified).AddTicks(3608), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 660, DateTimeKind.Unspecified).AddTicks(3657), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("f97ccd91-5ed3-401b-8701-89888ff12078"), 20, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7916), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), 18, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7913), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("86fd91f2-76f1-469f-8090-e6448a19fd97"), 19, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7905), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), 12, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7898), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), 13, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7895), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("190f921c-20e5-4af1-ac43-9ab5231d511e"), 11, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7889), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("118cf173-8928-48b5-b36e-d8576a170c4a"), 9, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7885), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("3ec46eeb-8fd3-4c70-b28a-8e8c130a55e4"), 10, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7882), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("59fbdf12-903a-4762-812e-39f2d9381f30"), 8, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7879), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("4a1a1ff2-01d8-4e8a-95ef-04b48d9b7e9c"), 14, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7902), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("1a79633f-e5e8-4c15-a485-38c4d7928031"), 7, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7871), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("44506c3e-91d0-454a-8966-9c441004f3f1"), 17, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7868), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("8499506d-95ce-4b16-9dca-5a7eb78e8f8c"), 15, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7864), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("7a3e5dea-750f-42da-967c-7772a95772b2"), 16, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7851), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("74cb966e-20e5-4af9-b507-02a17a89f9b5"), 3, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7848), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("b7093b35-494a-493d-b9fc-adcbeb9d1e4c"), 2, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7844), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("a5c71a0a-a027-4b7e-964c-410de942fb33"), 1, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7840), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("f3c8d7df-f760-463b-ab97-203d0af99012"), 5, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7835), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), 4, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7778), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("83243ccd-dd58-461e-bd0a-098b7f445364"), 6, null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 662, DateTimeKind.Unspecified).AddTicks(7875), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "positions",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "name", "type", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("892f80e0-ab56-41c0-a2d0-0b7fd60b16a1"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 659, DateTimeKind.Unspecified).AddTicks(6514), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("fd0b1103-c807-49bd-8d1f-564226d6e829"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 659, DateTimeKind.Unspecified).AddTicks(6510), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("9d0463f6-53e8-4a2c-8c92-3b8d85dd06dc"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 654, DateTimeKind.Unspecified).AddTicks(8647), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("43ac4efe-646d-440f-8b1f-014bbce500f0"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 659, DateTimeKind.Unspecified).AddTicks(6483), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1696), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1613), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1668), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("1ddbd646-c13f-4ea3-aba7-30b24c6ab4f0"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1678), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1681), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1683), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1686), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1688), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("e403a479-d771-4dec-9091-38e7f5440b7a"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1691), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1693), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("7c638816-b8c1-4f98-8345-44271ec4bb60"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 665, DateTimeKind.Unspecified).AddTicks(1700), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "company_positions",
                columns: new[] { "company_id", "position_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("9d0463f6-53e8-4a2c-8c92-3b8d85dd06dc"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 660, DateTimeKind.Unspecified).AddTicks(5011), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dea8cc83-4aff-4115-942e-2f69bca7c0a1"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("43ac4efe-646d-440f-8b1f-014bbce500f0"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 660, DateTimeKind.Unspecified).AddTicks(5073), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ba66ac1-0435-40d3-b033-db21e8b1935d"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("fd0b1103-c807-49bd-8d1f-564226d6e829"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 660, DateTimeKind.Unspecified).AddTicks(5087), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dcac220d-46ea-4bde-9077-12fefef01218"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("892f80e0-ab56-41c0-a2d0-0b7fd60b16a1"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 660, DateTimeKind.Unspecified).AddTicks(5091), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("296d171a-472f-4daa-ba26-66a0ea92c31c"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), new Guid("83243ccd-dd58-461e-bd0a-098b7f445364"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1263), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9cf2cfe6-35da-41ce-8ed2-fdb3e7ca53c5"), null, null, null },
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1259), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("278fc3aa-ab6e-43cf-85d0-2cd129487bca"), null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1236), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6a5d00bc-a144-48da-a958-259a72cf59b6"), null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), new Guid("4a1a1ff2-01d8-4e8a-95ef-04b48d9b7e9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1234), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8f4daf85-918d-48ed-9e45-4ea5976d1e35"), null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1231), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3cf8880-166f-46a8-86d2-39519ba941b7"), null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1228), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15a42409-4f5b-40aa-a8ee-86e2760b23f9"), null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), new Guid("59fbdf12-903a-4762-812e-39f2d9381f30"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1225), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("72ca1b38-ae1d-475e-9b7f-2b7292700357"), null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), new Guid("1a79633f-e5e8-4c15-a485-38c4d7928031"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1223), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("be534044-8bf9-4dc4-8ee8-c2e1b4602410"), null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), new Guid("83243ccd-dd58-461e-bd0a-098b7f445364"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1220), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("48547a44-8456-431b-bc71-0e4c19164cbe"), null, null, null },
                    { new Guid("595a583f-18df-4563-8108-67e101a007a0"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1215), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("799c75ed-bba4-4dca-8190-192c82129aed"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1211), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bb9d74a1-2b92-43a9-bc6b-4d3cd4a4f4bc"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("7a3e5dea-750f-42da-967c-7772a95772b2"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1207), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6feb0ff5-c8de-4063-b8f8-530e9f5b4acd"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1202), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b1306e42-9cf1-4598-bd14-0868df26b273"), null, null, null },
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), new Guid("1a79633f-e5e8-4c15-a485-38c4d7928031"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1265), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b53523e-f5d9-4df2-9608-2542ea3adbe4"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1200), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("513d851e-0537-4898-a11a-b0ff50d58ff6"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("3ec46eeb-8fd3-4c70-b28a-8e8c130a55e4"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1196), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dba046d5-0520-4070-96fc-8520fdf3fed4"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("118cf173-8928-48b5-b36e-d8576a170c4a"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1194), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b727e651-a066-4b98-a9e0-59478a724a0f"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("1a79633f-e5e8-4c15-a485-38c4d7928031"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1189), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("124bfa09-3839-46a0-b687-c3000b4bb9ea"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("83243ccd-dd58-461e-bd0a-098b7f445364"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1187), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("239123fb-26fd-4559-84c7-1a18c5090f75"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1184), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ec68f1cf-b3a2-46e7-8373-0e9af94b0b42"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("f97ccd91-5ed3-401b-8701-89888ff12078"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1178), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("75b4e021-4f12-4fbb-bbf4-32f689bd2dc8"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("86fd91f2-76f1-469f-8090-e6448a19fd97"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1175), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ea76537a-ffac-426c-b920-b6c1665ddac7"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1173), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8fd4c08f-3e74-4841-9e16-f15acc8590be"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("44506c3e-91d0-454a-8966-9c441004f3f1"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1169), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a9887e1e-cea5-4ca9-acdb-f709409ab103"), null, null, null },
                    { new Guid("62351533-e3a3-4729-8021-a9cf2053a814"), new Guid("8499506d-95ce-4b16-9dca-5a7eb78e8f8c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1205), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("af367929-f6b5-41ec-9cb6-8927a8540d4d"), null, null, null },
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), new Guid("59fbdf12-903a-4762-812e-39f2d9381f30"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1268), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("035c620c-fb76-4024-b97f-5fe2319d9f51"), null, null, null },
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1276), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("930258e1-984c-4079-a831-62ada76c1eed"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("7a3e5dea-750f-42da-967c-7772a95772b2"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1167), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("614c318b-39dd-459a-8bef-3dce2fecce88"), null, null, null },
                    { new Guid("7c638816-b8c1-4f98-8345-44271ec4bb60"), new Guid("8499506d-95ce-4b16-9dca-5a7eb78e8f8c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1314), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ef6f672f-f7e5-45bc-b27e-16dbabfb895c"), null, null, null },
                    { new Guid("7c638816-b8c1-4f98-8345-44271ec4bb60"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1311), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2938a2d0-95cc-4b2e-9ada-3f7d196ca55a"), null, null, null },
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1307), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d9c074c0-28a2-4802-8026-e5ca558db309"), null, null, null },
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), new Guid("44506c3e-91d0-454a-8966-9c441004f3f1"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1304), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a8e6ec70-aae7-408e-a441-c3e54313b2b7"), null, null, null },
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), new Guid("7a3e5dea-750f-42da-967c-7772a95772b2"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1302), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("722447e3-2f31-4ccf-893e-b0533319d232"), null, null, null },
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), new Guid("8499506d-95ce-4b16-9dca-5a7eb78e8f8c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1296), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b7ca20fe-2d5e-476e-a23c-16c8253b2105"), null, null, null },
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), new Guid("4a1a1ff2-01d8-4e8a-95ef-04b48d9b7e9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1293), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3ef1601-be3b-48ba-81a3-23b3d17ef895"), null, null, null },
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1291), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("65a11ead-e3a2-45b1-b4b8-92b97685df6c"), null, null, null },
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1289), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09fc9f6c-b750-4756-b3c6-e9ae187af6ab"), null, null, null },
                    { new Guid("888af218-8522-4ca2-a91a-cd006dd5b425"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1285), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ae4babf-bf4f-4ef5-a090-4252cd3b4fc6"), null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1344), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7a29229d-6ba0-4279-acd9-12ea162e35a4"), null, null, null },
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1270), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d513c12b-228a-4a99-b2db-5cc4f8cd9389"), null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), new Guid("44506c3e-91d0-454a-8966-9c441004f3f1"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1341), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("154e4cbd-8408-4bf4-a204-bd5ac6dbf9a1"), null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), new Guid("8499506d-95ce-4b16-9dca-5a7eb78e8f8c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1335), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("401c4464-56f2-457e-af3a-e80cb5e0b30f"), null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), new Guid("4a1a1ff2-01d8-4e8a-95ef-04b48d9b7e9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1333), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c77b1e50-491d-4282-9b1a-92ff8cbec974"), null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1330), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("76d09653-b13e-4ec4-ac35-43d0127552e3"), null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1328), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("04d4395f-2554-4efd-af7d-0226bd7cb12e"), null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1323), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4d5e78fe-6f9b-4dcf-a283-2a11dc1d41b9"), null, null, null },
                    { new Guid("e403a479-d771-4dec-9091-38e7f5440b7a"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1250), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("439384e5-8225-4c09-a30e-4de461eff5a0"), null, null, null },
                    { new Guid("e403a479-d771-4dec-9091-38e7f5440b7a"), new Guid("1a79633f-e5e8-4c15-a485-38c4d7928031"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1248), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("61ae6623-0e46-4f42-80a0-9619e9501156"), null, null, null },
                    { new Guid("e403a479-d771-4dec-9091-38e7f5440b7a"), new Guid("83243ccd-dd58-461e-bd0a-098b7f445364"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1245), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fc4026ce-c0c7-4c61-bccb-da2935d78513"), null, null, null },
                    { new Guid("e403a479-d771-4dec-9091-38e7f5440b7a"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1240), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e077fcf3-85d5-4437-bc99-9775bc4372ce"), null, null, null },
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1281), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39b0e8f7-eae3-4f47-80fb-965caaac2def"), null, null, null },
                    { new Guid("2692fb82-f9bb-41c8-b87c-0a5a46306b62"), new Guid("4a1a1ff2-01d8-4e8a-95ef-04b48d9b7e9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1278), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cb6df76a-3c27-4895-a06d-ff9f7db0104d"), null, null, null },
                    { new Guid("dec80b54-75d0-426e-96e5-a6c5322584a6"), new Guid("7a3e5dea-750f-42da-967c-7772a95772b2"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1339), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e13cefb4-3bf8-4e5d-9005-085da9829ad1"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("8499506d-95ce-4b16-9dca-5a7eb78e8f8c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1162), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("00ce8c69-9e93-49e2-ae7a-77fd7e57fe77"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1157), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8287e90d-7b4a-49b2-b0f0-de8510388fc7"), null, null, null },
                    { new Guid("7c638816-b8c1-4f98-8345-44271ec4bb60"), new Guid("7a3e5dea-750f-42da-967c-7772a95772b2"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1316), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f808ae83-bd42-4b35-badb-53bdc73a65d0"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1058), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("63cbcf72-5a17-491a-a286-13d43f233ca2"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("74cb966e-20e5-4af9-b507-02a17a89f9b5"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1052), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("923c233f-32c6-4d70-9e95-98a48c9a2500"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("b7093b35-494a-493d-b9fc-adcbeb9d1e4c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1050), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0c128110-135a-4284-88be-b8b7d56928dc"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("a5c71a0a-a027-4b7e-964c-410de942fb33"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1046), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("864d69fe-ce80-4990-9404-8c6c71f0af17"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("f97ccd91-5ed3-401b-8701-89888ff12078"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(858), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("653836d3-3d4e-44d9-b09e-ff57b4535109"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("86fd91f2-76f1-469f-8090-e6448a19fd97"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(855), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("939de186-c9bb-4443-8ef1-d8cf5790acf5"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(853), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("124d5242-1770-43d3-b91c-37a57b92844b"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("44506c3e-91d0-454a-8966-9c441004f3f1"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(844), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f26d31b2-a4e4-45d9-b62a-8151f92954c3"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("7a3e5dea-750f-42da-967c-7772a95772b2"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(841), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f5299806-4298-44bc-95bc-24b4427d4291"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("8499506d-95ce-4b16-9dca-5a7eb78e8f8c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(837), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7154fa82-4cdc-44bb-9145-f25d64377231"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("4a1a1ff2-01d8-4e8a-95ef-04b48d9b7e9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(834), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a40bac70-88c8-466f-93b9-2601734af219"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("f3c8d7df-f760-463b-ab97-203d0af99012"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1061), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("73bc4fd4-0752-43fc-807c-2fdefd9ea6df"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(831), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e7d8fa05-7003-4c14-ae99-3af7de5a1ce9"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("190f921c-20e5-4af1-ac43-9ab5231d511e"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(826), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("33e7d6f3-5672-4197-91f6-6b7bad52756c"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("3ec46eeb-8fd3-4c70-b28a-8e8c130a55e4"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(824), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("824a8f9c-8193-4490-baa0-94dce6a780ec"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("118cf173-8928-48b5-b36e-d8576a170c4a"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(820), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b316f33f-063a-4c3a-88b5-a7eaa7a8ba77"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("59fbdf12-903a-4762-812e-39f2d9381f30"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(817), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("815fdcd2-dc6d-4288-9390-97c46f4d17b4"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("1a79633f-e5e8-4c15-a485-38c4d7928031"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(809), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("df943a52-d6ed-49bc-a13d-98b84d75570a"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("83243ccd-dd58-461e-bd0a-098b7f445364"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(806), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c4d5d06d-ee76-46e6-afb8-ce0d85a9e058"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("f3c8d7df-f760-463b-ab97-203d0af99012"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(801), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e3e276c6-6fbf-443e-bd4f-cdec520e088e"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(798), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("845d50f9-e518-42e8-b3b6-d6d33a5bd034"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("74cb966e-20e5-4af9-b507-02a17a89f9b5"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(795), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("579e5bdc-f2d8-4304-b22f-5e43cf78f46a"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("b7093b35-494a-493d-b9fc-adcbeb9d1e4c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(791), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7b41d61c-2251-48ec-a898-c53da59f662f"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("a5c71a0a-a027-4b7e-964c-410de942fb33"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(733), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("60cf8a9c-7ec0-46ee-9c26-a3fe78df1de5"), null, null, null },
                    { new Guid("bde720a4-c80b-4c38-9657-101b9a230f32"), new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(829), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9e7728e2-f888-4ee7-b369-fcd5d81cb8cb"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("4a1a1ff2-01d8-4e8a-95ef-04b48d9b7e9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1160), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ea5e3b80-8eae-4ae2-a136-311f061325c8"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("83243ccd-dd58-461e-bd0a-098b7f445364"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1064), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2b29a4c5-4a4e-483f-ad89-e052ce4e24ff"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("59fbdf12-903a-4762-812e-39f2d9381f30"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1069), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("db911b49-9fb6-4b3a-844a-4d95011dbec9"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1155), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6da0aa5d-5e4a-4b08-87fe-109743fcd9fb"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("190f921c-20e5-4af1-ac43-9ab5231d511e"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1152), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ebbc046-5328-4373-bcb0-34b7d7e184be"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("3ec46eeb-8fd3-4c70-b28a-8e8c130a55e4"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1150), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f682c3d6-89b5-4e11-8905-292443e3f9c8"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("118cf173-8928-48b5-b36e-d8576a170c4a"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1137), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e43d5653-df2e-489d-a1c6-e68635888d38"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("59fbdf12-903a-4762-812e-39f2d9381f30"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1135), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("69c59c72-4aa3-4946-88f9-ff625a150eb4"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("1a79633f-e5e8-4c15-a485-38c4d7928031"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1130), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("858a9e78-e4f5-49eb-976f-1157063ec05c"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("83243ccd-dd58-461e-bd0a-098b7f445364"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1128), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4c829bde-6d15-4f2a-ac04-8defeae6be5f"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("f3c8d7df-f760-463b-ab97-203d0af99012"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1125), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d682678-75f5-4fad-87ce-961445972b61"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("f9865dbb-8bc4-4446-ad63-05819e17e62b"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1122), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2ea48cfc-9e07-4f27-a8fd-d9628526aa29"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("74cb966e-20e5-4af9-b507-02a17a89f9b5"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1120), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2258c807-5928-47ff-a9da-35e1362f5227"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("b7093b35-494a-493d-b9fc-adcbeb9d1e4c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1117), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b3827b96-bd36-4d73-a35d-6fe6568d8e4c"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("1a79633f-e5e8-4c15-a485-38c4d7928031"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1067), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e9e46f9a-2813-48ca-9285-006093e93b3c"), null, null, null },
                    { new Guid("7db1784e-4cb3-4a32-a509-901e385c325e"), new Guid("a5c71a0a-a027-4b7e-964c-410de942fb33"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1114), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cf8e43e8-7a5b-48e7-8a20-445d0ca504aa"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("86fd91f2-76f1-469f-8090-e6448a19fd97"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1101), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ebfcea04-42d2-44cc-a401-bae14485ea84"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1099), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b2ef70a0-67d7-4b32-a73a-593c77fb7b98"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("44506c3e-91d0-454a-8966-9c441004f3f1"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1095), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f10fec0a-3920-4bf3-93e7-a7ba129841a9"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("7a3e5dea-750f-42da-967c-7772a95772b2"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1093), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8561573c-99e5-4e9d-9f26-89b0a432ec8a"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("8499506d-95ce-4b16-9dca-5a7eb78e8f8c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1090), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("073671c1-e252-40d0-b14e-45eaad63aa38"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("4a1a1ff2-01d8-4e8a-95ef-04b48d9b7e9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1087), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e3ec7bde-d12a-4474-9521-2fe982509799"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("d87eeeca-6fed-4a9d-a1da-3e670ee67f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1085), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ec437c4a-2465-4d45-85db-aab6e0144fca"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("332e78da-8085-4a26-86a2-e22cc21fea9c"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1082), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b2a9a64c-6570-43cd-981d-5a340ad7ab52"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("190f921c-20e5-4af1-ac43-9ab5231d511e"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1078), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9a15a757-7a9f-4ebf-9ced-9fff7346db31"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("3ec46eeb-8fd3-4c70-b28a-8e8c130a55e4"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1076), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("106ba7ba-da23-4c65-bb9e-b0a57860592d"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("118cf173-8928-48b5-b36e-d8576a170c4a"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1072), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4ad339c2-a043-47a6-97e9-850d43044fa1"), null, null, null },
                    { new Guid("eedfde2c-056c-4bae-a01b-d2d03bacd1d7"), new Guid("f97ccd91-5ed3-401b-8701-89888ff12078"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1106), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("085b8b4a-a42d-4aa8-bf1a-8689924c6e46"), null, null, null },
                    { new Guid("7c638816-b8c1-4f98-8345-44271ec4bb60"), new Guid("2def0da3-01a6-427e-ba1f-4bc87d524f79"), null, new DateTimeOffset(new DateTime(2020, 9, 1, 0, 44, 36, 666, DateTimeKind.Unspecified).AddTicks(1319), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("424bee43-fe17-43e5-94ec-870080f3d33b"), null, null, null }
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
