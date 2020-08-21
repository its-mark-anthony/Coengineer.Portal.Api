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
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(6415), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(6480), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("c0962ffd-41df-4247-bcdd-672acfeb11ba"), 20, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2189), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), 18, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2185), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("40a65658-cbe2-4e36-b51d-bc83ffdb2e95"), 14, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2177), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), 12, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2173), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), 13, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2167), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("b987ef4f-76f4-49fb-a101-19a359ba19a2"), 11, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2163), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("3f5d3573-fc7e-4310-a58e-a5a2c5f67f4e"), 9, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2150), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("f22632cc-0333-4eab-9d81-644d01ddfa01"), 10, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2146), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("b9935854-20dc-4197-bb93-02de2ef2c8d6"), 19, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2181), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("b0ca582e-ac71-4530-bfb0-a4912477b3d6"), 6, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2139), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("374ad02a-f854-4e92-aedc-b8c80ebed0a6"), 7, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2135), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("effe49b4-ea53-411a-9fdd-2da0f94d52af"), 17, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2131), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("e4c3b761-7362-4a5b-949b-7e1bfe475c10"), 15, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2119), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("36f58e43-cf13-4646-8784-3447dcbee56c"), 16, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2115), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("cbd4af63-7bfa-4272-b50f-f8b47d6200d8"), 3, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2110), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("838cea61-d178-4db2-affd-39a7373fa266"), 2, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2105), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("13f89716-64ec-4e61-ab86-f0d91f99dcb1"), 1, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2044), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("f19e669e-e60c-42de-875f-5ef018ab4c23"), 8, null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 856, DateTimeKind.Unspecified).AddTicks(2143), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "positions",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "name", "type", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("b2022548-5bbe-4439-9d67-8ead4ece5a4e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(625), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("59f45bfc-bcf9-4ae7-a6b0-c554c214bed1"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(621), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("ec3c69e9-d620-4354-98ff-6e273e5b55e8"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 848, DateTimeKind.Unspecified).AddTicks(7324), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("25ab9a79-b7f7-4d99-a2da-84697cd9a377"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(590), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("d8de2167-7ede-4cb4-abfc-0fa5fe68d1b8"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7464), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7364), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7422), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("82e68437-f0a3-4fe0-b0c1-91e8704f394f"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7426), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7439), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7442), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("234957c2-69cf-439a-b6bc-d31c29d48752"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7445), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("d43275ea-38d6-4138-b6e5-c588d542b475"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7448), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("300e3033-77b3-40c2-b913-eb87c1bf1b56"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7450), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("7ba1bc48-bd41-402d-a1ef-2ce01da3d7c1"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7453), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("9af00190-f001-45b8-a0b3-da463797e534"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 858, DateTimeKind.Unspecified).AddTicks(7467), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "company_positions",
                columns: new[] { "company_id", "position_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("ec3c69e9-d620-4354-98ff-6e273e5b55e8"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(7810), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ef8fb3e4-8e61-4be7-b12e-cee5e8cf47f1"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("25ab9a79-b7f7-4d99-a2da-84697cd9a377"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(7884), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c0bf327a-2a38-4f9b-b2ef-85393d2ffbed"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("59f45bfc-bcf9-4ae7-a6b0-c554c214bed1"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(7891), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4f8f4edd-3028-4ce9-800d-843f35076064"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("b2022548-5bbe-4439-9d67-8ead4ece5a4e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 853, DateTimeKind.Unspecified).AddTicks(7895), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1cd970e3-ce09-4cdb-80ea-39ca41834603"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("234957c2-69cf-439a-b6bc-d31c29d48752"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8768), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("29a2c36e-58de-4f12-9db8-900587071fe5"), null, null, null },
                    { new Guid("234957c2-69cf-439a-b6bc-d31c29d48752"), new Guid("40a65658-cbe2-4e36-b51d-bc83ffdb2e95"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8766), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ebafa83-c0bf-41ce-9b6a-56b1777109fb"), null, null, null },
                    { new Guid("234957c2-69cf-439a-b6bc-d31c29d48752"), new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8762), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cc790833-e1fb-4079-8d0f-e07970b28566"), null, null, null },
                    { new Guid("234957c2-69cf-439a-b6bc-d31c29d48752"), new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8759), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d5ffd8c8-52e2-4004-bbac-f25c74d35f1b"), null, null, null },
                    { new Guid("234957c2-69cf-439a-b6bc-d31c29d48752"), new Guid("f19e669e-e60c-42de-875f-5ef018ab4c23"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8757), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7f32f107-53c7-463a-934b-a4b4b5d5f2e5"), null, null, null },
                    { new Guid("234957c2-69cf-439a-b6bc-d31c29d48752"), new Guid("374ad02a-f854-4e92-aedc-b8c80ebed0a6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8754), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8297b019-2f6b-49c1-aa63-cf86bc3ef00c"), null, null, null },
                    { new Guid("234957c2-69cf-439a-b6bc-d31c29d48752"), new Guid("b0ca582e-ac71-4530-bfb0-a4912477b3d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8748), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("65003574-40ba-49e7-88ee-c25d9f559994"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8742), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c64465a9-b49d-4550-8419-87bf3ba4c6e5"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("36f58e43-cf13-4646-8784-3447dcbee56c"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8740), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e97bbf7f-91b7-416e-a304-7dd8b04c6b20"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("e4c3b761-7362-4a5b-949b-7e1bfe475c10"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8737), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("748efb22-6a09-4212-bd80-75ad90f5f5d2"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8731), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b4f847a5-f767-40e3-a7ee-9badf3f4e711"), null, null, null },
                    { new Guid("d43275ea-38d6-4138-b6e5-c588d542b475"), new Guid("b0ca582e-ac71-4530-bfb0-a4912477b3d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8790), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b29f680-86ff-46df-97d0-f831f071b9ae"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("f22632cc-0333-4eab-9d81-644d01ddfa01"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8728), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e284f69-2c5e-41cd-a710-3a2b852becfe"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("3f5d3573-fc7e-4310-a58e-a5a2c5f67f4e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8726), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2627b4d8-9e24-4b35-b50d-a3b4971eaae5"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("374ad02a-f854-4e92-aedc-b8c80ebed0a6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8721), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6b0156b7-695b-4d84-aca5-da7b630ed66b"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("b0ca582e-ac71-4530-bfb0-a4912477b3d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8717), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dab51803-31d1-4d11-a966-0e7effc79602"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("c0962ffd-41df-4247-bcdd-672acfeb11ba"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8711), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b81ace86-c2f9-4943-94f5-a18633d42f44"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("b9935854-20dc-4197-bb93-02de2ef2c8d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8707), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c72825bc-2119-43ac-a387-4268e1bc7aeb"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8705), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2ddc8bab-46ee-42ab-b1c2-abce703b6524"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("effe49b4-ea53-411a-9fdd-2da0f94d52af"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8702), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("574d49d2-6e87-49b7-b700-effe6e980abc"), null, null, null },
                    { new Guid("a5cdc0eb-847d-4e49-b26a-4a2893dc715d"), new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8734), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("57408874-81b5-40c5-9996-6b18105782da"), null, null, null },
                    { new Guid("d43275ea-38d6-4138-b6e5-c588d542b475"), new Guid("374ad02a-f854-4e92-aedc-b8c80ebed0a6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8794), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("14fabae2-8c17-4a85-b566-f547be23ad55"), null, null, null },
                    { new Guid("d43275ea-38d6-4138-b6e5-c588d542b475"), new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8799), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("96804078-c59a-482d-8444-998650c92d6a"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("36f58e43-cf13-4646-8784-3447dcbee56c"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8699), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fb1de9cc-f2b7-4012-9f98-0de064591fd3"), null, null, null },
                    { new Guid("9af00190-f001-45b8-a0b3-da463797e534"), new Guid("e4c3b761-7362-4a5b-949b-7e1bfe475c10"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8837), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fc619a95-f3ad-4fd2-a021-083d1f207d6a"), null, null, null },
                    { new Guid("d8de2167-7ede-4cb4-abfc-0fa5fe68d1b8"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8832), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2cddef91-1d44-4f06-92c2-0636c3b01da0"), null, null, null },
                    { new Guid("d8de2167-7ede-4cb4-abfc-0fa5fe68d1b8"), new Guid("effe49b4-ea53-411a-9fdd-2da0f94d52af"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8829), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("deca73ef-0b69-4428-ba4e-321b21cd0c45"), null, null, null },
                    { new Guid("d8de2167-7ede-4cb4-abfc-0fa5fe68d1b8"), new Guid("36f58e43-cf13-4646-8784-3447dcbee56c"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8826), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a3c1858e-0d7c-4065-b1e0-8b4604579c8e"), null, null, null },
                    { new Guid("d8de2167-7ede-4cb4-abfc-0fa5fe68d1b8"), new Guid("e4c3b761-7362-4a5b-949b-7e1bfe475c10"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8823), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("99f62827-4302-42b5-b8b7-2aaf3c087a3a"), null, null, null },
                    { new Guid("d8de2167-7ede-4cb4-abfc-0fa5fe68d1b8"), new Guid("40a65658-cbe2-4e36-b51d-bc83ffdb2e95"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8821), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a15a876b-0328-4d1e-a057-88f9aab43271"), null, null, null },
                    { new Guid("d8de2167-7ede-4cb4-abfc-0fa5fe68d1b8"), new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8818), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aadeb0f0-8e7f-4699-bdb6-6c49b37ab36a"), null, null, null },
                    { new Guid("d8de2167-7ede-4cb4-abfc-0fa5fe68d1b8"), new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8815), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ad05af28-6a1f-4de0-9514-48ce8e465479"), null, null, null },
                    { new Guid("7ba1bc48-bd41-402d-a1ef-2ce01da3d7c1"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8869), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ec254a58-ebcd-4306-9b2f-40bdb451f87b"), null, null, null },
                    { new Guid("7ba1bc48-bd41-402d-a1ef-2ce01da3d7c1"), new Guid("effe49b4-ea53-411a-9fdd-2da0f94d52af"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8864), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("04e1ba3d-c537-4b1c-8a52-c85e5a241d5a"), null, null, null },
                    { new Guid("7ba1bc48-bd41-402d-a1ef-2ce01da3d7c1"), new Guid("36f58e43-cf13-4646-8784-3447dcbee56c"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8860), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b376542a-9892-4fe7-a176-10eaf6e833e0"), null, null, null },
                    { new Guid("7ba1bc48-bd41-402d-a1ef-2ce01da3d7c1"), new Guid("e4c3b761-7362-4a5b-949b-7e1bfe475c10"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8858), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eb50c9e8-383e-43b4-a378-e4781a27f63a"), null, null, null },
                    { new Guid("7ba1bc48-bd41-402d-a1ef-2ce01da3d7c1"), new Guid("40a65658-cbe2-4e36-b51d-bc83ffdb2e95"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8855), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0ee09592-e826-4ef3-9eb6-af23b988ef2d"), null, null, null },
                    { new Guid("7ba1bc48-bd41-402d-a1ef-2ce01da3d7c1"), new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8853), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ce80662-1762-4a16-a62d-4fa4f09193ca"), null, null, null },
                    { new Guid("7ba1bc48-bd41-402d-a1ef-2ce01da3d7c1"), new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8849), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dfa76c8b-5b16-4171-9c23-9312dc1a69ee"), null, null, null },
                    { new Guid("300e3033-77b3-40c2-b913-eb87c1bf1b56"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8781), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bfcfa36a-ce2b-4266-9e46-1b569bcef21f"), null, null, null },
                    { new Guid("300e3033-77b3-40c2-b913-eb87c1bf1b56"), new Guid("374ad02a-f854-4e92-aedc-b8c80ebed0a6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8776), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("92a6e8c9-3d6a-400e-8322-1fcf9eb45a73"), null, null, null },
                    { new Guid("300e3033-77b3-40c2-b913-eb87c1bf1b56"), new Guid("b0ca582e-ac71-4530-bfb0-a4912477b3d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8773), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("547a808a-ab62-42f0-bcc9-0516eade0e60"), null, null, null },
                    { new Guid("d43275ea-38d6-4138-b6e5-c588d542b475"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8808), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("27f17ec2-6ac6-4160-8ca1-ea81aa80c3fe"), null, null, null },
                    { new Guid("d43275ea-38d6-4138-b6e5-c588d542b475"), new Guid("40a65658-cbe2-4e36-b51d-bc83ffdb2e95"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8805), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3386d60-d80a-41bf-8497-ae40901448a7"), null, null, null },
                    { new Guid("d43275ea-38d6-4138-b6e5-c588d542b475"), new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8802), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cf616319-4ce4-435a-8903-b78941c3001f"), null, null, null },
                    { new Guid("d43275ea-38d6-4138-b6e5-c588d542b475"), new Guid("f19e669e-e60c-42de-875f-5ef018ab4c23"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8796), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2c659a58-9365-45d4-8b0e-1c5e30e0442c"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("e4c3b761-7362-4a5b-949b-7e1bfe475c10"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8696), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("48d07d91-f4a8-46a8-a8cb-b11ff5b01932"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8689), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5fca3631-4245-4fa9-abd6-f152c39908de"), null, null, null },
                    { new Guid("9af00190-f001-45b8-a0b3-da463797e534"), new Guid("36f58e43-cf13-4646-8784-3447dcbee56c"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8842), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a5888f65-d28d-4a1d-b795-c3d86ecce828"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("cbd4af63-7bfa-4272-b50f-f8b47d6200d8"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8595), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5f70f05b-1999-40f6-afe9-5e8b349d17ed"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("838cea61-d178-4db2-affd-39a7373fa266"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8592), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ba7d77ae-5cf3-47d5-8a80-eb5a13a60410"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("13f89716-64ec-4e61-ab86-f0d91f99dcb1"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8587), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("adc926df-1b20-4fe9-b5c0-c9fa40f8e843"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("c0962ffd-41df-4247-bcdd-672acfeb11ba"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8430), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7b527ac9-4ffd-41fc-ad15-0acd313d5229"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("b9935854-20dc-4197-bb93-02de2ef2c8d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8426), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ffe54514-3a54-4be6-9572-a7bc1fc0cbf4"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8e0435d2-3f2e-4678-b7f1-eaf4a96d3e23"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("effe49b4-ea53-411a-9fdd-2da0f94d52af"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8418), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e4908f68-1328-447d-a7dd-3f97296c0787"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("36f58e43-cf13-4646-8784-3447dcbee56c"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8409), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fc7eff1e-7896-46c2-b043-5f220ffaa3a6"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("e4c3b761-7362-4a5b-949b-7e1bfe475c10"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8406), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("387aa6c3-e49f-4009-b1b0-18f6b719a618"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("40a65658-cbe2-4e36-b51d-bc83ffdb2e95"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8403), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("72220b27-6258-43c7-a61e-59ea9710fa91"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8401), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("713a4ea3-26af-435a-80f8-2901dbbffd96"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8398), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("03678608-8c8d-436b-ae59-8d493478316c"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("b987ef4f-76f4-49fb-a101-19a359ba19a2"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8394), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("da5d51a9-15e0-4de7-9310-6fdc4559f507"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("f22632cc-0333-4eab-9d81-644d01ddfa01"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8386), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dbaee746-0eff-4819-a901-ab6bce0919d9"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("3f5d3573-fc7e-4310-a58e-a5a2c5f67f4e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8383), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("55242955-40d5-4dc3-aaf6-0e1e7ef82fdd"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("f19e669e-e60c-42de-875f-5ef018ab4c23"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8380), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5733a79b-48dc-489f-91a9-5e681e4a6521"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("374ad02a-f854-4e92-aedc-b8c80ebed0a6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8375), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c890492a-130d-43f9-afcc-761af4ef2390"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("b0ca582e-ac71-4530-bfb0-a4912477b3d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8372), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8afc9acd-612a-42f6-bf91-4c4177627537"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("cbd4af63-7bfa-4272-b50f-f8b47d6200d8"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8368), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0894f40f-8910-4f9c-a412-018aba55ccc6"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("838cea61-d178-4db2-affd-39a7373fa266"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8364), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8f115a5a-6279-4c7a-af4c-04391d4a370f"), null, null, null },
                    { new Guid("e516d815-deca-4716-a743-57c9bbeee28f"), new Guid("13f89716-64ec-4e61-ab86-f0d91f99dcb1"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8301), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d97e0195-6f76-4f15-b5fc-6775fb104037"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("b0ca582e-ac71-4530-bfb0-a4912477b3d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8598), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("62b88e15-87d9-4158-b69d-d97eddae1c0d"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("40a65658-cbe2-4e36-b51d-bc83ffdb2e95"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8692), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("db578991-0208-449b-a4ce-7d8b0fd584c6"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("374ad02a-f854-4e92-aedc-b8c80ebed0a6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8601), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("34070bc7-6f57-4619-a949-4cd4b140ee3d"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("3f5d3573-fc7e-4310-a58e-a5a2c5f67f4e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8610), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7517ab57-fd7a-4716-b1dd-44be46ff8518"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8687), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2ff06139-acc3-4e54-a76b-c4281672e3be"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("b987ef4f-76f4-49fb-a101-19a359ba19a2"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8679), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("59cfa6b9-d5ba-4430-9ae6-6292731d1d1f"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("f22632cc-0333-4eab-9d81-644d01ddfa01"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8676), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("76968714-b6d5-4d91-a663-bc2ac6ce44ac"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("3f5d3573-fc7e-4310-a58e-a5a2c5f67f4e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8673), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0b1fbd71-ff55-4375-b44d-0cfa99becbf9"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("f19e669e-e60c-42de-875f-5ef018ab4c23"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8671), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1aadda86-9397-4a9e-9f69-2a6454466844"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("374ad02a-f854-4e92-aedc-b8c80ebed0a6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8667), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8f32ebfb-852e-4b9e-ad15-032ab5d69d4e"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("b0ca582e-ac71-4530-bfb0-a4912477b3d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8662), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e776bad5-3d5e-4abe-aebd-805673b6f444"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("cbd4af63-7bfa-4272-b50f-f8b47d6200d8"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8659), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2f3969f7-d741-4f8e-ac6e-f5dc3b568eb4"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("838cea61-d178-4db2-affd-39a7373fa266"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8657), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b8706cdf-9dc8-4951-b5e8-242898b4ca28"), null, null, null },
                    { new Guid("55583be5-ef58-49f0-89af-2ac0b85e25e9"), new Guid("13f89716-64ec-4e61-ab86-f0d91f99dcb1"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8653), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d06549eb-ac01-45cd-8374-f127c408e08b"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("c0962ffd-41df-4247-bcdd-672acfeb11ba"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8644), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("49e5f9a4-29ae-4ff6-8935-46ecca157eb4"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("b9935854-20dc-4197-bb93-02de2ef2c8d6"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8640), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("28b430f0-6aab-4ad2-9b1c-8a9aeb17bba2"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8638), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("79e3a18a-ab44-49e0-888a-e9a0fed7e3cb"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("effe49b4-ea53-411a-9fdd-2da0f94d52af"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8635), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ca48b5c1-c063-44dc-b4e1-19f1edadcf46"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("36f58e43-cf13-4646-8784-3447dcbee56c"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8630), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b998a97e-48a4-404c-a27c-d201734c7fe4"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("e4c3b761-7362-4a5b-949b-7e1bfe475c10"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8627), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8630f2b-f0a0-4e82-9fb8-271b08fab94c"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("40a65658-cbe2-4e36-b51d-bc83ffdb2e95"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8625), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d517123b-a02b-460b-af82-b2e5381e0e4e"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("70d5cc84-1162-4f85-8d29-e940252f39b9"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8622), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("176d6e2f-95e3-415a-be60-da8ab10e36af"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("a2b8b1e1-006c-44ec-9520-4fa7e59e3ab3"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8619), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("03c37883-4b2a-456e-a9e6-1989167b45b4"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("b987ef4f-76f4-49fb-a101-19a359ba19a2"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8616), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a20cc60c-582a-4584-98c2-b013b5c2033f"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("f22632cc-0333-4eab-9d81-644d01ddfa01"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8613), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("296cb35d-a6e1-43d3-909f-b60b09d4baa9"), null, null, null },
                    { new Guid("27a3ece3-7fc7-407e-a3e2-89f5e8430aa8"), new Guid("f19e669e-e60c-42de-875f-5ef018ab4c23"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8605), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9466031d-5769-4177-a9fa-520df8caa65d"), null, null, null },
                    { new Guid("9af00190-f001-45b8-a0b3-da463797e534"), new Guid("bb6362b8-5506-4bae-9482-d663a135454e"), null, new DateTimeOffset(new DateTime(2020, 8, 20, 1, 18, 59, 859, DateTimeKind.Unspecified).AddTicks(8845), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("16b50d17-a59f-4529-8be0-b00d0f2da4f9"), null, null, null }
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
