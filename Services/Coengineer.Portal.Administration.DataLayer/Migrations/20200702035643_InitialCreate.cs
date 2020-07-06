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
                    { new Guid("8e0dbb9b-c7e2-477d-952b-0f1429f2383c"), 1, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(6930), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("280c03b5-3ba6-4690-b0c5-3615e6d1cf75"), 12, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7097), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("0a9c7b24-47ce-4bd7-aaf2-e393a0027cdc"), 10, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7094), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("fdaf4a26-a8d3-417e-bffd-adad76650862"), 11, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7090), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("79c9ca09-6985-473f-8e54-868667563500"), 7, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7081), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("0a4471b3-1df0-4563-a1da-e3738dfb6149"), 8, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7078), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("4458ef7f-5385-415f-be49-b4703905b395"), 6, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7073), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null },
                    { new Guid("01afb480-c9d7-4eb0-8a44-e2e9dde3bac3"), 9, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7085), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("ffe836b0-e918-4653-8f8d-f6544f1a918f"), 5, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7057), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("79114b05-793d-4c33-a9cc-049afb52ae5a"), 15, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7054), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("c0b4cfa6-09d6-4768-b451-eaebc65dfcd6"), 13, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7046), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("e0171812-87f7-403d-874e-15108ce8164d"), 14, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7035), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("876f0a19-83c5-422e-bfe2-c6bb7d27a385"), 3, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7031), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("df91fbc7-38a9-441e-9778-b58ce98e4492"), 2, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7025), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("dc91442a-c9e8-43cc-986a-93286a7a812b"), 4, null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 1, DateTimeKind.Unspecified).AddTicks(7070), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 0, DateTimeKind.Unspecified).AddTicks(4838), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 42, 994, DateTimeKind.Unspecified).AddTicks(7661), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 0, DateTimeKind.Unspecified).AddTicks(4732), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("71f1d811-24f2-465b-9d0e-4710df1bd6f6"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 0, DateTimeKind.Unspecified).AddTicks(4805), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 0, DateTimeKind.Unspecified).AddTicks(4810), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 0, DateTimeKind.Unspecified).AddTicks(4825), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 0, DateTimeKind.Unspecified).AddTicks(4835), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 0, DateTimeKind.Unspecified).AddTicks(4840), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("8e0dbb9b-c7e2-477d-952b-0f1429f2383c"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2390), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6164f66d-f9ed-46d5-8f41-e93aa03abab2"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("280c03b5-3ba6-4690-b0c5-3615e6d1cf75"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2836), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("23d7b4e1-c690-4e45-8622-16c55f762898"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("fdaf4a26-a8d3-417e-bffd-adad76650862"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2833), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c594336f-1d29-4312-b302-576f9bf36fb7"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("0a9c7b24-47ce-4bd7-aaf2-e393a0027cdc"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2831), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c2c4eca2-e1d4-40c7-908d-8ee021188948"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("0a4471b3-1df0-4563-a1da-e3738dfb6149"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2827), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("630d86ce-5a11-4999-975b-0ca218b75f39"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("79c9ca09-6985-473f-8e54-868667563500"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2825), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e2ee95cd-8836-4371-a927-ff30a23e6ad2"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("4458ef7f-5385-415f-be49-b4703905b395"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2823), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("304c23e7-df86-4e8d-a902-fad70b8f13b4"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("ffe836b0-e918-4653-8f8d-f6544f1a918f"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2820), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b933578-29a0-4550-912a-dce4c8a28c2c"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("dc91442a-c9e8-43cc-986a-93286a7a812b"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2817), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cf4c6d4b-8934-41a8-b6b2-31740fdd0a50"), null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), new Guid("e0171812-87f7-403d-874e-15108ce8164d"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2810), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("307cf32d-4f79-4677-b4fb-47979c66408b"), null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), new Guid("c0b4cfa6-09d6-4768-b451-eaebc65dfcd6"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2807), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5b7f02b1-fe8c-4e66-bf19-3d8403ce2401"), null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), new Guid("fdaf4a26-a8d3-417e-bffd-adad76650862"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2805), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("db3ededc-337e-4ac9-8879-523abaf44dc2"), null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), new Guid("0a9c7b24-47ce-4bd7-aaf2-e393a0027cdc"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2802), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("caa05990-4190-4444-9de3-97812c37d1d8"), null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), new Guid("0a4471b3-1df0-4563-a1da-e3738dfb6149"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2799), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("049582b7-1891-4058-8b67-79f0c9e26742"), null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), new Guid("79c9ca09-6985-473f-8e54-868667563500"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2797), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2fc3acb3-df1e-4244-85f4-1ea2304ce81c"), null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), new Guid("ffe836b0-e918-4653-8f8d-f6544f1a918f"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2794), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8aae24c0-d452-4a81-b7fb-8d00d9871395"), null, null, null },
                    { new Guid("d10c9fac-0187-4ac0-b88f-e87542e8a441"), new Guid("dc91442a-c9e8-43cc-986a-93286a7a812b"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2791), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("900df7fd-1783-4451-b14c-48d73422dcf1"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("79114b05-793d-4c33-a9cc-049afb52ae5a"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2779), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8493e994-cc4d-4a0d-ac3e-22117bc391a8"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("c0b4cfa6-09d6-4768-b451-eaebc65dfcd6"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2840), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e3bef2a-b41a-4fc8-a0f1-b0d445eaab8d"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("e0171812-87f7-403d-874e-15108ce8164d"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2776), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4d2ba272-353a-46bd-9bb2-df35f10d2d05"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("e0171812-87f7-403d-874e-15108ce8164d"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2843), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("22913128-ac59-48b0-9ae9-5d44a650ac6e"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("dc91442a-c9e8-43cc-986a-93286a7a812b"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2876), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("de06ddd0-0305-45b1-bb29-4e79b8140282"), null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), new Guid("fdaf4a26-a8d3-417e-bffd-adad76650862"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2867), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e0d2bd8e-b521-4378-a7ad-e327981069cf"), null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), new Guid("0a9c7b24-47ce-4bd7-aaf2-e393a0027cdc"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2861), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2941a66c-f73c-4c03-b5d2-573cf9d48e68"), null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), new Guid("0a4471b3-1df0-4563-a1da-e3738dfb6149"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2859), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("32d30c34-908f-4a0c-88fc-c833f3fc9b39"), null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), new Guid("79c9ca09-6985-473f-8e54-868667563500"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2857), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("78df387e-469b-4a54-b983-54feb5c618c2"), null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), new Guid("ffe836b0-e918-4653-8f8d-f6544f1a918f"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2854), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("623b69aa-7a38-44c4-8f17-fae0779ad4c8"), null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), new Guid("dc91442a-c9e8-43cc-986a-93286a7a812b"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2851), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a49dd85a-8b65-4b12-9803-d1cc93a6fb76"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("79114b05-793d-4c33-a9cc-049afb52ae5a"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2911), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0460cc18-4751-483f-86c9-16cbb908d7d3"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("e0171812-87f7-403d-874e-15108ce8164d"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2909), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("68dee81f-a994-4e8c-a552-a1036c794807"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("c0b4cfa6-09d6-4768-b451-eaebc65dfcd6"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2906), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c3a45917-91bd-4b32-b09e-a37f2c86799b"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("280c03b5-3ba6-4690-b0c5-3615e6d1cf75"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2903), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a72e4d58-d634-4b8c-84ac-9e50dfcb630d"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("fdaf4a26-a8d3-417e-bffd-adad76650862"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2901), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ecf6059-7589-4452-a32f-8b5c69f0e6e5"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("0a9c7b24-47ce-4bd7-aaf2-e393a0027cdc"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2898), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("99120606-6e58-4473-9e7a-10a9a5ac12e3"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("01afb480-c9d7-4eb0-8a44-e2e9dde3bac3"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2896), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("928a11c0-6b44-4c08-998f-3c9badf34638"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("0a4471b3-1df0-4563-a1da-e3738dfb6149"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2891), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ad97f93f-1a4c-4e9e-b3ca-2c7c755461c5"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("79c9ca09-6985-473f-8e54-868667563500"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2889), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("910879de-862a-4d49-9980-2b6385658c61"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("4458ef7f-5385-415f-be49-b4703905b395"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2882), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d4469afa-0c0d-4045-8df5-5b3032bcc300"), null, null, null },
                    { new Guid("612d407f-93f3-4168-af9f-7846499749f0"), new Guid("ffe836b0-e918-4653-8f8d-f6544f1a918f"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2879), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("05e62e9e-525d-4ed1-a3be-fbed908d9921"), null, null, null },
                    { new Guid("5a2bf29b-2928-49d3-94d1-d656de43b189"), new Guid("79114b05-793d-4c33-a9cc-049afb52ae5a"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2845), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3954dd67-0c3d-42de-9636-1d57b71a7c3b"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("c0b4cfa6-09d6-4768-b451-eaebc65dfcd6"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2774), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bd8d9cd6-8a27-4e20-b081-c6c17f3477ea"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("280c03b5-3ba6-4690-b0c5-3615e6d1cf75"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2771), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ec95885-f421-43e7-b4eb-7b2ecb393b27"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("fdaf4a26-a8d3-417e-bffd-adad76650862"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2769), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("48e4f133-cc0c-4555-8266-a67edca8b3ef"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("876f0a19-83c5-422e-bfe2-c6bb7d27a385"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2696), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("dade5950-3573-4c10-9547-baacdec6070b"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("df91fbc7-38a9-441e-9778-b58ce98e4492"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2693), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("69409380-9d1d-45e7-b410-17e72d2b63c0"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("8e0dbb9b-c7e2-477d-952b-0f1429f2383c"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2688), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5a71473b-db54-4b57-9b55-0faf47c53021"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("79114b05-793d-4c33-a9cc-049afb52ae5a"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2528), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("13af062d-791e-4d1b-bb02-ca3783b5e70c"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("e0171812-87f7-403d-874e-15108ce8164d"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2525), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f873bba3-5b07-454f-95e7-da938e0fa27a"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("c0b4cfa6-09d6-4768-b451-eaebc65dfcd6"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2521), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("faa25f6a-6ae8-426e-a9c9-6c057186835f"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("280c03b5-3ba6-4690-b0c5-3615e6d1cf75"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2518), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("913908ac-6a65-41dd-baac-4a9e309d1e07"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("fdaf4a26-a8d3-417e-bffd-adad76650862"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2515), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a2ee7b8b-b7bc-496e-8d96-7f5ef05e4196"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("0a9c7b24-47ce-4bd7-aaf2-e393a0027cdc"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2507), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bab25cc7-a2fe-43d9-9549-1fb633ec3f80"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("01afb480-c9d7-4eb0-8a44-e2e9dde3bac3"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2503), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ec337678-b94c-46be-af3b-56f641e5fd77"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("0a4471b3-1df0-4563-a1da-e3738dfb6149"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2500), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("088dffa1-ea2c-441e-902a-e529a40e816b"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("79c9ca09-6985-473f-8e54-868667563500"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2498), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("39683bd6-2150-42a0-8a77-791d15197f54"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("4458ef7f-5385-415f-be49-b4703905b395"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2495), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e9d6b931-f207-4451-ac75-015b44c0b1f5"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("ffe836b0-e918-4653-8f8d-f6544f1a918f"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2477), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("40697d38-cc70-4940-9910-74c95a8f439f"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("dc91442a-c9e8-43cc-986a-93286a7a812b"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2475), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d26facf3-b20e-4150-934b-f82e2ea7414f"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("876f0a19-83c5-422e-bfe2-c6bb7d27a385"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2472), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e6337efe-bf62-47b6-bad6-f471c153f1d8"), null, null, null },
                    { new Guid("d2f8ec24-afa0-42af-9ec9-c18de45f8ac8"), new Guid("df91fbc7-38a9-441e-9778-b58ce98e4492"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2467), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8651f7c5-fb47-4ed6-b248-bb8e604df010"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("dc91442a-c9e8-43cc-986a-93286a7a812b"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2698), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0eb7b58d-57cc-4b1e-83d7-b76af14c682d"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("ffe836b0-e918-4653-8f8d-f6544f1a918f"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2701), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("abe985d9-367c-4156-a190-26bc978ebd96"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("4458ef7f-5385-415f-be49-b4703905b395"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2704), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9644fd4a-b1f5-4414-8171-63377b2238d5"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("79c9ca09-6985-473f-8e54-868667563500"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2709), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e717a207-3979-4455-b7b6-92c9514e768d"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("0a9c7b24-47ce-4bd7-aaf2-e393a0027cdc"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2766), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0a584141-8d94-4866-97df-4040c57c8ef4"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("01afb480-c9d7-4eb0-8a44-e2e9dde3bac3"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2763), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7bf5cd61-b1ba-4e96-8309-4cadc08e4bbe"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("0a4471b3-1df0-4563-a1da-e3738dfb6149"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2761), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5c3ac26e-066a-444f-ab27-91260f74cba9"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("79c9ca09-6985-473f-8e54-868667563500"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2756), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("66263b54-7bf6-4b4b-a319-529f9f0f4bea"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("4458ef7f-5385-415f-be49-b4703905b395"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2754), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a69736ab-f20e-492e-8bea-763166e67d31"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("ffe836b0-e918-4653-8f8d-f6544f1a918f"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2750), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9986e489-e10c-4342-a00a-f9cfb55b7f48"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("dc91442a-c9e8-43cc-986a-93286a7a812b"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2748), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("58e232fc-b983-484f-a3db-ef911d0e1b31"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("876f0a19-83c5-422e-bfe2-c6bb7d27a385"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2745), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1de6b416-9012-4e49-a744-eb42dbe27ac1"), null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), new Guid("c0b4cfa6-09d6-4768-b451-eaebc65dfcd6"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2869), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f8642096-cf5b-43db-a953-298d5e9a93d7"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("df91fbc7-38a9-441e-9778-b58ce98e4492"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2742), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aaec7266-60c5-4c54-b39a-8291ca363d43"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("79114b05-793d-4c33-a9cc-049afb52ae5a"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2731), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("10565923-e1a2-4d34-86f5-572a2f7e6992"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("e0171812-87f7-403d-874e-15108ce8164d"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2727), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2d265897-26df-4fb9-969b-1dc8b1c4a79c"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("c0b4cfa6-09d6-4768-b451-eaebc65dfcd6"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2725), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1134e0e1-bd82-4b47-80e1-f3313fb52508"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("280c03b5-3ba6-4690-b0c5-3615e6d1cf75"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2722), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("43266183-1903-4770-a275-9223d7a54db4"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("fdaf4a26-a8d3-417e-bffd-adad76650862"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2720), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("50a12f14-bf90-4ed8-8467-51460a93b446"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("0a9c7b24-47ce-4bd7-aaf2-e393a0027cdc"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2717), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a6348cfb-0c6d-48d7-957d-e46548381b68"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("01afb480-c9d7-4eb0-8a44-e2e9dde3bac3"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2714), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7aa9cb7b-5e79-433f-bd37-b0db405e8873"), null, null, null },
                    { new Guid("5f8b3d3c-e71c-4d2c-a06d-3c9627038709"), new Guid("0a4471b3-1df0-4563-a1da-e3738dfb6149"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2712), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3d1e8e1e-5f4a-4d7c-bfbb-6563258e11dc"), null, null, null },
                    { new Guid("a6dbfafd-9cd8-42f9-93ed-74e5b4fda0df"), new Guid("8e0dbb9b-c7e2-477d-952b-0f1429f2383c"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2739), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("76da6988-7b17-4787-a2ad-6d9667acbcfb"), null, null, null },
                    { new Guid("a1848f09-9683-4238-8bcb-b689b82693e2"), new Guid("e0171812-87f7-403d-874e-15108ce8164d"), null, new DateTimeOffset(new DateTime(2020, 7, 2, 3, 56, 43, 4, DateTimeKind.Unspecified).AddTicks(2871), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2fde9dbe-db27-4aee-ba00-38ebb3528eb7"), null, null, null }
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
