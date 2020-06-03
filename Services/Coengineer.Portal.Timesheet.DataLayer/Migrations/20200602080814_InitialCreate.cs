using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Timesheet.DataLayer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "timesheets",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    reference_id = table.Column<Guid>(nullable: false),
                    authorize_user_id = table.Column<Guid>(nullable: false),
                    status = table.Column<int>(nullable: false),
                    approval_sequence_number = table.Column<int>(nullable: false),
                    date_from = table.Column<DateTimeOffset>(nullable: false),
                    date_to = table.Column<DateTimeOffset>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_timesheets", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "timesheet_approval_histories",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    approver_id = table.Column<Guid>(nullable: true),
                    timesheet_id = table.Column<Guid>(nullable: false),
                    status = table.Column<int>(nullable: false),
                    approved_on = table.Column<DateTimeOffset>(nullable: false),
                    comment = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_timesheet_approval_histories", x => x.id);
                    table.ForeignKey(
                        name: "FK_timesheet_approval_histories_timesheets_timesheet_id",
                        column: x => x.timesheet_id,
                        principalTable: "timesheets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "timesheet_dailies",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    reference_id = table.Column<Guid>(nullable: false),
                    timesheet_id = table.Column<Guid>(nullable: false),
                    date_entry = table.Column<DateTimeOffset>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_timesheet_dailies", x => x.id);
                    table.ForeignKey(
                        name: "FK_timesheet_dailies_timesheets_timesheet_id",
                        column: x => x.timesheet_id,
                        principalTable: "timesheets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "timesheet_entries",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    reference_id = table.Column<Guid>(nullable: false),
                    timesheet_daily_id = table.Column<Guid>(nullable: false),
                    time_in = table.Column<string>(nullable: false),
                    time_out = table.Column<string>(nullable: false),
                    task_id = table.Column<Guid>(nullable: false),
                    comment = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_timesheet_entries", x => x.id);
                    table.ForeignKey(
                        name: "FK_timesheet_entries_timesheet_dailies_timesheet_daily_id",
                        column: x => x.timesheet_daily_id,
                        principalTable: "timesheet_dailies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_timesheet_approval_histories_timesheet_id",
                table: "timesheet_approval_histories",
                column: "timesheet_id");

            migrationBuilder.CreateIndex(
                name: "ix_timesheet_dailies_timesheet_id",
                table: "timesheet_dailies",
                column: "timesheet_id");

            migrationBuilder.CreateIndex(
                name: "ix_timesheet_entries_timesheet_daily_id",
                table: "timesheet_entries",
                column: "timesheet_daily_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "timesheet_approval_histories");

            migrationBuilder.DropTable(
                name: "timesheet_entries");

            migrationBuilder.DropTable(
                name: "timesheet_dailies");

            migrationBuilder.DropTable(
                name: "timesheets");
        }
    }
}
