using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Timeoff.DataLayer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "timeoffs",
                columns: table => new
                {
                    id = table.Column<Guid>(nullable: false),
                    created_on = table.Column<DateTimeOffset>(nullable: false),
                    creator_id = table.Column<Guid>(nullable: true),
                    created_by = table.Column<string>(nullable: true),
                    updated_on = table.Column<DateTimeOffset>(nullable: true),
                    updater_id = table.Column<Guid>(nullable: true),
                    updated_by = table.Column<string>(nullable: true),
                    authorize_user_id = table.Column<Guid>(nullable: false),
                    status = table.Column<int>(nullable: false),
                    type = table.Column<int>(nullable: false),
                    range = table.Column<int>(nullable: false),
                    date_from = table.Column<DateTimeOffset>(nullable: false),
                    date_to = table.Column<DateTimeOffset>(nullable: false),
                    comment = table.Column<string>(nullable: true),
                    approval_sequence_number = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_timeoffs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "timeoff_approval_histories",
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
                    timeoff_id = table.Column<Guid>(nullable: false),
                    status = table.Column<int>(nullable: false),
                    approved_on = table.Column<DateTimeOffset>(nullable: false),
                    comment = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_timeoff_approval_histories", x => x.id);
                    table.ForeignKey(
                        name: "FK_timeoff_approval_histories_timeoffs_timeoff_id",
                        column: x => x.timeoff_id,
                        principalTable: "timeoffs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_timeoff_approval_histories_timeoff_id",
                table: "timeoff_approval_histories",
                column: "timeoff_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "timeoff_approval_histories");

            migrationBuilder.DropTable(
                name: "timeoffs");
        }
    }
}
