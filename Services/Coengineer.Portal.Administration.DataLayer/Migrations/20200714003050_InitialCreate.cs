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
                    module_id = table.Column<Guid>(nullable: false),
                    name = table.Column<string>(nullable: true),
                    type = table.Column<int>(nullable: false)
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
                    owner_user_id = table.Column<Guid>(nullable: false),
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
                        name: "FK_reports_users_owner_user_id",
                        column: x => x.owner_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reports_report_templates_report_template_id",
                        column: x => x.report_template_id,
                        principalTable: "report_templates",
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
                    { new Guid("7befeacc-b434-480f-ab49-7051b646c3a6"), 1, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(4910), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("f1fa339e-f3de-43c8-98dd-220674e369d8"), 12, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5055), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), 10, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5051), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("24fd1f59-cc16-47e3-9e0a-8ed95170b27f"), 9, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5044), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("65bfc680-4a6f-4960-a371-d1fd28238a7a"), 7, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5040), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("855a1ef1-1896-44b5-8f41-2fd522992b05"), 8, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5034), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("b2fea103-360c-414d-aa25-3318e809ba7a"), 6, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5029), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), 11, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5048), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("7de7de3a-8899-4e54-ad22-beef3b925736"), 5, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5022), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("409275c5-59f1-403d-b9d1-c27b80cad859"), 15, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5018), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("b8dc7a73-f1eb-437f-b53c-69d40aa42922"), 13, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5011), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("46e92241-8ebb-49a3-bec6-922e95ad9e91"), 14, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5007), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("84754b64-f9db-4d39-b2db-4347f05464bb"), 3, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5001), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("01e1a581-86c2-4d38-b085-4f2f58df023d"), 2, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(4987), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("f1b54fe9-8d7f-4965-b038-82d6f58c20f3"), 4, null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 591, DateTimeKind.Unspecified).AddTicks(5026), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("f155a170-8454-4109-881c-64b8eb530db5"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2513), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("aa463805-60cb-4a2a-8efe-b26fb383b3ff"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2510), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("8f6b0ce9-e290-44df-ad11-e76353d0109c"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2508), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("f3702547-4254-4856-b27a-69ee552f7b05"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2505), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2455), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2487), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("6549e245-227c-4b16-bda3-7c3b1ddfc0eb"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2483), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 582, DateTimeKind.Unspecified).AddTicks(6397), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("91d34b82-0d70-4c77-93cd-1ad94cb83964"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2517), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2490), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("742eb2ef-cb86-42bd-86c6-6df4842c63e8"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 590, DateTimeKind.Unspecified).AddTicks(2520), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("7befeacc-b434-480f-ab49-7051b646c3a6"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4883), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f7bbb184-69c1-41d9-839d-ae6e8b240a16"), null, null, null },
                    { new Guid("f3702547-4254-4856-b27a-69ee552f7b05"), new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5325), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3875f869-95d6-48db-af08-b9ceb4269dc8"), null, null, null },
                    { new Guid("f3702547-4254-4856-b27a-69ee552f7b05"), new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5323), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("87e84192-096d-4e5f-bbb3-623e288e0a40"), null, null, null },
                    { new Guid("f3702547-4254-4856-b27a-69ee552f7b05"), new Guid("b2fea103-360c-414d-aa25-3318e809ba7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5320), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e648bc90-7582-41ce-b181-24539dfad1ff"), null, null, null },
                    { new Guid("f3702547-4254-4856-b27a-69ee552f7b05"), new Guid("7de7de3a-8899-4e54-ad22-beef3b925736"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5318), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1141765a-d899-47ee-9c34-10a1dc345d57"), null, null, null },
                    { new Guid("f3702547-4254-4856-b27a-69ee552f7b05"), new Guid("f1b54fe9-8d7f-4965-b038-82d6f58c20f3"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5315), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("93656f7b-c835-4543-b005-cedd696b8fb6"), null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), new Guid("46e92241-8ebb-49a3-bec6-922e95ad9e91"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5309), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fb1cd831-dfce-4f68-982f-a7df450f7e8e"), null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), new Guid("b8dc7a73-f1eb-437f-b53c-69d40aa42922"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5307), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2e59abe5-ad9a-4d72-8838-eb53865dad08"), null, null, null },
                    { new Guid("f3702547-4254-4856-b27a-69ee552f7b05"), new Guid("f1fa339e-f3de-43c8-98dd-220674e369d8"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5329), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4a64104e-cd94-4e9b-9337-473b7dbe6963"), null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5302), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("eefd82be-811f-41a0-9df2-2a62bb9abdf5"), null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), new Guid("855a1ef1-1896-44b5-8f41-2fd522992b05"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5296), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d266d9db-c193-4f51-b72c-607726dc7a11"), null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), new Guid("65bfc680-4a6f-4960-a371-d1fd28238a7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5294), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3f1747a9-9832-4f6b-916a-777e1ac2fada"), null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), new Guid("7de7de3a-8899-4e54-ad22-beef3b925736"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5291), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("271e5631-7257-45c2-857e-e6caf699157a"), null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), new Guid("f1b54fe9-8d7f-4965-b038-82d6f58c20f3"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5288), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("35946cb9-40fc-4e25-9bfe-e527f4ca2d91"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("409275c5-59f1-403d-b9d1-c27b80cad859"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5282), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("50835009-1488-4560-bf1d-f87e30bd0354"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("46e92241-8ebb-49a3-bec6-922e95ad9e91"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5280), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6a45d6d9-350e-40ab-961f-d5b8e7c3f515"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("b8dc7a73-f1eb-437f-b53c-69d40aa42922"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5275), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2764f9f7-63dc-45cc-8873-40640c1f42ed"), null, null, null },
                    { new Guid("c716162d-0420-4750-8a22-fd508337bc18"), new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5299), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dff1bd5f-46dc-432d-bc9e-152c36f80d55"), null, null, null },
                    { new Guid("8f6b0ce9-e290-44df-ad11-e76353d0109c"), new Guid("f1b54fe9-8d7f-4965-b038-82d6f58c20f3"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5373), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("23bbdc32-8e1f-4c28-bf74-dd27ccd8e7a6"), null, null, null },
                    { new Guid("8f6b0ce9-e290-44df-ad11-e76353d0109c"), new Guid("7de7de3a-8899-4e54-ad22-beef3b925736"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5377), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("55f7cef2-2182-40e0-9bc2-a887b1ff2208"), null, null, null },
                    { new Guid("8f6b0ce9-e290-44df-ad11-e76353d0109c"), new Guid("b2fea103-360c-414d-aa25-3318e809ba7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5380), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d2de09ba-4917-4f3f-8758-f1efe93dc873"), null, null, null },
                    { new Guid("91d34b82-0d70-4c77-93cd-1ad94cb83964"), new Guid("409275c5-59f1-403d-b9d1-c27b80cad859"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5409), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("587f52c1-373a-4674-8a21-478176cdd382"), null, null, null },
                    { new Guid("91d34b82-0d70-4c77-93cd-1ad94cb83964"), new Guid("46e92241-8ebb-49a3-bec6-922e95ad9e91"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5405), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6bc88332-fe15-4b71-9211-d9cfdf994858"), null, null, null },
                    { new Guid("91d34b82-0d70-4c77-93cd-1ad94cb83964"), new Guid("b8dc7a73-f1eb-437f-b53c-69d40aa42922"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5403), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("74a932c9-59fe-4790-a065-70c96b16227d"), null, null, null },
                    { new Guid("91d34b82-0d70-4c77-93cd-1ad94cb83964"), new Guid("f1fa339e-f3de-43c8-98dd-220674e369d8"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5400), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3ce23311-dbf3-4a73-ac86-e7d26e449973"), null, null, null },
                    { new Guid("91d34b82-0d70-4c77-93cd-1ad94cb83964"), new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5398), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fda7f108-6afa-4c10-9413-786d1d0350cf"), null, null, null },
                    { new Guid("91d34b82-0d70-4c77-93cd-1ad94cb83964"), new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5394), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("45db557f-51f0-4931-ac7a-a06e2f7e888a"), null, null, null },
                    { new Guid("f155a170-8454-4109-881c-64b8eb530db5"), new Guid("409275c5-59f1-403d-b9d1-c27b80cad859"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5436), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f4c69ee9-192a-42e1-86b8-2b786f553575"), null, null, null },
                    { new Guid("f155a170-8454-4109-881c-64b8eb530db5"), new Guid("46e92241-8ebb-49a3-bec6-922e95ad9e91"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5432), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("db139aca-00cf-4b01-a96d-7cfa95717db0"), null, null, null },
                    { new Guid("f155a170-8454-4109-881c-64b8eb530db5"), new Guid("b8dc7a73-f1eb-437f-b53c-69d40aa42922"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5430), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a99f3be3-fd95-4481-b2d3-acb0df3c18d0"), null, null, null },
                    { new Guid("f155a170-8454-4109-881c-64b8eb530db5"), new Guid("f1fa339e-f3de-43c8-98dd-220674e369d8"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5428), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4924dba1-178d-4341-8dbe-f21bf7bdcc10"), null, null, null },
                    { new Guid("f155a170-8454-4109-881c-64b8eb530db5"), new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5425), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d3894ac3-87b2-4dbd-abdb-5cc44aecf733"), null, null, null },
                    { new Guid("f155a170-8454-4109-881c-64b8eb530db5"), new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5422), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("80fea9a9-94a2-43bc-bdba-22953cdca02a"), null, null, null },
                    { new Guid("aa463805-60cb-4a2a-8efe-b26fb383b3ff"), new Guid("7de7de3a-8899-4e54-ad22-beef3b925736"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5368), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d1476d20-88b6-413a-ad14-a7e0ba5a58bf"), null, null, null },
                    { new Guid("aa463805-60cb-4a2a-8efe-b26fb383b3ff"), new Guid("f1b54fe9-8d7f-4965-b038-82d6f58c20f3"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5335), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("87e94c34-fb52-4f0e-b8fd-edb402829379"), null, null, null },
                    { new Guid("8f6b0ce9-e290-44df-ad11-e76353d0109c"), new Guid("f1fa339e-f3de-43c8-98dd-220674e369d8"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5388), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("deeb4987-8cdb-41b4-838d-7648460202e1"), null, null, null },
                    { new Guid("8f6b0ce9-e290-44df-ad11-e76353d0109c"), new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5385), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7c9453b6-c78d-4e82-8e4b-c0e2130550d6"), null, null, null },
                    { new Guid("8f6b0ce9-e290-44df-ad11-e76353d0109c"), new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5382), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("300f38f4-520c-46b6-9c1b-6e9168c5d6c5"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("f1fa339e-f3de-43c8-98dd-220674e369d8"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5272), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d5b934f3-f95b-4a50-a28a-785762133d34"), null, null, null },
                    { new Guid("742eb2ef-cb86-42bd-86c6-6df4842c63e8"), new Guid("b8dc7a73-f1eb-437f-b53c-69d40aa42922"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5413), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1048c61f-a3e4-4ee0-b2d6-4bfc4fe5faaf"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5270), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ffb83517-6770-4e7f-a8b2-66c03b60f407"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("24fd1f59-cc16-47e3-9e0a-8ed95170b27f"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5264), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b98bb2c9-2693-4a52-91dd-98b557a7e2a2"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("01e1a581-86c2-4d38-b085-4f2f58df023d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5153), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bf4b67d9-3835-4207-b653-f36de69b96c3"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("7befeacc-b434-480f-ab49-7051b646c3a6"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5148), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("25344786-8bd1-4370-b363-6fa97e5d6b04"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("409275c5-59f1-403d-b9d1-c27b80cad859"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4992), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a31f2138-bb21-41fc-8303-41f66bb71f2f"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("46e92241-8ebb-49a3-bec6-922e95ad9e91"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4990), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5798c785-acb7-4299-9934-c77901affe4f"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("b8dc7a73-f1eb-437f-b53c-69d40aa42922"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4988), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dc74cde2-506b-462a-b1db-7d1ec871a3e3"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("f1fa339e-f3de-43c8-98dd-220674e369d8"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4985), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7acc7767-3c90-407e-8e61-f752fd7ed67b"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4980), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b75fabdb-c736-4626-a231-701871a31dac"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("84754b64-f9db-4d39-b2db-4347f05464bb"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5156), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1516081c-32c4-4cc9-9422-0dbfab252964"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4977), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dbf5f1bd-056d-461e-8435-593c2754e052"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("855a1ef1-1896-44b5-8f41-2fd522992b05"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4971), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d13a92a1-4bbf-499c-a06e-225a0e2549f0"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("65bfc680-4a6f-4960-a371-d1fd28238a7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4968), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("11c9cb15-7ee3-4ba5-a50c-da6ab6e1d3d7"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("b2fea103-360c-414d-aa25-3318e809ba7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4966), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e364544-a071-4bd0-abaf-72bbf2583614"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("7de7de3a-8899-4e54-ad22-beef3b925736"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4961), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aaaeff72-b1d2-47d1-8495-63ca70b86765"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("f1b54fe9-8d7f-4965-b038-82d6f58c20f3"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4958), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a57be911-62fd-4628-9353-26ff82751577"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("84754b64-f9db-4d39-b2db-4347f05464bb"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4950), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ed0bbd3b-d489-41e0-b69d-711cdefdf898"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("01e1a581-86c2-4d38-b085-4f2f58df023d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4945), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ad07c09f-d64b-4580-a6d7-d3ff1b80a577"), null, null, null },
                    { new Guid("d7af7e94-e338-402d-8099-5963409b7b00"), new Guid("24fd1f59-cc16-47e3-9e0a-8ed95170b27f"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(4974), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aad6de02-3636-40d5-812f-8fea627dcf9a"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("f1b54fe9-8d7f-4965-b038-82d6f58c20f3"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5158), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f0050e93-5954-49dd-a8c8-9917173fd865"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("7de7de3a-8899-4e54-ad22-beef3b925736"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5164), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("943b836d-edfa-489b-b1d7-8b2eba663fe2"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("b2fea103-360c-414d-aa25-3318e809ba7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5168), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2536c5ec-c1e1-42c0-aee9-7e6496a458ed"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("855a1ef1-1896-44b5-8f41-2fd522992b05"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5262), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d9535650-64f6-45ef-a5a0-f06c0d04c915"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("65bfc680-4a6f-4960-a371-d1fd28238a7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5259), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("836dc3b8-2283-430d-84fe-54ee06701f21"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("b2fea103-360c-414d-aa25-3318e809ba7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5256), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("948b3e36-27d6-4e5b-9ca7-b22cc59ac6f0"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("7de7de3a-8899-4e54-ad22-beef3b925736"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5251), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("da1370b0-6699-499d-9c6f-15f56abf6a45"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("f1b54fe9-8d7f-4965-b038-82d6f58c20f3"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5248), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8107252-fcf9-4d19-a107-ed20104fe4a9"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("84754b64-f9db-4d39-b2db-4347f05464bb"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5246), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3b697ffb-86e0-4b60-94e5-497bc0b0e5c8"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("01e1a581-86c2-4d38-b085-4f2f58df023d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5243), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("adbd1554-53b1-4e29-a947-4572fa7b7593"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("7befeacc-b434-480f-ab49-7051b646c3a6"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5240), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6dea548e-e4a6-44a1-8a2f-4929a46907a9"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("409275c5-59f1-403d-b9d1-c27b80cad859"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5231), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0487835a-d0e5-4603-8e0f-603c0d527c7d"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("46e92241-8ebb-49a3-bec6-922e95ad9e91"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5229), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("db80cc41-1324-46a9-b45e-b73cbebbe872"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("b8dc7a73-f1eb-437f-b53c-69d40aa42922"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5226), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66658cfb-6747-4338-a674-8a33514bd752"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("f1fa339e-f3de-43c8-98dd-220674e369d8"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5221), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("464d92a9-3c52-46c8-a2ba-efb97b41fe14"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("e9974e4c-0490-4b4a-aba5-9265de14ca2d"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5181), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("895a5067-5ae1-44b3-b05d-3262ad881a71"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5178), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c600255a-706a-4a59-ae69-1638fd5a11ee"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("24fd1f59-cc16-47e3-9e0a-8ed95170b27f"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5175), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bf2fa961-3653-4278-b939-f1335aca0c37"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("855a1ef1-1896-44b5-8f41-2fd522992b05"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5172), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e28a26b7-d6fc-40a4-8b54-c8927b260c72"), null, null, null },
                    { new Guid("7f523476-7597-425f-830c-49158348ceb0"), new Guid("65bfc680-4a6f-4960-a371-d1fd28238a7a"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5170), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e1eaac1b-cbc2-4010-a9a0-4cc30e5f3fa8"), null, null, null },
                    { new Guid("c2efaed0-8683-4814-acdd-b4183d94afef"), new Guid("bbedbf8a-f8c6-4117-80f8-13faa59e70aa"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5268), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e79973fb-edc0-4d7e-b576-722c6a1cb7b7"), null, null, null },
                    { new Guid("742eb2ef-cb86-42bd-86c6-6df4842c63e8"), new Guid("46e92241-8ebb-49a3-bec6-922e95ad9e91"), null, new DateTimeOffset(new DateTime(2020, 7, 14, 0, 30, 49, 594, DateTimeKind.Unspecified).AddTicks(5416), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fb679bb0-8101-4140-a0b4-8eea6952b7eb"), null, null, null }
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
                name: "ix_reports_owner_user_id",
                table: "reports",
                column: "owner_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_reports_report_template_id",
                table: "reports",
                column: "report_template_id");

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
                name: "users");

            migrationBuilder.DropTable(
                name: "report_templates");

            migrationBuilder.DropTable(
                name: "companies");

            migrationBuilder.DropTable(
                name: "departments");

            migrationBuilder.DropTable(
                name: "modules");
        }
    }
}
