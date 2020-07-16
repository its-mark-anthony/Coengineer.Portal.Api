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
                    name = table.Column<string>(nullable: true)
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
                    name = table.Column<string>(nullable: true)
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
                    last_name = table.Column<string>(nullable: true),
                    email = table.Column<string>(nullable: true),
                    mobile_phone = table.Column<string>(nullable: true),
                    time_zone = table.Column<string>(nullable: true),
                    company_id = table.Column<Guid>(nullable: true),
                    department_id = table.Column<Guid>(nullable: true)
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
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("5f052aca-92d5-4189-85e7-5e4b40409101"), 1, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7641), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("d371d5ce-76b4-48ec-b47d-5b4aa9f25db2"), 12, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7910), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), 10, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7905), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("4d502b98-b98e-4762-8d82-7a0261d82fbc"), 9, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7895), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("286181ba-eec7-4486-a9b8-0519aca520c4"), 7, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7889), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("9dab981e-cc58-4892-aba4-286c7b742f01"), 8, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7880), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("3578905d-4939-45c3-924f-dfaa486f1f3b"), 6, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7872), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("0285adea-d392-46e7-91c2-8519bae72643"), 11, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7900), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("264c08ed-dd5c-43fe-87e8-43e4aad95104"), 5, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7805), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("12712a7f-402b-483a-a87b-456048383cdf"), 15, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7800), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("feb3bb20-da70-42c1-a716-b8960a6b8cba"), 13, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7791), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("95b8a1b2-767c-415d-aae9-acd46765a7a3"), 14, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7786), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("2cafe1f2-8489-4ba2-a13b-b4bc8e03e204"), 3, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7780), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("626b7200-6f9d-451c-88fe-477cc592278c"), 2, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7761), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("3d2b5c40-ed3b-4d03-b883-62849f5dfb9d"), 4, null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 210, DateTimeKind.Unspecified).AddTicks(7811), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("eab88d1b-a82a-430e-86c3-4c382f0015d8"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(589), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("98257b0d-a42c-4db1-b5e2-54eb416a75b1"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(586), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("9a983468-7e46-42cc-8808-3c789094c5ba"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(581), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("a2149606-6583-4957-8e5b-1298bda85f4c"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(577), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(491), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(550), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("a4e83bd2-4388-4b56-aa87-51ff2e378f85"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(544), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 198, DateTimeKind.Unspecified).AddTicks(6583), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("45bc4899-2001-4e81-82eb-95c0477b72cb"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(595), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(554), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("a72bc0be-a5d3-4cc5-ac8d-3b7b716aa282"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 209, DateTimeKind.Unspecified).AddTicks(599), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("5f052aca-92d5-4189-85e7-5e4b40409101"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(873), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("37e5ec87-fd33-4243-a162-ac842dee4e1c"), null, null, null },
                    { new Guid("a2149606-6583-4957-8e5b-1298bda85f4c"), new Guid("0285adea-d392-46e7-91c2-8519bae72643"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1730), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3837bbb1-8acc-4a05-8b9f-c2aa515a3718"), null, null, null },
                    { new Guid("a2149606-6583-4957-8e5b-1298bda85f4c"), new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1727), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39cbb09d-4d42-41c0-b683-85319afd76ed"), null, null, null },
                    { new Guid("a2149606-6583-4957-8e5b-1298bda85f4c"), new Guid("3578905d-4939-45c3-924f-dfaa486f1f3b"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1723), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cfe34ad5-8d11-45c1-beed-b67c948e3011"), null, null, null },
                    { new Guid("a2149606-6583-4957-8e5b-1298bda85f4c"), new Guid("264c08ed-dd5c-43fe-87e8-43e4aad95104"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1720), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("72aba067-4a16-4198-bf0c-2c65437ec3b0"), null, null, null },
                    { new Guid("a2149606-6583-4957-8e5b-1298bda85f4c"), new Guid("3d2b5c40-ed3b-4d03-b883-62849f5dfb9d"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1715), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d3bf55e6-87b8-4125-a3a1-06a817d4104a"), null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), new Guid("95b8a1b2-767c-415d-aae9-acd46765a7a3"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1705), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("473524d0-fbac-409b-974b-4d95dec91ac0"), null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), new Guid("feb3bb20-da70-42c1-a716-b8960a6b8cba"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1701), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a4476fe6-67df-404b-8659-14b0124ba7c5"), null, null, null },
                    { new Guid("a2149606-6583-4957-8e5b-1298bda85f4c"), new Guid("d371d5ce-76b4-48ec-b47d-5b4aa9f25db2"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1735), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("017751fe-d386-439c-a2eb-aabfe4af87cc"), null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), new Guid("0285adea-d392-46e7-91c2-8519bae72643"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1697), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b1f5751-b5d5-40a8-9cd3-18a38dbf3277"), null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), new Guid("9dab981e-cc58-4892-aba4-286c7b742f01"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1689), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("19410d9f-c0ff-413b-86c5-1afa5270ec67"), null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), new Guid("286181ba-eec7-4486-a9b8-0519aca520c4"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1685), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("44e56344-748f-4a3d-95ea-2391849d0928"), null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), new Guid("264c08ed-dd5c-43fe-87e8-43e4aad95104"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1682), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("806801a8-de8f-4295-98fa-336a1a76c2bd"), null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), new Guid("3d2b5c40-ed3b-4d03-b883-62849f5dfb9d"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1677), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9f644680-b532-458d-a4c9-a65a586f67fe"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("12712a7f-402b-483a-a87b-456048383cdf"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1664), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0e7d21c6-7047-4f66-b8b5-dcb7d329381d"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("95b8a1b2-767c-415d-aae9-acd46765a7a3"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1660), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("272b9687-fcf2-4c0c-850d-af2833a3e83c"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("feb3bb20-da70-42c1-a716-b8960a6b8cba"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1604), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c7bac5d4-7e8b-4452-97a6-543678d43fcc"), null, null, null },
                    { new Guid("ae7be9fb-9e01-4987-98be-e0b9c522f21a"), new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1692), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6d45aabc-0b22-48dc-ac67-b0338a4ac570"), null, null, null },
                    { new Guid("9a983468-7e46-42cc-8808-3c789094c5ba"), new Guid("3d2b5c40-ed3b-4d03-b883-62849f5dfb9d"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1758), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e8aeb920-90c0-4b0e-b466-19c8b9f39007"), null, null, null },
                    { new Guid("9a983468-7e46-42cc-8808-3c789094c5ba"), new Guid("264c08ed-dd5c-43fe-87e8-43e4aad95104"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1763), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b6542386-c679-46fc-9f81-0b3fa33ce154"), null, null, null },
                    { new Guid("9a983468-7e46-42cc-8808-3c789094c5ba"), new Guid("3578905d-4939-45c3-924f-dfaa486f1f3b"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1767), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0e4fc7d9-3598-43c6-a1f2-e4e0d1b0b012"), null, null, null },
                    { new Guid("45bc4899-2001-4e81-82eb-95c0477b72cb"), new Guid("12712a7f-402b-483a-a87b-456048383cdf"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1862), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ed27d9b0-5768-4eb1-bb83-1ec7513bd0ea"), null, null, null },
                    { new Guid("45bc4899-2001-4e81-82eb-95c0477b72cb"), new Guid("95b8a1b2-767c-415d-aae9-acd46765a7a3"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1803), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3ff7ec86-e6e2-462c-8c9c-ede88a2b4668"), null, null, null },
                    { new Guid("45bc4899-2001-4e81-82eb-95c0477b72cb"), new Guid("feb3bb20-da70-42c1-a716-b8960a6b8cba"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1799), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7d0ba792-9529-4b8b-8f32-2751b1122c32"), null, null, null },
                    { new Guid("45bc4899-2001-4e81-82eb-95c0477b72cb"), new Guid("d371d5ce-76b4-48ec-b47d-5b4aa9f25db2"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1796), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c32be81d-1e6e-4cb3-92c3-6045700e6ffe"), null, null, null },
                    { new Guid("45bc4899-2001-4e81-82eb-95c0477b72cb"), new Guid("0285adea-d392-46e7-91c2-8519bae72643"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1789), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("61df3a6c-23fe-4afc-b812-e434d72bc2e5"), null, null, null },
                    { new Guid("45bc4899-2001-4e81-82eb-95c0477b72cb"), new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1784), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("251a8238-0b20-4c47-b358-3c2c8992c92e"), null, null, null },
                    { new Guid("eab88d1b-a82a-430e-86c3-4c382f0015d8"), new Guid("12712a7f-402b-483a-a87b-456048383cdf"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1903), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("32aaf038-9a91-4e82-a8de-6355a109ccb6"), null, null, null },
                    { new Guid("eab88d1b-a82a-430e-86c3-4c382f0015d8"), new Guid("95b8a1b2-767c-415d-aae9-acd46765a7a3"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1898), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("23a12917-373f-4cea-a560-c518a08358cf"), null, null, null },
                    { new Guid("eab88d1b-a82a-430e-86c3-4c382f0015d8"), new Guid("feb3bb20-da70-42c1-a716-b8960a6b8cba"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1895), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("999baa1f-6d85-44bc-a0ed-5b776a27bfdb"), null, null, null },
                    { new Guid("eab88d1b-a82a-430e-86c3-4c382f0015d8"), new Guid("d371d5ce-76b4-48ec-b47d-5b4aa9f25db2"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1891), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b6f72b27-0c32-45db-bee3-076ccaa6530d"), null, null, null },
                    { new Guid("eab88d1b-a82a-430e-86c3-4c382f0015d8"), new Guid("0285adea-d392-46e7-91c2-8519bae72643"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1885), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bffd4a91-cf42-44b8-a0b2-4ce73991025b"), null, null, null },
                    { new Guid("eab88d1b-a82a-430e-86c3-4c382f0015d8"), new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1880), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1335b97b-8ad6-4230-a92a-00ccfb30c9af"), null, null, null },
                    { new Guid("98257b0d-a42c-4db1-b5e2-54eb416a75b1"), new Guid("264c08ed-dd5c-43fe-87e8-43e4aad95104"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1747), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6dc3181a-3d74-4481-a890-9fdb36d6b421"), null, null, null },
                    { new Guid("98257b0d-a42c-4db1-b5e2-54eb416a75b1"), new Guid("3d2b5c40-ed3b-4d03-b883-62849f5dfb9d"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1742), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("efebdac2-3494-447e-87af-80916ead8120"), null, null, null },
                    { new Guid("9a983468-7e46-42cc-8808-3c789094c5ba"), new Guid("d371d5ce-76b4-48ec-b47d-5b4aa9f25db2"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1778), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9eb88f8e-4f6d-4c8f-9d17-0f11bd4c54ed"), null, null, null },
                    { new Guid("9a983468-7e46-42cc-8808-3c789094c5ba"), new Guid("0285adea-d392-46e7-91c2-8519bae72643"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1774), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("798d7142-55cd-4f70-8309-cf762327312e"), null, null, null },
                    { new Guid("9a983468-7e46-42cc-8808-3c789094c5ba"), new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1770), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6daa9b6a-ecaa-40a1-9c31-932aea45874e"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("d371d5ce-76b4-48ec-b47d-5b4aa9f25db2"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1600), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("873dadbd-7d0c-4213-986b-f0321c73b6f8"), null, null, null },
                    { new Guid("a72bc0be-a5d3-4cc5-ac8d-3b7b716aa282"), new Guid("feb3bb20-da70-42c1-a716-b8960a6b8cba"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1869), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eb031457-5e21-4e70-a85b-05f7f5c65528"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("0285adea-d392-46e7-91c2-8519bae72643"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1596), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3a5caf5a-359d-4029-bced-62666e2cd85b"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("4d502b98-b98e-4762-8d82-7a0261d82fbc"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1587), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("34d7b583-9675-4a17-ba7d-6b201ef1be99"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("626b7200-6f9d-451c-88fe-477cc592278c"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1486), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("49709f23-0cae-4091-809c-9bd9f813c685"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("5f052aca-92d5-4189-85e7-5e4b40409101"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1478), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3da753e0-3d6b-48f5-9f5f-1151dbbb5988"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("12712a7f-402b-483a-a87b-456048383cdf"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1212), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("29215e50-084d-47b0-9165-1934d18eb9e9"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("95b8a1b2-767c-415d-aae9-acd46765a7a3"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1207), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5eef1ac0-f653-484a-936b-7a1ac9539db9"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("feb3bb20-da70-42c1-a716-b8960a6b8cba"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1199), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e02494a6-b84a-481e-839e-c717ad44fb9b"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("d371d5ce-76b4-48ec-b47d-5b4aa9f25db2"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1195), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("00e9a6a8-0277-4485-91c2-1acaa3019b8f"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("0285adea-d392-46e7-91c2-8519bae72643"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1191), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e72af8dd-8dac-49e6-8d65-f70fe26eb08f"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("2cafe1f2-8489-4ba2-a13b-b4bc8e03e204"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1489), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9ebc607b-a440-44ec-9aa1-03f2d27be8d9"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1187), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("255d176e-3d33-425d-bf24-edcb1783dc31"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("9dab981e-cc58-4892-aba4-286c7b742f01"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1054), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6546bcce-991c-4df6-9c5d-a38066520383"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("286181ba-eec7-4486-a9b8-0519aca520c4"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1050), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d6ab3ca-e951-4077-b2ee-fb3bf76f6a46"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("3578905d-4939-45c3-924f-dfaa486f1f3b"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1045), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c8cf7960-08c6-4279-a3b5-1127a1acd7ed"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("264c08ed-dd5c-43fe-87e8-43e4aad95104"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1023), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("22aa2aa5-f2c3-4d24-bc72-e58d5d8dc764"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("3d2b5c40-ed3b-4d03-b883-62849f5dfb9d"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1019), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("12cfe45e-fbb0-418e-a6e9-cbe500445f8f"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("2cafe1f2-8489-4ba2-a13b-b4bc8e03e204"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1012), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8b5fe360-6573-4a40-9af5-58669e59e3a5"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("626b7200-6f9d-451c-88fe-477cc592278c"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1004), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b3f1f69f-76e3-4e05-93d4-fc150d6a758e"), null, null, null },
                    { new Guid("91cf8c3f-0656-4070-86e9-b6f706ae23b7"), new Guid("4d502b98-b98e-4762-8d82-7a0261d82fbc"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1058), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cebe87e0-5949-4963-81b2-215fe19bc276"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("3d2b5c40-ed3b-4d03-b883-62849f5dfb9d"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1493), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f990e0bf-fd84-4140-9ce7-e9ef06e31e4b"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("264c08ed-dd5c-43fe-87e8-43e4aad95104"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1497), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3b9c4106-89f2-4158-b46e-41f0416ba72a"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("3578905d-4939-45c3-924f-dfaa486f1f3b"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1502), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6027db3f-a91e-4988-9b26-84b255136e3e"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("9dab981e-cc58-4892-aba4-286c7b742f01"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1584), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("97b406a6-3a53-4dc9-a6b2-5354945d53b1"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("286181ba-eec7-4486-a9b8-0519aca520c4"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1578), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ba3b637-09d6-4066-88dd-42fe537c10d9"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("3578905d-4939-45c3-924f-dfaa486f1f3b"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1574), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8911acf-5acf-4254-826f-26bf1abc3f5e"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("264c08ed-dd5c-43fe-87e8-43e4aad95104"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1569), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("edd287e3-4240-4836-86e0-b4c2a8f38de8"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("3d2b5c40-ed3b-4d03-b883-62849f5dfb9d"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1566), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("996add1f-2439-4229-a722-78e91fba511d"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("2cafe1f2-8489-4ba2-a13b-b4bc8e03e204"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1562), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("392e382b-df3f-4809-8533-dad2b93c57c6"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("626b7200-6f9d-451c-88fe-477cc592278c"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1559), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e34e2e40-5e93-40d5-b5df-fadc54aba53f"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("5f052aca-92d5-4189-85e7-5e4b40409101"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1554), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c98fdf20-437e-42f7-a661-66f1ac9511ac"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("12712a7f-402b-483a-a87b-456048383cdf"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1543), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7b058d08-de61-42c3-a579-104094b4a7bb"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("95b8a1b2-767c-415d-aae9-acd46765a7a3"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1536), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("31eb58df-6a19-4c53-8815-57a86c3eb82b"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("feb3bb20-da70-42c1-a716-b8960a6b8cba"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1532), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3daa8c0c-0520-4472-b840-34ef4263772f"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("d371d5ce-76b4-48ec-b47d-5b4aa9f25db2"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1529), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4816d3b4-2dea-4fb4-8d96-a0083d5cb7bf"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("0285adea-d392-46e7-91c2-8519bae72643"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1525), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("642a2e67-b8b7-4b05-a251-5dec0c529a64"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1522), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a86604be-ffd1-4992-927c-01fe65a7a711"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("4d502b98-b98e-4762-8d82-7a0261d82fbc"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1516), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aca46ea0-3bd9-43e3-b81a-89c4ea3231c4"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("9dab981e-cc58-4892-aba4-286c7b742f01"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1513), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("13a8ea3e-d3df-449b-a3f6-99f1280d4d86"), null, null, null },
                    { new Guid("daefdfa7-0c92-466a-a210-fd9ec9be4627"), new Guid("286181ba-eec7-4486-a9b8-0519aca520c4"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1509), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a0bcf39e-4361-4907-bf72-a5a0106f439d"), null, null, null },
                    { new Guid("e94d21fb-9e92-4a37-9234-19ec6d23bcf1"), new Guid("eaa6f2f8-b570-4084-af30-48076d622785"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1593), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e60f1b3a-0de0-4830-8f54-c92cf1739d01"), null, null, null },
                    { new Guid("a72bc0be-a5d3-4cc5-ac8d-3b7b716aa282"), new Guid("95b8a1b2-767c-415d-aae9-acd46765a7a3"), null, new DateTimeOffset(new DateTime(2020, 7, 15, 5, 11, 0, 215, DateTimeKind.Unspecified).AddTicks(1874), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b6c50a99-ad2f-4562-9612-abf0632d6b85"), null, null, null }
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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "approval_path_items");

            migrationBuilder.DropTable(
                name: "report_columns");

            migrationBuilder.DropTable(
                name: "report_template_columns");

            migrationBuilder.DropTable(
                name: "role_permissions");

            migrationBuilder.DropTable(
                name: "user_module_approval_paths");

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
        }
    }
}
