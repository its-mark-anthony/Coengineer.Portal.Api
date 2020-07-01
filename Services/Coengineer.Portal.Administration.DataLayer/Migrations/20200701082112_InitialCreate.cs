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
                    { new Guid("ee392bc9-babf-4593-870b-f977403b318a"), 1, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(3992), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("8688b91d-1e9f-48ca-897c-f9440cda1f10"), 10, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4129), new TimeSpan(0, 0, 0, 0, 0)), null, "Manage Reports", "TimesheetReportsManage", null, null, null },
                    { new Guid("df442dee-11dd-49cf-a013-ca09080a4378"), 8, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4126), new TimeSpan(0, 0, 0, 0, 0)), null, "View Reports", "TimesheetReportsView", null, null, null },
                    { new Guid("5b22e11a-b74b-4936-a825-415acf1627b3"), 7, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4119), new TimeSpan(0, 0, 0, 0, 0)), null, "Manage Entry", "TimesheetEntryManage", null, null, null },
                    { new Guid("231bb7ff-bfbb-401f-bede-01dbdde7dad0"), 5, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4114), new TimeSpan(0, 0, 0, 0, 0)), null, "View Entry", "TimesheetEntryView", null, null, null },
                    { new Guid("889cd7f8-cb2b-4b88-a294-75e9c979fb8e"), 6, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4104), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit Entry", "TimesheetEntryEdit", null, null, null },
                    { new Guid("9bd2e4f5-a62b-4553-9fef-4b7029bf89ab"), 9, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4122), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit Reports", "TimesheetReportsEdit", null, null, null },
                    { new Guid("5fcc0c5a-87fe-48a6-9be8-294563aa6a03"), 11, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4097), new TimeSpan(0, 0, 0, 0, 0)), null, "View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("f3d18e5a-e18b-4970-bbd4-a4a903b4664e"), 12, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4091), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("ef7044a9-fca3-4d71-8183-211990fb0eb0"), 4, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4087), new TimeSpan(0, 0, 0, 0, 0)), null, "Manage Other Timesheets", "TimesheetsManage", null, null, null },
                    { new Guid("5d0f797b-91b7-480a-9d8a-b10a2eefa2c8"), 3, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4084), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("012ce817-3a54-413d-b5ac-b4f9c28f4012"), 2, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4078), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("ed74191f-5b0d-4270-84f0-450272b58ab2"), 13, null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 511, DateTimeKind.Unspecified).AddTicks(4101), new TimeSpan(0, 0, 0, 0, 0)), null, "Manage Timeoff", "TimeOffManage", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 510, DateTimeKind.Unspecified).AddTicks(3758), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 504, DateTimeKind.Unspecified).AddTicks(7913), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 510, DateTimeKind.Unspecified).AddTicks(3713), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("3ca2298a-fb13-44be-8bba-ad66188c5eaa"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 510, DateTimeKind.Unspecified).AddTicks(3744), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 510, DateTimeKind.Unspecified).AddTicks(3748), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("0dafaa67-ea8f-4123-b1c8-e90f26a08cad"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 510, DateTimeKind.Unspecified).AddTicks(3751), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 510, DateTimeKind.Unspecified).AddTicks(3756), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("88f42e31-4812-486c-a157-e1597218cce7"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 510, DateTimeKind.Unspecified).AddTicks(3761), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("ee392bc9-babf-4593-870b-f977403b318a"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7021), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b56bcb08-6e14-406b-b06b-15d3d3dd521f"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("5fcc0c5a-87fe-48a6-9be8-294563aa6a03"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7394), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ffd44cf0-8324-46be-8fc7-3c3461842fbf"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("f3d18e5a-e18b-4970-bbd4-a4a903b4664e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7397), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8f0a2cf0-e474-4826-8144-8acfdf579fba"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("ed74191f-5b0d-4270-84f0-450272b58ab2"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7399), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9dc40b33-7932-45c2-9d54-c81b44e3b77f"), null, null, null },
                    { new Guid("0dafaa67-ea8f-4123-b1c8-e90f26a08cad"), new Guid("231bb7ff-bfbb-401f-bede-01dbdde7dad0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7410), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("07860637-953b-48db-b70c-32b216e0ba00"), null, null, null },
                    { new Guid("0dafaa67-ea8f-4123-b1c8-e90f26a08cad"), new Guid("889cd7f8-cb2b-4b88-a294-75e9c979fb8e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7414), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("309ac4e2-e55c-4925-b76c-d623a760b68b"), null, null, null },
                    { new Guid("0dafaa67-ea8f-4123-b1c8-e90f26a08cad"), new Guid("df442dee-11dd-49cf-a013-ca09080a4378"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7416), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2bf0f9f9-366b-4fcc-9fa5-35ba12f75b50"), null, null, null },
                    { new Guid("0dafaa67-ea8f-4123-b1c8-e90f26a08cad"), new Guid("9bd2e4f5-a62b-4553-9fef-4b7029bf89ab"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7418), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5efa1104-7912-4bf3-9fcf-ed35f4f8be0b"), null, null, null },
                    { new Guid("0dafaa67-ea8f-4123-b1c8-e90f26a08cad"), new Guid("5fcc0c5a-87fe-48a6-9be8-294563aa6a03"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7423), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("27374147-9c09-4c45-a475-dbbdcfd54c1f"), null, null, null },
                    { new Guid("0dafaa67-ea8f-4123-b1c8-e90f26a08cad"), new Guid("f3d18e5a-e18b-4970-bbd4-a4a903b4664e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7426), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d7bc12ab-ccc5-43f3-a680-7e28ab9a7e0b"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("231bb7ff-bfbb-401f-bede-01dbdde7dad0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7430), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1943b76b-2d31-4cfd-b65d-43e572d8379b"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("889cd7f8-cb2b-4b88-a294-75e9c979fb8e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7433), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("473d4f31-5373-47ca-94f3-9ab57da1ba9b"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("5b22e11a-b74b-4936-a825-415acf1627b3"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7436), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f5f0a5fc-47d9-4117-9c3a-44fcb0daa8fc"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("df442dee-11dd-49cf-a013-ca09080a4378"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7438), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("441eb60e-4342-42ea-bffa-579b30157a0e"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("9bd2e4f5-a62b-4553-9fef-4b7029bf89ab"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7441), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4f70f0de-ce46-45cf-9e1e-a105f59550f6"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("8688b91d-1e9f-48ca-897c-f9440cda1f10"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7444), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fd0086f8-da03-4bdf-a2fd-43313c396582"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("5fcc0c5a-87fe-48a6-9be8-294563aa6a03"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7448), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8bc4f87c-6454-4e28-88f5-d9ec1ffe793f"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("f3d18e5a-e18b-4970-bbd4-a4a903b4664e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7450), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("431c801d-265d-4786-8bb0-0b12bf2ca14d"), null, null, null },
                    { new Guid("88f42e31-4812-486c-a157-e1597218cce7"), new Guid("9bd2e4f5-a62b-4553-9fef-4b7029bf89ab"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7467), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("506c7e9f-e853-4944-9c9b-6924fc30d9c4"), null, null, null },
                    { new Guid("88f42e31-4812-486c-a157-e1597218cce7"), new Guid("df442dee-11dd-49cf-a013-ca09080a4378"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7465), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9fc3b2e3-36a2-4a56-baf2-8b732af323f2"), null, null, null },
                    { new Guid("88f42e31-4812-486c-a157-e1597218cce7"), new Guid("889cd7f8-cb2b-4b88-a294-75e9c979fb8e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7462), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e0cd3ad3-a791-46c6-8488-fb69e2e3dbed"), null, null, null },
                    { new Guid("88f42e31-4812-486c-a157-e1597218cce7"), new Guid("231bb7ff-bfbb-401f-bede-01dbdde7dad0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7459), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("17680257-fd46-43b4-9896-f3d7910d39cd"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("ed74191f-5b0d-4270-84f0-450272b58ab2"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7501), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6260fee1-24a8-43e1-8c9b-ec77cbff475b"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("f3d18e5a-e18b-4970-bbd4-a4a903b4664e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7499), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0b565c4d-6aaf-49fd-9682-2caba3aaf95f"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("8688b91d-1e9f-48ca-897c-f9440cda1f10"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7392), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("47d0aec5-9999-4a68-8c35-2e6e76bcb28c"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("5fcc0c5a-87fe-48a6-9be8-294563aa6a03"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7495), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("74101807-defc-49ec-a7cd-3990e11dea12"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("9bd2e4f5-a62b-4553-9fef-4b7029bf89ab"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7489), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b1f07436-a515-441e-b7d5-e81d9fc76771"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("df442dee-11dd-49cf-a013-ca09080a4378"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7487), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("010039c3-4f6a-48fe-ba57-c85e624eebe5"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("5b22e11a-b74b-4936-a825-415acf1627b3"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7484), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b2a92367-3739-4338-bbad-74a0dd014e11"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("889cd7f8-cb2b-4b88-a294-75e9c979fb8e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7482), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e2fe0c99-4cbe-4f42-ae86-42643a98cfd9"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("231bb7ff-bfbb-401f-bede-01dbdde7dad0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7479), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d56d8c7b-bf9f-4245-8e29-a39ab3b39741"), null, null, null },
                    { new Guid("c72ef278-9e7c-4b1a-b125-34eb396f3b90"), new Guid("ed74191f-5b0d-4270-84f0-450272b58ab2"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7453), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6e2edfe7-65a5-4ea0-a3db-3ab733e3acf3"), null, null, null },
                    { new Guid("87830a4e-a546-4fb9-9017-272f8c3e4f74"), new Guid("8688b91d-1e9f-48ca-897c-f9440cda1f10"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7492), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9912d69b-01f4-4f20-9553-704f4bd5c3d3"), null, null, null },
                    { new Guid("88f42e31-4812-486c-a157-e1597218cce7"), new Guid("5fcc0c5a-87fe-48a6-9be8-294563aa6a03"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7469), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("84f628f6-6a78-47f7-86d1-ac0a88ef82f9"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("9bd2e4f5-a62b-4553-9fef-4b7029bf89ab"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7387), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1f39d3e1-79c6-423b-bdd7-87cd58ff884a"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("5b22e11a-b74b-4936-a825-415acf1627b3"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7382), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("38d0ef70-29ba-4874-8eec-a68327d277d6"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("012ce817-3a54-413d-b5ac-b4f9c28f4012"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7102), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ad92e7c-a4a0-4ad2-805b-6cd265e7b325"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("5d0f797b-91b7-480a-9d8a-b10a2eefa2c8"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7107), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d75a46fa-ecb8-4fb6-8850-82fabf8180c7"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("ef7044a9-fca3-4d71-8183-211990fb0eb0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7117), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("04236ac1-1a13-4ee4-b3f9-197619201144"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("231bb7ff-bfbb-401f-bede-01dbdde7dad0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7119), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("46849e8e-53ba-4c2b-bcc6-169a8674bd66"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("889cd7f8-cb2b-4b88-a294-75e9c979fb8e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7125), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("31771cd2-fdb7-4ce8-b51e-3e485ba538cc"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("5b22e11a-b74b-4936-a825-415acf1627b3"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7128), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b96919a-1aed-48d0-aa8c-f153c65b52f8"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("df442dee-11dd-49cf-a013-ca09080a4378"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7131), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e3f64315-6ab8-466a-b2a5-1233f0e04df7"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("9bd2e4f5-a62b-4553-9fef-4b7029bf89ab"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7139), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("440ec084-025c-446b-b2c5-348c33ef325a"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("8688b91d-1e9f-48ca-897c-f9440cda1f10"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7143), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0e5f5e8a-4dee-4c12-b30e-e967a1ce528d"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("5fcc0c5a-87fe-48a6-9be8-294563aa6a03"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7146), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("62b2384b-98c7-4454-ba9d-aab9a819ca30"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("f3d18e5a-e18b-4970-bbd4-a4a903b4664e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7151), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("81f6526a-a990-4a4e-87e8-1dd905db159f"), null, null, null },
                    { new Guid("64baac18-2f73-4bb8-8bb9-5687176ee9fd"), new Guid("ed74191f-5b0d-4270-84f0-450272b58ab2"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7153), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f83c8a03-0e25-435a-b986-abe4498bc3b1"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("ee392bc9-babf-4593-870b-f977403b318a"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7317), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("037ee879-3bfb-427f-9d96-081d3392c0f9"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("012ce817-3a54-413d-b5ac-b4f9c28f4012"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7322), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("245f010f-446b-4822-abc9-1d72a397a159"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("5d0f797b-91b7-480a-9d8a-b10a2eefa2c8"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7324), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a791a3d7-8cc4-4799-8f4c-60a678d384df"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("ef7044a9-fca3-4d71-8183-211990fb0eb0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7327), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b9e6ae69-fae5-48ee-bb12-317f41396bcf"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("231bb7ff-bfbb-401f-bede-01dbdde7dad0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7330), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cd64aa11-2c8f-4dd4-be32-54541c2b853f"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("889cd7f8-cb2b-4b88-a294-75e9c979fb8e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7379), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("24f9c156-a351-4789-832e-e0d7483b898d"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("231bb7ff-bfbb-401f-bede-01dbdde7dad0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7376), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a95ccd14-189c-43e6-9982-c0ac3d5121e9"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("ef7044a9-fca3-4d71-8183-211990fb0eb0"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7374), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("37acca09-f033-4bf5-8e7c-1e50a9fc765b"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("5d0f797b-91b7-480a-9d8a-b10a2eefa2c8"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7371), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("07445b69-b42f-4c9a-bd0e-38735e623a83"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("012ce817-3a54-413d-b5ac-b4f9c28f4012"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7369), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9b397fd9-a285-4c65-b2e0-2e9b63d651ea"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("ee392bc9-babf-4593-870b-f977403b318a"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7363), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("695968e2-9eb5-4c1a-895d-f725bc59d647"), null, null, null },
                    { new Guid("f01b7769-ffd5-4eff-b1fd-437336392f4a"), new Guid("df442dee-11dd-49cf-a013-ca09080a4378"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7385), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("061e5a1e-0cec-4e63-8c93-1987da319d30"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("ed74191f-5b0d-4270-84f0-450272b58ab2"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7355), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a3911f2d-85f0-4e6b-9de0-15bb1d84d5ce"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("5fcc0c5a-87fe-48a6-9be8-294563aa6a03"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7350), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1c8b9e98-08c6-4c1d-9d2e-79d5e7be790e"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("8688b91d-1e9f-48ca-897c-f9440cda1f10"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7348), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aed9614f-7d7b-49d6-9c38-12ce3162063a"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("9bd2e4f5-a62b-4553-9fef-4b7029bf89ab"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7344), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fc75de9f-7f10-4a5e-a788-52135a015319"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("df442dee-11dd-49cf-a013-ca09080a4378"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7342), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3fa963e3-0882-45f7-952c-0ce2e4441258"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("5b22e11a-b74b-4936-a825-415acf1627b3"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7339), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5bce43da-1af3-40cb-9637-f8ba8b4ff7a7"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("889cd7f8-cb2b-4b88-a294-75e9c979fb8e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7333), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b6296cd1-c6b2-4244-bb53-870a7b45f6f4"), null, null, null },
                    { new Guid("efb2eab4-b124-42bd-bc48-17fb3f1325bf"), new Guid("f3d18e5a-e18b-4970-bbd4-a4a903b4664e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7353), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0a4799e5-5ede-4e34-ad89-b1221c0f651f"), null, null, null },
                    { new Guid("88f42e31-4812-486c-a157-e1597218cce7"), new Guid("f3d18e5a-e18b-4970-bbd4-a4a903b4664e"), null, new DateTimeOffset(new DateTime(2020, 7, 1, 8, 21, 12, 513, DateTimeKind.Unspecified).AddTicks(7474), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7f1fc372-356f-4fd1-8ef6-915fc2e91976"), null, null, null }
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
