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
                name: "module_templates",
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
                    table.PrimaryKey("pk_module_templates", x => x.id);
                    table.ForeignKey(
                        name: "FK_module_templates_modules_module_id",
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
                name: "module_template_column_groups",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    module_template_id = table.Column<Guid>(nullable: false),
                    display_order = table.Column<int>(nullable: false),
                    name = table.Column<string>(nullable: true),
                    type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_module_template_column_groups", x => x.id);
                    table.ForeignKey(
                        name: "FK_module_template_column_groups_module_templates_module_templ~",
                        column: x => x.module_template_id,
                        principalTable: "module_templates",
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
                    module_template_id = table.Column<Guid>(nullable: false)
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
                        name: "FK_reports_module_templates_module_template_id",
                        column: x => x.module_template_id,
                        principalTable: "module_templates",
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
                name: "module_template_columns",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    display_order = table.Column<int>(nullable: false),
                    module_template_group_id = table.Column<Guid>(nullable: false),
                    column_id = table.Column<Guid>(nullable: false),
                    @operator = table.Column<int>(name: "operator", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_module_template_columns", x => x.id);
                    table.ForeignKey(
                        name: "FK_module_template_columns_columns_column_id",
                        column: x => x.column_id,
                        principalTable: "columns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_module_template_columns_module_template_column_groups_modul~",
                        column: x => x.module_template_group_id,
                        principalTable: "module_template_column_groups",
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
                name: "report_column_groups",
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
                    display_order = table.Column<int>(nullable: false),
                    name = table.Column<string>(nullable: true),
                    type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_column_groups", x => x.id);
                    table.ForeignKey(
                        name: "FK_report_column_groups_reports_report_id",
                        column: x => x.report_id,
                        principalTable: "reports",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "report_filter_column_groups",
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
                    display_order = table.Column<int>(nullable: false),
                    name = table.Column<string>(nullable: true),
                    type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_filter_column_groups", x => x.id);
                    table.ForeignKey(
                        name: "FK_report_filter_column_groups_reports_report_id",
                        column: x => x.report_id,
                        principalTable: "reports",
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
                    display_order = table.Column<int>(nullable: false),
                    report_column_group_id = table.Column<Guid>(nullable: false),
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
                        name: "FK_report_columns_report_column_groups_report_column_group_id",
                        column: x => x.report_column_group_id,
                        principalTable: "report_column_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "report_filters",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    display_order = table.Column<int>(nullable: false),
                    report_filter_group_id = table.Column<Guid>(nullable: false),
                    column_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_filters", x => x.id);
                    table.ForeignKey(
                        name: "FK_report_filters_columns_column_id",
                        column: x => x.column_id,
                        principalTable: "columns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_report_filters_report_filter_column_groups_report_filter_gr~",
                        column: x => x.report_filter_group_id,
                        principalTable: "report_filter_column_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "companies",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 321, DateTimeKind.Unspecified).AddTicks(2612), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 321, DateTimeKind.Unspecified).AddTicks(2662), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("797e7dc5-7967-46ea-bc86-0fc791268367"), 26, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(987), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Positions", "PositionManage", null, null, null },
                    { new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), 24, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(983), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Positions", "PositionView", null, null, null },
                    { new Guid("625cfbb9-a26b-41f1-b9cd-2d98d578fd9a"), 25, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(980), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Positions", "PositionEdit", null, null, null },
                    { new Guid("e8d9d53d-a631-4760-8a41-aa3507870dd4"), 23, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(977), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Departments", "DepartmentManage", null, null, null },
                    { new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), 21, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(974), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Departments", "DepartmentView", null, null, null },
                    { new Guid("c57b739e-7f1d-4ad8-9bdb-6d0b4aa92d16"), 22, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(968), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Departments", "DepartmentEdit", null, null, null },
                    { new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), 18, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(961), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("399604bd-bb51-4af5-a89e-506c1ace34bf"), 19, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(958), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("e5d8769f-119c-4ec0-bb1e-c56f337bb810"), 14, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(955), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), 12, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(951), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), 13, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(948), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("4f222dbe-df42-40c4-bdbe-e485599939e5"), 11, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(944), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("2228d9ee-eb32-4048-b51e-562bdc4b27ed"), 20, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(965), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("e15c2f3d-0f12-48bf-bdaf-ce4c11e513fb"), 10, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(935), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("6725f269-6daa-4527-bbeb-8ba3749311f3"), 8, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(932), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("ce48cf50-20f4-46af-928f-bf1fce535598"), 6, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(928), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("5c23e3ca-74af-46b8-8e83-3305ba026c46"), 7, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(925), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("e56c4d17-3091-470e-8f40-85f015a0078c"), 17, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(922), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("434466b9-2793-444c-b211-cdaa0642e4e1"), 15, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(918), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("5703689b-dda9-43ba-b835-10c10e6fb2ad"), 16, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(915), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("5d896604-b984-4d56-b90b-06e9d03902e4"), 3, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(905), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("fee2a8f4-5a16-444f-ae6b-cb59b9f09213"), 2, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(901), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("850004a2-ae15-4804-888b-571abb62743b"), 1, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(897), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("4c55b965-c210-4abc-91cd-4cffa9e024c0"), 5, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(885), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Users Data and assign roles and permission to user", "UserManage", null, null, null },
                    { new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), 4, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(830), new TimeSpan(0, 0, 0, 0, 0)), null, "Can edit its own user profile", "UserEdit", null, null, null },
                    { new Guid("c8b86c0c-2958-4a58-8276-f1232dc9c98b"), 9, null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 324, DateTimeKind.Unspecified).AddTicks(939), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "positions",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "name", "type", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("d8a965d0-8685-4d1f-a9c7-e9fefd38f1fd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 320, DateTimeKind.Unspecified).AddTicks(7086), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("b869b65e-8102-4475-bcb2-0e13beb03fd8"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 320, DateTimeKind.Unspecified).AddTicks(7083), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("b01406b2-cf1d-41af-9991-f3e414a6bac3"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 317, DateTimeKind.Unspecified).AddTicks(1632), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("6eeddd8e-cb70-4e4c-9d4b-476e05ad7ac4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 320, DateTimeKind.Unspecified).AddTicks(7055), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6864), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6760), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6836), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("b590ac0c-6e62-4378-8cd5-d2b18454ff1e"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6840), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6849), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6852), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6854), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6857), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("39ce95f2-3ec4-44cb-9308-1bd86b1b2351"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6859), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6862), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("52a0ac7c-b573-4fae-a637-8de82c6972c7"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 326, DateTimeKind.Unspecified).AddTicks(6866), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "company_positions",
                columns: new[] { "company_id", "position_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("b01406b2-cf1d-41af-9991-f3e414a6bac3"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 321, DateTimeKind.Unspecified).AddTicks(3949), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d39374a4-74ec-40e9-90f5-0cf4a68b773d"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("6eeddd8e-cb70-4e4c-9d4b-476e05ad7ac4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 321, DateTimeKind.Unspecified).AddTicks(4018), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("57e0717a-e70d-4aef-86c4-24d60e17626f"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("b869b65e-8102-4475-bcb2-0e13beb03fd8"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 321, DateTimeKind.Unspecified).AddTicks(4025), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b6197170-c31c-4359-b617-506444b75ef4"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("d8a965d0-8685-4d1f-a9c7-e9fefd38f1fd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 321, DateTimeKind.Unspecified).AddTicks(4029), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66b60101-3ca9-4733-888e-b2cec9679756"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7040), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e1391754-501b-45c9-ba2c-8bbefca03c5b"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("ce48cf50-20f4-46af-928f-bf1fce535598"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7044), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4c586f36-f923-49f9-8495-a92630ef5197"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("5c23e3ca-74af-46b8-8e83-3305ba026c46"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7046), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ef089716-3b57-4df9-9e28-bfcb193bbbc9"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("6725f269-6daa-4527-bbeb-8ba3749311f3"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7049), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("349090ee-6d0a-4080-ae17-d23e45aca6d3"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7051), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5b127c58-e1de-4548-ae19-73f37470f59a"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7055), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d53552ea-c64b-42bd-875e-09a3f4c985de"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("e5d8769f-119c-4ec0-bb1e-c56f337bb810"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7059), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("facc55d9-6f95-415c-9395-fc7321974106"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7064), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("06bc0a4d-137b-4bf9-81e0-9bbc9aeb5e89"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7035), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a5c1ec16-0e5a-4d16-a280-0eb82a8c3be9"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7067), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("45140a91-b779-49c6-983c-e3935f1a8bd5"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7097), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2a0f7dc4-6667-4d50-9c18-cf3d01ac5a4c"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("ce48cf50-20f4-46af-928f-bf1fce535598"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7100), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09e5ad0d-4ba4-4249-b651-89b5d5a9d456"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("5c23e3ca-74af-46b8-8e83-3305ba026c46"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7103), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cb1b866b-2999-473f-8cb0-007d0919e9dc"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("6725f269-6daa-4527-bbeb-8ba3749311f3"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7106), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5cf230de-46f0-49cf-8620-7a166ba73095"), null, null, null },
                    { new Guid("757b19ce-1ab7-4e6a-8b18-28b50ab35595"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7062), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3a168497-2df7-4802-82d9-c2ab2ae06e2c"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7032), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("690182a1-a399-4960-a464-699d1b8d048a"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("5703689b-dda9-43ba-b835-10c10e6fb2ad"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7025), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c34ea4a7-311c-4f9e-9a54-a62f3c99a45e"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7108), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a90d8af6-b2eb-4ea1-a867-1da3caefca35"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6978), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b747c9dc-a3a1-4fdb-9e2a-efd779cd9abb"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("c57b739e-7f1d-4ad8-9bdb-6d0b4aa92d16"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6980), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9fcb4639-226e-40cd-a2e3-509370746cf6"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("e8d9d53d-a631-4760-8a41-aa3507870dd4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6982), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("52d28497-1969-4d0e-8942-6f279a3e4ed4"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6985), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f5e0fd21-9114-4618-988a-7b2ac7ec5079"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("625cfbb9-a26b-41f1-b9cd-2d98d578fd9a"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6987), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("53444a9a-5ec7-4cd1-b2e7-058c78f9ccc3"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("797e7dc5-7967-46ea-bc86-0fc791268367"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6990), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f850a57c-c905-4bde-a550-4d0ea95327a4"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7028), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("60d8abc6-63d3-41f1-beb0-d17720846628"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7000), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dcbe5a5c-5957-4eeb-b4d7-edb8b771fc75"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("5c23e3ca-74af-46b8-8e83-3305ba026c46"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7008), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a40e3dde-ad8e-4ade-86da-c10fc9863ee2"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("c8b86c0c-2958-4a58-8276-f1232dc9c98b"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7011), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1bda6080-31a8-4269-a1e3-c2bca0aa13bb"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("e15c2f3d-0f12-48bf-bdaf-ce4c11e513fb"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7013), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("615829ea-dc18-494a-9f1c-2ac2f9d6b08d"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7017), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("03edee8d-cb97-40d7-a1bd-61965fe1fefc"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7020), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e51c9b7c-12de-4190-953a-94eea760456e"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("434466b9-2793-444c-b211-cdaa0642e4e1"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7022), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6ae6759f-0e8c-41a0-b4e6-312c11f50b27"), null, null, null },
                    { new Guid("e0b20416-08e3-40e1-9025-cb788e0d7d9d"), new Guid("ce48cf50-20f4-46af-928f-bf1fce535598"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7003), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("703a636d-ba98-48d8-b111-e24cba6b0dee"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7112), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("730fc3e5-c594-4a79-bb4c-566fe9737b77"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7118), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ec8e131f-c0e4-4cd4-90f0-f2089cb2f2b0"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("2228d9ee-eb32-4048-b51e-562bdc4b27ed"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6973), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0e866318-e878-402b-adeb-1f7538360b1e"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7129), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("343ac5ec-7e9d-4565-8393-f59a0a92e28b"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7133), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f4dcddd0-3f7c-45bb-b4a7-db7be171bc0c"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7135), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d52c85ec-9a1a-4443-8bb6-ab8db5f28753"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("e5d8769f-119c-4ec0-bb1e-c56f337bb810"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7138), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e2cd2abd-e967-4223-98b5-4ecc53797b89"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("434466b9-2793-444c-b211-cdaa0642e4e1"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7142), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6e72e2e4-de7d-4871-bb11-d04aba85cfa1"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("5703689b-dda9-43ba-b835-10c10e6fb2ad"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7145), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80f16910-5d8b-4544-94ff-0be594bc7413"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7213), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f51177dc-397a-48f7-bd23-a4c8bffb8405"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("e56c4d17-3091-470e-8f40-85f015a0078c"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7148), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e910bd1e-f04e-46b3-8e8c-fe42ddac66c7"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7153), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("26c661c9-8c2f-4279-9219-39442e1df59b"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7156), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1d710097-b184-4c54-a924-74ec0e901197"), null, null, null },
                    { new Guid("52a0ac7c-b573-4fae-a637-8de82c6972c7"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7161), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("77a032ce-947c-4b69-a29b-3c0ec11e7513"), null, null, null },
                    { new Guid("52a0ac7c-b573-4fae-a637-8de82c6972c7"), new Guid("434466b9-2793-444c-b211-cdaa0642e4e1"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7165), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6558d118-bdba-45b7-9ea4-40ad1f22db72"), null, null, null },
                    { new Guid("52a0ac7c-b573-4fae-a637-8de82c6972c7"), new Guid("5703689b-dda9-43ba-b835-10c10e6fb2ad"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7169), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15d46ec5-0fd6-4fe6-ac39-594fe524f4d2"), null, null, null },
                    { new Guid("52a0ac7c-b573-4fae-a637-8de82c6972c7"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7172), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c8f95fd9-c0e7-43fb-9882-cacb4dd63c38"), null, null, null },
                    { new Guid("444c8fcd-3430-4a31-a4f2-5ab335752b1a"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7151), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("44f63bdc-85ae-420d-be8d-40d2c76bf46b"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("e5d8769f-119c-4ec0-bb1e-c56f337bb810"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7116), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("691b51bc-f8f5-4d11-8ce2-8c0c241096e0"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7210), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("04131d0f-a6e7-4a40-ac4d-a8f47a097860"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("e56c4d17-3091-470e-8f40-85f015a0078c"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7205), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("671b0c04-aab2-4e22-8c94-30f6504765c6"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7121), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("79e4aaaa-7dc4-4d25-9c57-e0dbc590d044"), null, null, null },
                    { new Guid("df160139-30e5-42cb-8bbe-415d7dd846d1"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7124), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2111311a-1838-4a13-b2f2-f72cd2bbd7bb"), null, null, null },
                    { new Guid("39ce95f2-3ec4-44cb-9308-1bd86b1b2351"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7072), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1b4a5b6c-160c-40fc-8a8a-a09e881aeaf0"), null, null, null },
                    { new Guid("39ce95f2-3ec4-44cb-9308-1bd86b1b2351"), new Guid("ce48cf50-20f4-46af-928f-bf1fce535598"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7075), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c74e3ac4-b222-4a29-8d63-49d063a4dd25"), null, null, null },
                    { new Guid("39ce95f2-3ec4-44cb-9308-1bd86b1b2351"), new Guid("5c23e3ca-74af-46b8-8e83-3305ba026c46"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7078), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c5a07e3c-2ae2-4e9d-84aa-499f0609c56f"), null, null, null },
                    { new Guid("39ce95f2-3ec4-44cb-9308-1bd86b1b2351"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7080), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8b1699bb-d099-4a6f-8d7b-3cde5a22dda9"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7207), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("af7c7b45-ffec-4831-8473-b59909b3f0d6"), null, null, null },
                    { new Guid("39ce95f2-3ec4-44cb-9308-1bd86b1b2351"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7085), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e2d2ccbe-5935-47f6-bff8-18c7bbc4024d"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7182), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d4bce4de-fcb8-4667-b683-8b39c2f9857e"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7185), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2d605cb0-6a1c-488e-9a80-0a3e3e108d0e"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7188), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e22c3b74-5bb3-4e92-88da-5adb5bbe4cde"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("e5d8769f-119c-4ec0-bb1e-c56f337bb810"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7190), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4bf812fd-0524-45d7-a72e-e76f9d816444"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("434466b9-2793-444c-b211-cdaa0642e4e1"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7194), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("97836b69-6647-4486-9d68-04395032caf6"), null, null, null },
                    { new Guid("af211b7e-2fe0-4c89-8c2a-3005c5cd7a79"), new Guid("5703689b-dda9-43ba-b835-10c10e6fb2ad"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7198), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("901674b7-10b8-40b3-9f55-4d722060ec1b"), null, null, null },
                    { new Guid("39ce95f2-3ec4-44cb-9308-1bd86b1b2351"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7088), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c705b0ab-745e-41e8-9e9a-9d7229dd26b9"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("399604bd-bb51-4af5-a89e-506c1ace34bf"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6971), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("09da5d34-74fa-461e-8a1c-817dc0565ef5"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("e56c4d17-3091-470e-8f40-85f015a0078c"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6965), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5082986d-4c1b-4f1a-b85c-0b0ce21a79b4"), null, null, null },
                    { new Guid("52a0ac7c-b573-4fae-a637-8de82c6972c7"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7174), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("52634d5a-ea26-407c-8133-f738ea1df2b7"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("399604bd-bb51-4af5-a89e-506c1ace34bf"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6593), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0b15997b-882f-4f97-9364-1d3ad53d9b2d"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("2228d9ee-eb32-4048-b51e-562bdc4b27ed"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6595), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2a08023f-db6a-4991-8331-3cda275c794e"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6598), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7d12ba8c-7695-4097-87c0-e704f0df5c5b"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("c57b739e-7f1d-4ad8-9bdb-6d0b4aa92d16"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6601), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ccf86e7f-830d-474f-9382-8e5b24458fe4"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("e8d9d53d-a631-4760-8a41-aa3507870dd4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6603), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3ed999cc-a988-404a-93ee-3464ff4b1db5"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6606), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("76cc34e8-454b-456b-a423-d723ee1d3293"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6590), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f9f01cdd-1774-4591-b6e2-806e4a5b7fc5"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("625cfbb9-a26b-41f1-b9cd-2d98d578fd9a"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6611), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9666cd6e-12ca-499d-9539-440e5a768a4c"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("850004a2-ae15-4804-888b-571abb62743b"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6780), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("11c7f59d-d7e8-485a-9c15-cd035deea9d3"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("fee2a8f4-5a16-444f-ae6b-cb59b9f09213"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6785), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5af3e937-1aa8-4b47-b143-7612c7262d82"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("5d896604-b984-4d56-b90b-06e9d03902e4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6787), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("614bbeaf-f9d2-487c-b061-bdc4e20dae04"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6790), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a7c5be32-3d39-4dd5-86b7-7386bf52d992"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("4c55b965-c210-4abc-91cd-4cffa9e024c0"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6793), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9bfe9f91-5ae9-4050-b976-55751ecdc005"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("ce48cf50-20f4-46af-928f-bf1fce535598"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6796), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c2e6d481-23f9-4cd8-ab76-739175ff4222"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("797e7dc5-7967-46ea-bc86-0fc791268367"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6614), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("29f82fcc-212b-4a75-ab7f-b16301b459b5"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("5c23e3ca-74af-46b8-8e83-3305ba026c46"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6802), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("110795ef-1f5f-4065-bc3e-6021ee329ac5"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("e56c4d17-3091-470e-8f40-85f015a0078c"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6586), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8199123-c45a-4d9b-bb39-1fa079256641"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("434466b9-2793-444c-b211-cdaa0642e4e1"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6578), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6a8e386a-b615-4059-8040-488781e1d332"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("850004a2-ae15-4804-888b-571abb62743b"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6387), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b7a1328d-2eec-40d5-b725-26f8392199d4"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("fee2a8f4-5a16-444f-ae6b-cb59b9f09213"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6525), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bea1fc50-2fa0-4eb7-96c4-eab770e53140"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("5d896604-b984-4d56-b90b-06e9d03902e4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6531), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5a54a83f-a9db-45ff-a47b-5de87635bbcb"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6534), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9d6d650f-6c22-47ce-940f-9314ef5d2c8a"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("4c55b965-c210-4abc-91cd-4cffa9e024c0"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6537), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aa8cc8c5-dd72-492e-8b28-c72b7745bb39"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("ce48cf50-20f4-46af-928f-bf1fce535598"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6548), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1497bf94-7a83-4596-80da-b8f10eff56eb"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("5703689b-dda9-43ba-b835-10c10e6fb2ad"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6581), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("15e31d3f-fbb8-4021-a1a9-e3958f01f5fd"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("5c23e3ca-74af-46b8-8e83-3305ba026c46"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6551), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6e527d74-a440-4d4e-88d1-1dd5fca855b8"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("c8b86c0c-2958-4a58-8276-f1232dc9c98b"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6560), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7b6ad8bf-bb68-4ec9-9bb4-65d5df6ee5ef"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("e15c2f3d-0f12-48bf-bdaf-ce4c11e513fb"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6564), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a51726ed-7100-4ee8-9af2-ba1a19af2609"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("4f222dbe-df42-40c4-bdbe-e485599939e5"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6567), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c602b894-ac18-4dc9-9e57-8ae710ca6c86"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6570), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c40bbf04-2a35-4b7e-b5b4-6fbaace34386"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6572), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0fa7f5ab-7981-4dcd-869e-1929d9ebaaf3"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("e5d8769f-119c-4ec0-bb1e-c56f337bb810"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6575), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("64f7c810-6ab9-4c40-ac7f-554889cf0ca8"), null, null, null },
                    { new Guid("bb2cc27d-1415-4a8d-b683-ecd1711578ce"), new Guid("6725f269-6daa-4527-bbeb-8ba3749311f3"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6554), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3524db5c-80bd-4676-8b7f-01cc7cfae33a"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6969), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("86fc2a60-f635-4765-a159-50b467e7e7d7"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("6725f269-6daa-4527-bbeb-8ba3749311f3"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6805), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c79dc59e-30e1-4159-914f-8a85d37fb1ae"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("e15c2f3d-0f12-48bf-bdaf-ce4c11e513fb"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6811), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1b80cc35-b7ce-4b5a-b988-0a52a0802471"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("5d896604-b984-4d56-b90b-06e9d03902e4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6926), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6f47c1d2-80ec-4b33-ac7b-d84c5815eba9"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("44034b52-502d-4b0a-80dc-0eb2af74cfbe"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6929), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6b1b10a6-ac99-4a74-8206-4b45d1ee82df"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("4c55b965-c210-4abc-91cd-4cffa9e024c0"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6933), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("386ca015-17bb-40b5-98b3-48178909e0d4"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("ce48cf50-20f4-46af-928f-bf1fce535598"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6936), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ac2b81a-83e7-4832-b301-3579a4179ba7"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("5c23e3ca-74af-46b8-8e83-3305ba026c46"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6939), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f2ebd01a-f9bc-47f7-a545-6c71b9047ff9"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("6725f269-6daa-4527-bbeb-8ba3749311f3"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6941), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f3fa5c9f-dabe-4ddf-8f0a-96fa762151a2"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("fee2a8f4-5a16-444f-ae6b-cb59b9f09213"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6924), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("866fa9d0-4aaa-4222-b5ec-ddb5d703c2e3"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("c8b86c0c-2958-4a58-8276-f1232dc9c98b"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6944), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ce91e1de-5f08-4f23-95ef-c4d94f81cf1c"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("4f222dbe-df42-40c4-bdbe-e485599939e5"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6949), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("07063837-8857-4c50-91c9-2ae850e40c0b"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6952), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e7139c97-428d-4b2a-9cce-72bd7f958500"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6956), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("763dc84d-f3cc-4c39-a6a1-eacab06c3e4e"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("e5d8769f-119c-4ec0-bb1e-c56f337bb810"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6958), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("20109105-54a1-4167-a8b0-fb6bae9de1fa"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("434466b9-2793-444c-b211-cdaa0642e4e1"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6961), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a577f3fa-7e3a-425e-855e-e4904b28d628"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("5703689b-dda9-43ba-b835-10c10e6fb2ad"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6963), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eaecad37-d868-4faa-bf42-b379c4e2aec1"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("e15c2f3d-0f12-48bf-bdaf-ce4c11e513fb"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6947), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eff605bf-5009-488d-a720-403c0834d500"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("c8b86c0c-2958-4a58-8276-f1232dc9c98b"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6807), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1200273f-86db-4034-9267-5ca0fed19050"), null, null, null },
                    { new Guid("6b9bad3a-7324-47b5-bbdc-3816f5f251cd"), new Guid("850004a2-ae15-4804-888b-571abb62743b"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6920), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("53a2a968-0cdc-4331-9c10-c5b685a193f9"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("625cfbb9-a26b-41f1-b9cd-2d98d578fd9a"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6857), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("78ef743f-523c-4278-9933-946e9472db45"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("4f222dbe-df42-40c4-bdbe-e485599939e5"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6814), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a082cbe8-c403-422c-a39b-e6564fbd047c"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("63eb5cba-70ed-4580-8b9d-1265ad5965bc"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6816), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("01883f6f-d048-483c-a785-df4599fcedae"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("1cfd5983-e492-44e1-aea7-6c141e4e16d2"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6819), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f6ea5372-a25f-4fe2-b45b-3928193ed5a5"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("e5d8769f-119c-4ec0-bb1e-c56f337bb810"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6821), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b50a4db-fb1f-46d8-b349-ba427d60c253"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("434466b9-2793-444c-b211-cdaa0642e4e1"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6826), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6123283a-dc65-4253-bd9c-9143b97e4a97"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("5703689b-dda9-43ba-b835-10c10e6fb2ad"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6828), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7fdaedb1-9a5b-4712-bbaf-52b37d6b4be6"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("797e7dc5-7967-46ea-bc86-0fc791268367"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6860), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1256fcca-18e4-46f1-aa3a-314c09f14c2a"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("e56c4d17-3091-470e-8f40-85f015a0078c"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6831), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("073e84bf-a661-4ba1-ae5d-5a1f8479c789"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("399604bd-bb51-4af5-a89e-506c1ace34bf"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6840), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("36da8a7f-5b46-4f56-a997-078e399591af"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("2228d9ee-eb32-4048-b51e-562bdc4b27ed"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6843), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6162e356-1a08-4138-8afb-0e518af65863"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("12beb2c7-1a84-4599-bc02-422ac0383b42"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6845), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("57614d81-1d63-4748-94a1-4e66c8f48541"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("c57b739e-7f1d-4ad8-9bdb-6d0b4aa92d16"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6848), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("31bccfa4-eba2-4284-b5f5-b2e0e27bacc7"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("e8d9d53d-a631-4760-8a41-aa3507870dd4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6852), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("29e102a2-b62e-4aff-8b35-b2a6761fcf72"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6855), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cf809e9c-99d5-493e-a675-a3a9f0dca2be"), null, null, null },
                    { new Guid("8713139f-fd4e-453d-a0c9-bc7a2cdf6b81"), new Guid("e5c472e9-165d-45fe-9c0a-4583f6a7d1f4"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(6838), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("47d33b3b-3320-4ec3-bfda-6b3926c72f96"), null, null, null },
                    { new Guid("52a0ac7c-b573-4fae-a637-8de82c6972c7"), new Guid("7df90517-e885-4654-a915-8fb496d7ffcd"), null, new DateTimeOffset(new DateTime(2020, 9, 23, 1, 42, 44, 327, DateTimeKind.Unspecified).AddTicks(7177), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c955580a-f97e-46c6-a8ff-953500cda0de"), null, null, null }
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
                name: "ix_module_template_column_groups_module_template_id",
                table: "module_template_column_groups",
                column: "module_template_id");

            migrationBuilder.CreateIndex(
                name: "ix_module_template_columns_column_id",
                table: "module_template_columns",
                column: "column_id");

            migrationBuilder.CreateIndex(
                name: "ix_module_template_columns_module_template_group_id",
                table: "module_template_columns",
                column: "module_template_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_module_templates_module_id",
                table: "module_templates",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "ix_project_managers_user_id",
                table: "project_managers",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_report_column_groups_report_id",
                table: "report_column_groups",
                column: "report_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_columns_column_id",
                table: "report_columns",
                column: "column_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_columns_report_column_group_id",
                table: "report_columns",
                column: "report_column_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_filter_column_groups_report_id",
                table: "report_filter_column_groups",
                column: "report_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_filters_column_id",
                table: "report_filters",
                column: "column_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_filters_report_filter_group_id",
                table: "report_filters",
                column: "report_filter_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_reports_module_id",
                table: "reports",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "ix_reports_module_template_id",
                table: "reports",
                column: "module_template_id");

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
                name: "module_template_columns");

            migrationBuilder.DropTable(
                name: "report_columns");

            migrationBuilder.DropTable(
                name: "report_filters");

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
                name: "module_template_column_groups");

            migrationBuilder.DropTable(
                name: "report_column_groups");

            migrationBuilder.DropTable(
                name: "columns");

            migrationBuilder.DropTable(
                name: "report_filter_column_groups");

            migrationBuilder.DropTable(
                name: "permissions");

            migrationBuilder.DropTable(
                name: "approval_paths");

            migrationBuilder.DropTable(
                name: "project_managers");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "reports");

            migrationBuilder.DropTable(
                name: "module_templates");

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
