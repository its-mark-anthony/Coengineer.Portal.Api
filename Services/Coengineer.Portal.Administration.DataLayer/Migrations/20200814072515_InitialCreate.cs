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
                values: new object[] { new Guid("f17c4786-f227-4c37-84d1-b627d4ac406e"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 611, DateTimeKind.Unspecified).AddTicks(4023), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null });

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), 10, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9917), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), 11, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9911), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("0814ccc9-0835-4bd0-a4f2-9a947da41502"), 9, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9899), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("0243a48b-5429-4c78-8975-59b1dfb174e4"), 7, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9896), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("a93c78bb-d5ff-4210-8ca5-390349cc1646"), 8, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9893), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("0caa961d-079d-452f-a173-8f66ea6293c6"), 6, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9889), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("6f91f14c-d2e7-4898-9d60-e3e9fbd05cad"), 4, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9886), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("75743152-7197-4aa3-93ab-497de1d8b5d4"), 12, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9920), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("19f90678-e89d-4a33-b9e6-b838c78272c6"), 15, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9879), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("92f153c0-3138-4f5a-b932-5b804e3e8011"), 13, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9867), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("5affb18c-07ca-4be5-8e97-1961b39bf13b"), 14, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9864), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("6c2339ff-9ac4-459d-aed3-7a91d7a17409"), 3, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9860), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("0a8edd90-1517-4fe4-b02d-d56e2768a5cb"), 2, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9855), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("4e5a670f-d019-4ee1-b81c-bdefca5784e4"), 1, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9781), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("cd48af61-ece4-457c-9830-4c91f39523e7"), 5, null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 613, DateTimeKind.Unspecified).AddTicks(9882), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "positions",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "name", "type", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("942c8b49-c94b-4169-b37c-42ba0daccdf5"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 610, DateTimeKind.Unspecified).AddTicks(7198), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("95d3935e-2f85-441b-97e7-5b266c25d5e9"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 610, DateTimeKind.Unspecified).AddTicks(7203), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("994c9b4d-3d9a-48dd-a674-3a178a0224b7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 605, DateTimeKind.Unspecified).AddTicks(9477), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("45982051-52c0-4dbd-b471-e33bc590bd07"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 610, DateTimeKind.Unspecified).AddTicks(7169), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("8f445b7a-270f-4a9e-8630-0eac030d8a45"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5824), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5739), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5795), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("501a48ce-5a5d-4993-b50e-2ab6621e6f14"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5800), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5803), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5805), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("2dcf97b7-a7df-489a-b356-12ee9e38d625"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5808), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("6ce41d1b-628f-468b-b8a9-8c3712ee98a9"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5817), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("8d9cf463-598b-4bd4-9887-7f7d77d83fa8"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5819), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("32d7d50b-fadf-49ee-b225-6f0353922de0"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5822), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("24d28fc5-7bbf-4da2-9071-b2f41b313dab"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 616, DateTimeKind.Unspecified).AddTicks(5827), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "company_positions",
                columns: new[] { "company_id", "position_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("f17c4786-f227-4c37-84d1-b627d4ac406e"), new Guid("994c9b4d-3d9a-48dd-a674-3a178a0224b7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 611, DateTimeKind.Unspecified).AddTicks(5938), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ecaf649a-e052-475f-9734-b699a6ee7eea"), null, null, null },
                    { new Guid("f17c4786-f227-4c37-84d1-b627d4ac406e"), new Guid("45982051-52c0-4dbd-b471-e33bc590bd07"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 611, DateTimeKind.Unspecified).AddTicks(6030), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3e52051f-f214-478b-a41d-bc13fc4f7241"), null, null, null },
                    { new Guid("f17c4786-f227-4c37-84d1-b627d4ac406e"), new Guid("942c8b49-c94b-4169-b37c-42ba0daccdf5"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 611, DateTimeKind.Unspecified).AddTicks(6037), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("946abbb5-8817-4833-ba17-7e4a9cfefca1"), null, null, null },
                    { new Guid("f17c4786-f227-4c37-84d1-b627d4ac406e"), new Guid("95d3935e-2f85-441b-97e7-5b266c25d5e9"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 611, DateTimeKind.Unspecified).AddTicks(6041), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c2f94a9c-8123-4c32-83a5-1b34117398f6"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("2dcf97b7-a7df-489a-b356-12ee9e38d625"), new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8226), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("512fb08d-37fe-4aef-9b53-e8b7fa94f00b"), null, null, null },
                    { new Guid("2dcf97b7-a7df-489a-b356-12ee9e38d625"), new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8224), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0f70d62d-1d0a-4e0c-9417-5684bff15e9d"), null, null, null },
                    { new Guid("2dcf97b7-a7df-489a-b356-12ee9e38d625"), new Guid("0caa961d-079d-452f-a173-8f66ea6293c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8221), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("378946dc-9465-4a9d-b33a-8f806850a160"), null, null, null },
                    { new Guid("2dcf97b7-a7df-489a-b356-12ee9e38d625"), new Guid("cd48af61-ece4-457c-9830-4c91f39523e7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8219), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8a7d8383-6f9c-4d8d-bd89-568a5741dfb2"), null, null, null },
                    { new Guid("2dcf97b7-a7df-489a-b356-12ee9e38d625"), new Guid("6f91f14c-d2e7-4898-9d60-e3e9fbd05cad"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8216), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d3bf16db-5e7d-4e83-a93d-0a81ba0883cd"), null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), new Guid("5affb18c-07ca-4be5-8e97-1961b39bf13b"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8211), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bcf09161-57d8-4d64-84fa-2536b741570c"), null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), new Guid("92f153c0-3138-4f5a-b932-5b804e3e8011"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8209), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("da2cdc46-e96e-4aec-b354-5197d4698614"), null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8205), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f728f997-6998-4810-a9b7-b2553c3fbfd0"), null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), new Guid("a93c78bb-d5ff-4210-8ca5-390349cc1646"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8199), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a00560cc-291d-424f-94f3-72eedb00ea15"), null, null, null },
                    { new Guid("2dcf97b7-a7df-489a-b356-12ee9e38d625"), new Guid("75743152-7197-4aa3-93ab-497de1d8b5d4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8230), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cc52de42-98c9-44c0-abee-b2e4b8338612"), null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), new Guid("0243a48b-5429-4c78-8975-59b1dfb174e4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8197), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("04d4942a-b1b0-4eac-86b7-ddc8eb53f93d"), null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), new Guid("cd48af61-ece4-457c-9830-4c91f39523e7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8194), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c6279738-864a-43e0-a278-1f25f15ffecc"), null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), new Guid("6f91f14c-d2e7-4898-9d60-e3e9fbd05cad"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8191), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1c665fc3-419b-44ff-ad67-4a22c8d28619"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("19f90678-e89d-4a33-b9e6-b838c78272c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8185), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("51c661fe-51f9-4b5d-a1e3-a399921191e6"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("5affb18c-07ca-4be5-8e97-1961b39bf13b"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8183), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1133b26e-1af3-42d9-a9a0-a4eef6bb90f4"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("92f153c0-3138-4f5a-b932-5b804e3e8011"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8179), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("51393d38-9a37-4e58-bd40-fa14cb9e32c0"), null, null, null },
                    { new Guid("7111a7a3-be50-43ae-8e62-1fc8d2892a5f"), new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8202), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0be7390c-0dbf-4d46-822a-820e098a158d"), null, null, null },
                    { new Guid("6ce41d1b-628f-468b-b8a9-8c3712ee98a9"), new Guid("6f91f14c-d2e7-4898-9d60-e3e9fbd05cad"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8245), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fcf21b74-dfa5-41c1-841e-acbbde18658c"), null, null, null },
                    { new Guid("6ce41d1b-628f-468b-b8a9-8c3712ee98a9"), new Guid("0caa961d-079d-452f-a173-8f66ea6293c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8255), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("44db1151-ac42-468b-9e3a-3b0055015040"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("75743152-7197-4aa3-93ab-497de1d8b5d4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8176), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0fbf267a-bb04-4db8-b1db-50acd1c2ceca"), null, null, null },
                    { new Guid("8f445b7a-270f-4a9e-8630-0eac030d8a45"), new Guid("19f90678-e89d-4a33-b9e6-b838c78272c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8283), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2853cc66-42b8-42fa-8fc2-ba0108da09be"), null, null, null },
                    { new Guid("8f445b7a-270f-4a9e-8630-0eac030d8a45"), new Guid("5affb18c-07ca-4be5-8e97-1961b39bf13b"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8279), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8052753e-517f-4891-b2f5-751da0efc4d1"), null, null, null },
                    { new Guid("8f445b7a-270f-4a9e-8630-0eac030d8a45"), new Guid("92f153c0-3138-4f5a-b932-5b804e3e8011"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8277), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5b78ea17-98cc-4a27-8f9c-1b309db49cc5"), null, null, null },
                    { new Guid("8f445b7a-270f-4a9e-8630-0eac030d8a45"), new Guid("75743152-7197-4aa3-93ab-497de1d8b5d4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8274), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eba526f2-cbc0-4b86-9ba1-98f6e2f4f889"), null, null, null },
                    { new Guid("8f445b7a-270f-4a9e-8630-0eac030d8a45"), new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8272), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a9f365fb-9e3e-475f-a367-b9e6eec3c746"), null, null, null },
                    { new Guid("8f445b7a-270f-4a9e-8630-0eac030d8a45"), new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8269), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d353d180-7fa2-4965-bebb-7a8e0ec4bb9b"), null, null, null },
                    { new Guid("32d7d50b-fadf-49ee-b225-6f0353922de0"), new Guid("19f90678-e89d-4a33-b9e6-b838c78272c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8310), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66416980-d5b7-4f6e-9d22-899fc598a424"), null, null, null },
                    { new Guid("32d7d50b-fadf-49ee-b225-6f0353922de0"), new Guid("5affb18c-07ca-4be5-8e97-1961b39bf13b"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8306), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0bc5e297-ecc5-4e4f-9a20-232a5263748d"), null, null, null },
                    { new Guid("32d7d50b-fadf-49ee-b225-6f0353922de0"), new Guid("92f153c0-3138-4f5a-b932-5b804e3e8011"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8304), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ee27dacc-f212-45f3-8295-bbecec3c3744"), null, null, null },
                    { new Guid("32d7d50b-fadf-49ee-b225-6f0353922de0"), new Guid("75743152-7197-4aa3-93ab-497de1d8b5d4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8302), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("330b2574-0275-48b5-b1a7-e55cb7dfebde"), null, null, null },
                    { new Guid("32d7d50b-fadf-49ee-b225-6f0353922de0"), new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8299), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("33e8895b-e4bf-4066-abfb-f40bf845e448"), null, null, null },
                    { new Guid("32d7d50b-fadf-49ee-b225-6f0353922de0"), new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8296), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("96f008bd-9e8f-42f2-ba63-edd069ab3c36"), null, null, null },
                    { new Guid("8d9cf463-598b-4bd4-9887-7f7d77d83fa8"), new Guid("cd48af61-ece4-457c-9830-4c91f39523e7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8239), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eaaa2b77-9457-456b-8302-793d7d3e5bcf"), null, null, null },
                    { new Guid("8d9cf463-598b-4bd4-9887-7f7d77d83fa8"), new Guid("6f91f14c-d2e7-4898-9d60-e3e9fbd05cad"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8236), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bd1d845a-46c2-43bf-ab32-1453fa987e02"), null, null, null },
                    { new Guid("6ce41d1b-628f-468b-b8a9-8c3712ee98a9"), new Guid("75743152-7197-4aa3-93ab-497de1d8b5d4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8263), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fe82daed-3c9f-4f7c-912a-8db2021558e6"), null, null, null },
                    { new Guid("6ce41d1b-628f-468b-b8a9-8c3712ee98a9"), new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8259), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2292c2ae-0d81-4d1f-9ae6-dd695ddc748f"), null, null, null },
                    { new Guid("6ce41d1b-628f-468b-b8a9-8c3712ee98a9"), new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8257), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d59414f-e2e1-4484-a2c5-4745f1deb960"), null, null, null },
                    { new Guid("6ce41d1b-628f-468b-b8a9-8c3712ee98a9"), new Guid("cd48af61-ece4-457c-9830-4c91f39523e7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8252), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6e55b4aa-b966-4e76-92e6-ad6caa4298fb"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8174), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("54cb7f45-1dac-4f79-8707-b3cdcaa13bed"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("0814ccc9-0835-4bd0-a4f2-9a947da41502"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8168), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ea67264a-d061-40ff-915a-0b1a1d09ce85"), null, null, null },
                    { new Guid("24d28fc5-7bbf-4da2-9071-b2f41b313dab"), new Guid("92f153c0-3138-4f5a-b932-5b804e3e8011"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8287), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3c815ee4-4939-4640-ab64-bab04e44be13"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("0a8edd90-1517-4fe4-b02d-d56e2768a5cb"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8090), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("607d5965-fd7f-459c-a8dd-7fd55d117457"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("4e5a670f-d019-4ee1-b81c-bdefca5784e4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8085), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c58f95ff-287d-4656-80bf-2e59c7d069df"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("19f90678-e89d-4a33-b9e6-b838c78272c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7934), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("57b7889b-f9e5-42e6-8167-5ba0ff038e55"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("5affb18c-07ca-4be5-8e97-1961b39bf13b"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7931), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("319b3396-716b-4f28-9629-cbc8e3cfdd2b"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("92f153c0-3138-4f5a-b932-5b804e3e8011"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7928), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("20bbb519-a8f4-42bf-aaf2-9abebe9ba5a4"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("75743152-7197-4aa3-93ab-497de1d8b5d4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7926), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6c295aca-9c18-4f2e-a67d-a0ba2e71163b"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7921), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("288df412-e31a-4e3b-9936-a78b9e1c498b"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7919), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f681d6d2-21a0-4e07-941a-ee3ff3002b81"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("0814ccc9-0835-4bd0-a4f2-9a947da41502"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7915), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b3d0d5ce-dd78-4e9e-8dce-38a7f0eaa8e8"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("a93c78bb-d5ff-4210-8ca5-390349cc1646"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7913), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("91e2d862-454a-41d5-9ed9-cb5b2a6efae4"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("0243a48b-5429-4c78-8975-59b1dfb174e4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7910), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("accde48a-6f7d-496a-a86d-e3e133b04edc"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("0caa961d-079d-452f-a173-8f66ea6293c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7907), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("701b9638-16bb-42c0-a76c-ca74777de141"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("cd48af61-ece4-457c-9830-4c91f39523e7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7901), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8e20ac96-efa6-49d9-8a07-92103e34999e"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("6f91f14c-d2e7-4898-9d60-e3e9fbd05cad"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7898), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("58a92355-ba3d-4d94-bbf0-9135506589ab"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("6c2339ff-9ac4-459d-aed3-7a91d7a17409"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7889), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f28edc6d-e144-44fe-bc9c-50dc024b13d2"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("0a8edd90-1517-4fe4-b02d-d56e2768a5cb"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7885), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("23d6ef53-3096-484d-83fd-adb4c1c11f59"), null, null, null },
                    { new Guid("9c7543ed-8956-43c8-b065-70e35154a493"), new Guid("4e5a670f-d019-4ee1-b81c-bdefca5784e4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(7821), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("16ffca20-6339-46a6-9796-8727989af79b"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("6c2339ff-9ac4-459d-aed3-7a91d7a17409"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8093), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("51d14b3d-569e-4aeb-b4a6-6aea44a79498"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8171), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e8a5d5dc-d395-49e8-b03e-c15021789934"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("6f91f14c-d2e7-4898-9d60-e3e9fbd05cad"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8095), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5d6d6dd0-1a6e-4d04-9b5e-1b2b1817b637"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("0caa961d-079d-452f-a173-8f66ea6293c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8105), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("69eb01fd-ebda-49b7-8e48-c4312e384284"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("a93c78bb-d5ff-4210-8ca5-390349cc1646"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8165), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d77d5bee-ab68-4b37-934c-c1f2afdcfe6e"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("0243a48b-5429-4c78-8975-59b1dfb174e4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8163), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("febc3947-125e-4dec-8621-4ee6b32f2358"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("0caa961d-079d-452f-a173-8f66ea6293c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8161), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("186a87ea-731a-4265-af61-cdbcbe3b7bc4"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("cd48af61-ece4-457c-9830-4c91f39523e7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8155), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("956a327d-ce61-48e9-99c0-79a26195bb78"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("6f91f14c-d2e7-4898-9d60-e3e9fbd05cad"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8153), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("75c1230c-3450-4755-b7ca-1cccd754f561"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("6c2339ff-9ac4-459d-aed3-7a91d7a17409"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8143), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d743125-a9a3-4d54-a027-dec6a4e4e457"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("0a8edd90-1517-4fe4-b02d-d56e2768a5cb"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8141), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d9ada89b-1868-44e8-9cd4-f12ad5b2f8b1"), null, null, null },
                    { new Guid("39a54c9b-a939-4155-be67-c518a02880ee"), new Guid("4e5a670f-d019-4ee1-b81c-bdefca5784e4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8138), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dd568372-db60-4bee-b753-b8a7783d6fab"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("19f90678-e89d-4a33-b9e6-b838c78272c6"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8130), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bf5e4155-3aad-4bc9-a6a9-b687a9dffcc5"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("5affb18c-07ca-4be5-8e97-1961b39bf13b"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8128), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7388289f-d385-4e8a-bad1-f2d975b8540f"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("92f153c0-3138-4f5a-b932-5b804e3e8011"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8125), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eaab1a50-0fff-4533-81ec-5fa9c09b7e66"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("75743152-7197-4aa3-93ab-497de1d8b5d4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8121), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a3a2bd0f-5f83-4809-898c-991d2377e284"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("d44fd4eb-0665-49ce-b404-7bfc744e3101"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8118), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("472cea70-fe44-4660-8021-f8179c88f7f4"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("0460919e-2e3a-401f-b5f6-26fd9d50eed2"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8116), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("69795840-94bc-4fe3-9f82-43ec9757c83e"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("0814ccc9-0835-4bd0-a4f2-9a947da41502"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8112), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e49b6d5f-83e0-4640-8efb-7acda1438d19"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("a93c78bb-d5ff-4210-8ca5-390349cc1646"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8110), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b206f78e-9e7e-4225-8813-8c203e05fe43"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("0243a48b-5429-4c78-8975-59b1dfb174e4"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8107), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d4002e1-5b23-4f62-9369-a06e00c30c02"), null, null, null },
                    { new Guid("f37e6135-c517-4ad6-8a9c-e2fb65115bd2"), new Guid("cd48af61-ece4-457c-9830-4c91f39523e7"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8101), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b6bbd2c-be0d-4429-9d3c-3394fa5c35ae"), null, null, null },
                    { new Guid("24d28fc5-7bbf-4da2-9071-b2f41b313dab"), new Guid("5affb18c-07ca-4be5-8e97-1961b39bf13b"), null, new DateTimeOffset(new DateTime(2020, 8, 14, 7, 25, 14, 617, DateTimeKind.Unspecified).AddTicks(8290), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3b19da2a-c2a6-469e-9c14-79add48c18bd"), null, null, null }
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
