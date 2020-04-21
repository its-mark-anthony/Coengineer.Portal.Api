using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.User.DataLayer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTime>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTime>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    is_deleted = table.Column<bool>(nullable: false),
                    first_name = table.Column<string>(nullable: true),
                    last_name = table.Column<string>(nullable: true),
                    email = table.Column<string>(nullable: true),
                    company_id = table.Column<Guid>(nullable: false),
                    department_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "approvers",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTime>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTime>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    is_deleted = table.Column<bool>(nullable: false),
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
                name: "approval_mappings",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTime>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTime>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    is_deleted = table.Column<bool>(nullable: false),
                    approver_id = table.Column<Guid>(nullable: false),
                    timesheet_id = table.Column<Guid>(nullable: false),
                    approved_on = table.Column<DateTime>(nullable: false),
                    comment = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_approval_mappings", x => x.id);
                    table.ForeignKey(
                        name: "FK_approval_mappings_approvers_approver_id",
                        column: x => x.approver_id,
                        principalTable: "approvers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "approval_paths",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTime>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTime>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    is_deleted = table.Column<bool>(nullable: false),
                    sequence_number = table.Column<int>(nullable: false),
                    company_id = table.Column<Guid>(nullable: false),
                    department_id = table.Column<Guid>(nullable: false),
                    approver_id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_approval_paths", x => x.id);
                    table.ForeignKey(
                        name: "FK_approval_paths_approvers_approver_id",
                        column: x => x.approver_id,
                        principalTable: "approvers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_approval_mappings_approver_id",
                table: "approval_mappings",
                column: "approver_id");

            migrationBuilder.CreateIndex(
                name: "ix_approval_paths_approver_id",
                table: "approval_paths",
                column: "approver_id");

            migrationBuilder.CreateIndex(
                name: "ix_approvers_user_id",
                table: "approvers",
                column: "user_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "approval_mappings");

            migrationBuilder.DropTable(
                name: "approval_paths");

            migrationBuilder.DropTable(
                name: "approvers");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
