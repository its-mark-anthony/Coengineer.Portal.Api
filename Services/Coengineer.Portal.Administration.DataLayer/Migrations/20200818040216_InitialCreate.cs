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
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 724, DateTimeKind.Unspecified).AddTicks(609), new TimeSpan(0, 0, 0, 0, 0)), null, "A rock solid partner for engineering and electrical services, we're the team you need in your corner.", "Coengineer", null, null, null },
                    { new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 724, DateTimeKind.Unspecified).AddTicks(663), new TimeSpan(0, 0, 0, 0, 0)), null, "Lend Lease", "Lend Lease", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "id", "code", "created_by", "created_on", "creator_id", "description", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("db68e4ca-4042-49fd-ab84-a27c3247d193"), 18, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8258), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Companies", "CompanyManage", null, null, null },
                    { new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), 16, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8254), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Companies", "CompanyView", null, null, null },
                    { new Guid("980c1684-f865-44a3-a361-201abd15dc20"), 12, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8247), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Reports", "ReportManage", null, null, null },
                    { new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), 10, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8244), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Reports", "ReportView", null, null, null },
                    { new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), 11, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8240), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Reports", "ReportEdit", null, null, null },
                    { new Guid("0992c8fe-a3b7-4cd2-9a3f-d1b87e3711b4"), 9, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8235), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Project", "ProjectManage", null, null, null },
                    { new Guid("05041266-81b9-4a8c-a825-d8d6e19585e3"), 7, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8231), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Project", "ProjectView", null, null, null },
                    { new Guid("93dd531a-d898-4b96-b6e0-cc3dc329a427"), 8, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8228), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Project", "ProjectEdit", null, null, null },
                    { new Guid("6d778e92-2515-4138-9402-052cb56134f7"), 17, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8251), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Companies", "CompanyEdit", null, null, null },
                    { new Guid("8bf2c387-792c-4202-bb44-33695e5c277e"), 4, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8221), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timesheet", "TimesheetView", null, null, null },
                    { new Guid("a1a51366-4312-40b4-b11f-09c09a8453cf"), 5, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8217), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timesheet", "TimesheetEdit", null, null, null },
                    { new Guid("44910141-6a21-4651-b272-7e96a1edb55b"), 15, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8214), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timeoff", "TimeOffManage", null, null, null },
                    { new Guid("e5823147-37af-43c4-a845-c0363135c66f"), 13, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8210), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Timeoff", "TimeOffView", null, null, null },
                    { new Guid("0bf64c35-2110-4e1f-b4b1-8384b4816619"), 14, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8197), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Timeoff", "TimeOffEdit", null, null, null },
                    { new Guid("13d08505-3800-4c49-8d82-2c5a6e0aff58"), 3, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8194), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Assign Roles", "RoleManage", null, null, null },
                    { new Guid("350592af-7025-47c0-a5ee-ef092b8c4fe4"), 2, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8189), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Edit Roles", "RoleEdit", null, null, null },
                    { new Guid("e4330c12-ed96-4914-a124-07e3c243230e"), 1, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8112), new TimeSpan(0, 0, 0, 0, 0)), null, "Can View Roles", "RoleView", null, null, null },
                    { new Guid("a6d4df0d-0a93-4650-806d-84f0c8d85c61"), 6, null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 726, DateTimeKind.Unspecified).AddTicks(8224), new TimeSpan(0, 0, 0, 0, 0)), null, "Can Manage Timesheet", "TimesheetManage", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "positions",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "name", "type", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("32db52ec-dd40-495c-9663-28e2cd1df759"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 723, DateTimeKind.Unspecified).AddTicks(4459), new TimeSpan(0, 0, 0, 0, 0)), null, "Project Manager", 1, null, null, null },
                    { new Guid("b65ec5a0-4b7f-4b87-8ae3-c10c95186b82"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 723, DateTimeKind.Unspecified).AddTicks(4454), new TimeSpan(0, 0, 0, 0, 0)), null, "Software Engineer", 1, null, null, null },
                    { new Guid("75aa6a70-f6e1-435c-b419-f0196e07f0cb"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 719, DateTimeKind.Unspecified).AddTicks(6330), new TimeSpan(0, 0, 0, 0, 0)), null, "Manager", 1, null, null, null },
                    { new Guid("2bc69fcd-64ba-4680-8c00-d6bda84cfe80"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 723, DateTimeKind.Unspecified).AddTicks(4412), new TimeSpan(0, 0, 0, 0, 0)), null, "Supervisor", 1, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "created_by", "created_on", "creator_id", "description", "is_system_admin", "name", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("761fad7a-ec09-4bf9-990a-770f166a2b20"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4144), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timeoffs", false, "TimeoffApprover", null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4023), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources including development resources", true, "SystemAdministrator", null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4112), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources", false, "InternalAdministrator", null, null, null },
                    { new Guid("835b130f-bb01-4085-8181-a4a2408348b3"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4123), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for supervisors", false, "InternalSupervisor", null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4127), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for managers", false, "InternalManager", null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4130), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for users", false, "InternalUser", null, null, null },
                    { new Guid("a2a0c4d1-73aa-4f3f-897c-241b0df236de"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4133), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timesheets and modify other timesheets", false, "TimesheetAdministrator", null, null, null },
                    { new Guid("9befed4d-5771-422b-97fb-d8f8f6489072"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4136), new TimeSpan(0, 0, 0, 0, 0)), null, "Can approve approve other timesheets", false, "TimesheetApprover", null, null, null },
                    { new Guid("4154f830-7fb6-4c95-87b6-20d5bea52ec1"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4138), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timesheets", false, "TimesheetUser", null, null, null },
                    { new Guid("114c5504-cf31-4bc9-adcc-33e130c63f5c"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4141), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage all resources for timeoffs and modify other timeoffs", false, "TimeoffAdministrator", null, null, null },
                    { new Guid("c760b27f-5c2e-4020-b2fc-14acc0bceb2e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 729, DateTimeKind.Unspecified).AddTicks(4149), new TimeSpan(0, 0, 0, 0, 0)), null, "Can view and manage own timeoffs", false, "TimeoffUser", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "company_positions",
                columns: new[] { "company_id", "position_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("75aa6a70-f6e1-435c-b419-f0196e07f0cb"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 724, DateTimeKind.Unspecified).AddTicks(2068), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("62f59e1b-badb-420c-b3e5-d85934f8c1a2"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("2bc69fcd-64ba-4680-8c00-d6bda84cfe80"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 724, DateTimeKind.Unspecified).AddTicks(2152), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("265dae1a-bc37-434b-88e5-fe930af810a3"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("b65ec5a0-4b7f-4b87-8ae3-c10c95186b82"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 724, DateTimeKind.Unspecified).AddTicks(2158), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f96d5322-4d64-4b2e-a4a2-817b4b0b79dc"), null, null, null },
                    { new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"), new Guid("32db52ec-dd40-495c-9663-28e2cd1df759"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 724, DateTimeKind.Unspecified).AddTicks(2163), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fae846ad-c337-45b7-ba5b-db10628705b2"), null, null, null }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "role_id", "permission_id", "created_by", "created_on", "creator_id", "id", "updated_by", "updated_on", "updater_id" },
                values: new object[,]
                {
                    { new Guid("a2a0c4d1-73aa-4f3f-897c-241b0df236de"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5600), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ca5f2da-36e7-44a6-9436-4273ae093f20"), null, null, null },
                    { new Guid("a2a0c4d1-73aa-4f3f-897c-241b0df236de"), new Guid("980c1684-f865-44a3-a361-201abd15dc20"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5597), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("73d1c848-9392-4dbc-a4a6-84f2e4d51f93"), null, null, null },
                    { new Guid("a2a0c4d1-73aa-4f3f-897c-241b0df236de"), new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5594), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("47dead19-2690-4133-8cf5-f864e87e4a0e"), null, null, null },
                    { new Guid("a2a0c4d1-73aa-4f3f-897c-241b0df236de"), new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5591), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("daeca28b-9b2f-477b-840b-be4095b6f3c0"), null, null, null },
                    { new Guid("a2a0c4d1-73aa-4f3f-897c-241b0df236de"), new Guid("a6d4df0d-0a93-4650-806d-84f0c8d85c61"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5589), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ee4078e2-fa7c-4d3b-9969-a6a7a2196d21"), null, null, null },
                    { new Guid("a2a0c4d1-73aa-4f3f-897c-241b0df236de"), new Guid("a1a51366-4312-40b4-b11f-09c09a8453cf"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5586), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0d5ce7cc-c8cc-408c-879e-ec56e6787c05"), null, null, null },
                    { new Guid("a2a0c4d1-73aa-4f3f-897c-241b0df236de"), new Guid("8bf2c387-792c-4202-bb44-33695e5c277e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5582), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9437fec0-5883-4e0c-b4c6-dd473cf24d03"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5572), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d50c3f75-40e5-415a-a640-b9e3e260ff36"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("0bf64c35-2110-4e1f-b4b1-8384b4816619"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5569), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("de851c9e-5705-4bad-9fc2-91d060d92a15"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("e5823147-37af-43c4-a845-c0363135c66f"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5566), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("03da4459-8142-4860-a68c-22e5fc7dccaf"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5560), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("00a27652-8b20-4633-8fa0-0328daeef2c9"), null, null, null },
                    { new Guid("9befed4d-5771-422b-97fb-d8f8f6489072"), new Guid("8bf2c387-792c-4202-bb44-33695e5c277e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5617), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f5bfd11c-ae66-45ab-885f-d72bea3c1241"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("93dd531a-d898-4b96-b6e0-cc3dc329a427"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5558), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("de38632f-a270-455b-8c3c-ba40d2b17130"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("05041266-81b9-4a8c-a825-d8d6e19585e3"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5555), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("be8c0df8-ae90-48b0-9de6-1a08b0a2f1d0"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("a1a51366-4312-40b4-b11f-09c09a8453cf"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5552), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("efcbd2f8-f364-47dc-a03f-b443e952c2d7"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("8bf2c387-792c-4202-bb44-33695e5c277e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5547), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("62e6d17f-0dc2-4819-a878-13ef795081c8"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("db68e4ca-4042-49fd-ab84-a27c3247d193"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5540), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("ac0abe7c-48e2-4a30-b34f-4ea39ddee451"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("6d778e92-2515-4138-9402-052cb56134f7"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5537), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5d66f8e8-825d-44f5-80a9-1e4a1808bb92"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5534), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2f974200-71c4-4db0-b9cd-61e87cd454a2"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("44910141-6a21-4651-b272-7e96a1edb55b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5532), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0e302228-288b-4fab-bc1f-f691bc60a21f"), null, null, null },
                    { new Guid("524e39e7-8746-403e-88be-054a5a383660"), new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5564), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("057dcfd5-9b2d-4fb7-b101-d589dcaa08c1"), null, null, null },
                    { new Guid("9befed4d-5771-422b-97fb-d8f8f6489072"), new Guid("a1a51366-4312-40b4-b11f-09c09a8453cf"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5620), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("82a421b4-443c-4db1-a9a9-99444643c396"), null, null, null },
                    { new Guid("9befed4d-5771-422b-97fb-d8f8f6489072"), new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5625), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("546b6062-ba95-427b-b508-ffad84e056eb"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("0bf64c35-2110-4e1f-b4b1-8384b4816619"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5529), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5fdf5343-7ece-46fa-8498-1c9ce596b2d0"), null, null, null },
                    { new Guid("c760b27f-5c2e-4020-b2fc-14acc0bceb2e"), new Guid("e5823147-37af-43c4-a845-c0363135c66f"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5663), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2b95309f-ad15-47bb-92bb-7120dadb2197"), null, null, null },
                    { new Guid("761fad7a-ec09-4bf9-990a-770f166a2b20"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5657), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0401ffac-68c8-4a4e-8dee-249703bff21d"), null, null, null },
                    { new Guid("761fad7a-ec09-4bf9-990a-770f166a2b20"), new Guid("44910141-6a21-4651-b272-7e96a1edb55b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5655), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("12f1074d-8d69-48c3-808f-87bb53a6571c"), null, null, null },
                    { new Guid("761fad7a-ec09-4bf9-990a-770f166a2b20"), new Guid("0bf64c35-2110-4e1f-b4b1-8384b4816619"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5651), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("47b20ada-f6bf-4129-9110-eee1baaf06a6"), null, null, null },
                    { new Guid("761fad7a-ec09-4bf9-990a-770f166a2b20"), new Guid("e5823147-37af-43c4-a845-c0363135c66f"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5648), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b864acd7-e9c3-4034-b611-ea80a1ed4c67"), null, null, null },
                    { new Guid("761fad7a-ec09-4bf9-990a-770f166a2b20"), new Guid("980c1684-f865-44a3-a361-201abd15dc20"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5646), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("02f073a8-30d9-4f6d-841a-eb51178054ea"), null, null, null },
                    { new Guid("761fad7a-ec09-4bf9-990a-770f166a2b20"), new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5643), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("854c95fb-afb0-4ff3-965e-810c2f4ce412"), null, null, null },
                    { new Guid("761fad7a-ec09-4bf9-990a-770f166a2b20"), new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5640), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5acbaaf0-6ce1-4c59-9d44-794c38b515ee"), null, null, null },
                    { new Guid("114c5504-cf31-4bc9-adcc-33e130c63f5c"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5696), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d8506b89-eadb-4217-a99a-10d7e122aa64"), null, null, null },
                    { new Guid("114c5504-cf31-4bc9-adcc-33e130c63f5c"), new Guid("44910141-6a21-4651-b272-7e96a1edb55b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5693), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("bc427c2f-5e3a-41f8-8f2c-fbc4acb72d66"), null, null, null },
                    { new Guid("114c5504-cf31-4bc9-adcc-33e130c63f5c"), new Guid("0bf64c35-2110-4e1f-b4b1-8384b4816619"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5688), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a2000758-b04e-4708-b6e3-e637d4ec7f53"), null, null, null },
                    { new Guid("114c5504-cf31-4bc9-adcc-33e130c63f5c"), new Guid("e5823147-37af-43c4-a845-c0363135c66f"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5686), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("85931455-d776-408f-9c08-6b5ed1424695"), null, null, null },
                    { new Guid("114c5504-cf31-4bc9-adcc-33e130c63f5c"), new Guid("980c1684-f865-44a3-a361-201abd15dc20"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5683), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4b105c53-a64f-4cd3-b264-e07f393570f6"), null, null, null },
                    { new Guid("114c5504-cf31-4bc9-adcc-33e130c63f5c"), new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5677), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a305753a-4f39-4493-88da-fc9742e8a9f3"), null, null, null },
                    { new Guid("114c5504-cf31-4bc9-adcc-33e130c63f5c"), new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5673), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5105dcf1-ca80-4022-b0b9-7386f0ad09b1"), null, null, null },
                    { new Guid("4154f830-7fb6-4c95-87b6-20d5bea52ec1"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5612), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d4ee0428-a471-4aac-8b85-9501168894f0"), null, null, null },
                    { new Guid("4154f830-7fb6-4c95-87b6-20d5bea52ec1"), new Guid("a1a51366-4312-40b4-b11f-09c09a8453cf"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5609), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aea996c6-657d-424a-82c9-a799bf1a91d1"), null, null, null },
                    { new Guid("4154f830-7fb6-4c95-87b6-20d5bea52ec1"), new Guid("8bf2c387-792c-4202-bb44-33695e5c277e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5604), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("f6e54473-6182-4db2-a304-9c752609ae93"), null, null, null },
                    { new Guid("9befed4d-5771-422b-97fb-d8f8f6489072"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5636), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b8d17258-5b25-43cc-8499-a6ce61599e31"), null, null, null },
                    { new Guid("9befed4d-5771-422b-97fb-d8f8f6489072"), new Guid("980c1684-f865-44a3-a361-201abd15dc20"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5631), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c4f1301e-5c7c-4d08-ac3c-b27ac2236525"), null, null, null },
                    { new Guid("9befed4d-5771-422b-97fb-d8f8f6489072"), new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5628), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("89606675-9202-4779-8038-280a7f9a339e"), null, null, null },
                    { new Guid("9befed4d-5771-422b-97fb-d8f8f6489072"), new Guid("a6d4df0d-0a93-4650-806d-84f0c8d85c61"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5623), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8df0f0ae-9477-4ca4-bb51-1dc079950b06"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("e5823147-37af-43c4-a845-c0363135c66f"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5527), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0af30177-408a-42f1-9204-93a65c9c228a"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5520), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("2c9d0e31-39ea-4cf3-92db-8aecf569e9da"), null, null, null },
                    { new Guid("c760b27f-5c2e-4020-b2fc-14acc0bceb2e"), new Guid("0bf64c35-2110-4e1f-b4b1-8384b4816619"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5667), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("af09bc5f-7ffb-4a3f-8765-608e30c972eb"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("13d08505-3800-4c49-8d82-2c5a6e0aff58"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5391), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d817b14c-d304-41d7-a747-62edc4633367"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("350592af-7025-47c0-a5ee-ef092b8c4fe4"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5388), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("b6569a16-fbff-4657-bfe4-1fb0fcde5ddb"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("e4330c12-ed96-4914-a124-07e3c243230e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5383), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("65f77722-7700-460a-a04f-deb37a3fc224"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("db68e4ca-4042-49fd-ab84-a27c3247d193"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5222), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7e9db01e-f291-445a-a16a-c00282e7a8b5"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("6d778e92-2515-4138-9402-052cb56134f7"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5218), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("26ed7355-35f9-4a12-8624-ae15a64d0d69"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5215), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3f885ace-f819-44f1-aab1-94f3ea46683d"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("44910141-6a21-4651-b272-7e96a1edb55b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5211), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8c2b1440-2095-4288-8588-a3261580e9cd"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("0bf64c35-2110-4e1f-b4b1-8384b4816619"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5208), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c1f584af-6362-4818-8602-956929e8d571"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("e5823147-37af-43c4-a845-c0363135c66f"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5206), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("377b1588-3311-442c-8413-fb449c2e6b55"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("980c1684-f865-44a3-a361-201abd15dc20"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5203), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("799d5c98-bd89-4246-86c4-39c2968e990c"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5200), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3fb44119-fc7d-480c-8b28-ae50fddb716b"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5198), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5e826b06-83f4-47fe-9d22-f4158062d77b"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("0992c8fe-a3b7-4cd2-9a3f-d1b87e3711b4"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5194), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fd3bed2b-d52c-47d0-8957-a8ec22badb2d"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("93dd531a-d898-4b96-b6e0-cc3dc329a427"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5191), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("d0e226fa-e6b2-40f8-96a9-6a9e15d982e8"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("05041266-81b9-4a8c-a825-d8d6e19585e3"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5183), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("21271b77-9be0-45ab-bcc1-1ef327ef6096"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("a6d4df0d-0a93-4650-806d-84f0c8d85c61"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5181), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("cc736612-2b20-4619-87f1-32ebd8d38fde"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("a1a51366-4312-40b4-b11f-09c09a8453cf"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5175), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8ca4ef0e-c023-4fb9-a1fa-aa0dace73b2d"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("8bf2c387-792c-4202-bb44-33695e5c277e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5173), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8c2eef26-3701-464b-a8e1-14e4a9fe56a1"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("13d08505-3800-4c49-8d82-2c5a6e0aff58"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5170), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("0955e9d6-8feb-484e-8ac2-d0b49a02ec65"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("350592af-7025-47c0-a5ee-ef092b8c4fe4"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5165), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5ecdf15a-19e0-46bd-8227-73b6906736dd"), null, null, null },
                    { new Guid("05f41876-9bb0-400d-8cf4-bfbd3bc4be01"), new Guid("e4330c12-ed96-4914-a124-07e3c243230e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5105), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("615863af-3143-4129-a157-286b2bb2a5ac"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("8bf2c387-792c-4202-bb44-33695e5c277e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5394), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("9e741430-180b-40c9-a713-df488db16370"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("980c1684-f865-44a3-a361-201abd15dc20"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5525), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a65d12d1-bbeb-41db-8232-e989fbf6e3f4"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("a1a51366-4312-40b4-b11f-09c09a8453cf"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5396), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("c7eeae20-5e43-4f9a-94bc-5d403005d795"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("05041266-81b9-4a8c-a825-d8d6e19585e3"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5405), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("25140256-9372-4e10-95bc-f9ec7e5cc544"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5518), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("8b8e9a30-38ee-409b-acd4-4404eef9a58c"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("0992c8fe-a3b7-4cd2-9a3f-d1b87e3711b4"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5514), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e2a1f1fc-ff7c-4306-9243-e70ef9e562a8"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("93dd531a-d898-4b96-b6e0-cc3dc329a427"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5512), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("24f90507-4a44-40bb-b60a-83ce7bfc9294"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("05041266-81b9-4a8c-a825-d8d6e19585e3"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5509), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("96ff9b04-40cd-49b7-9252-38a38628e0c7"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("a6d4df0d-0a93-4650-806d-84f0c8d85c61"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5507), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("fea52bec-76dc-4fc7-ba3d-4bd495b5d865"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("a1a51366-4312-40b4-b11f-09c09a8453cf"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5504), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e5208f04-41f9-45e2-87f2-4273144acc97"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("8bf2c387-792c-4202-bb44-33695e5c277e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5501), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("4368ab9e-93d4-4d29-9399-6b980b17f3da"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("13d08505-3800-4c49-8d82-2c5a6e0aff58"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5497), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("6a493ab2-0666-479c-8f9e-edc9848d1ba0"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("350592af-7025-47c0-a5ee-ef092b8c4fe4"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5494), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1c9d624d-3dec-4553-8a37-8013fb9d3566"), null, null, null },
                    { new Guid("4208f573-dccf-44cb-84ad-c63d9d8ce8ba"), new Guid("e4330c12-ed96-4914-a124-07e3c243230e"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5491), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e3424b25-b91c-4f51-b7a7-5d0565efeca4"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("db68e4ca-4042-49fd-ab84-a27c3247d193"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5444), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3c67e0a2-b658-45fc-9d28-7c822c47e2fa"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("6d778e92-2515-4138-9402-052cb56134f7"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5441), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ea61b76-dce6-4f63-bf8f-4ab71dd3989c"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5438), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("7ab3642b-607f-4803-9a6c-a1d923714bef"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("44910141-6a21-4651-b272-7e96a1edb55b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5429), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("e76ca84c-45a0-4b70-8d70-c2bf3e1858b1"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("0bf64c35-2110-4e1f-b4b1-8384b4816619"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5426), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("3bdc07d4-06e8-48a7-9f18-5b28d0d39a9e"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("e5823147-37af-43c4-a845-c0363135c66f"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5422), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("aa50a2a5-6373-4205-a379-db083b2d8aea"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("980c1684-f865-44a3-a361-201abd15dc20"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5419), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("1ff750f2-b3af-45a3-8e00-cff2dc4cac07"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("0602843f-af74-43ae-ab22-9ed3e325a76b"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5417), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a353fcd5-706c-4573-8d32-8697ef842902"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("a0d2f9be-d268-4269-a3a5-13cfc25c4662"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5414), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("096c1080-083f-4481-a9e0-4e5459415e5e"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("0992c8fe-a3b7-4cd2-9a3f-d1b87e3711b4"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5410), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("5e87e649-c709-4624-ae11-1132f8990b04"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("93dd531a-d898-4b96-b6e0-cc3dc329a427"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5408), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("a4019951-0c7c-4bdd-9b6e-7b458f63e2f4"), null, null, null },
                    { new Guid("ffaa9552-1e75-4e1a-a647-bac57bb6eab8"), new Guid("a6d4df0d-0a93-4650-806d-84f0c8d85c61"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5402), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("683f6630-f7cc-4b31-a141-1e500b33331d"), null, null, null },
                    { new Guid("c760b27f-5c2e-4020-b2fc-14acc0bceb2e"), new Guid("01b4f386-18d4-4304-9c53-330adf68e484"), null, new DateTimeOffset(new DateTime(2020, 8, 18, 4, 2, 15, 730, DateTimeKind.Unspecified).AddTicks(5669), new TimeSpan(0, 0, 0, 0, 0)), null, new Guid("709ae7a3-e7e6-4f65-8b24-1378e104eff0"), null, null, null }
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
