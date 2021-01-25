using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Timesheet.DataLayer.Migrations
{
    public partial class MoveTimeoffsToTimesheets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Timeoffs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UserId = table.Column<Guid>(nullable: false),
                    Status = table.Column<int>(nullable: false),
                    Type = table.Column<int>(nullable: false),
                    Range = table.Column<int>(nullable: false),
                    DateFrom = table.Column<DateTimeOffset>(nullable: false),
                    DateTo = table.Column<DateTimeOffset>(nullable: false),
                    Comment = table.Column<string>(nullable: true),
                    ApprovalSequenceNumber = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Timeoffs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TimeoffApprovalHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ApproverId = table.Column<Guid>(nullable: true),
                    TimeoffId = table.Column<Guid>(nullable: false),
                    Status = table.Column<int>(nullable: false),
                    ApprovedOn = table.Column<DateTimeOffset>(nullable: false),
                    Comment = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeoffApprovalHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeoffApprovalHistories_Timeoffs_TimeoffId",
                        column: x => x.TimeoffId,
                        principalTable: "Timeoffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimeoffApprovalHistories_TimeoffId",
                table: "TimeoffApprovalHistories",
                column: "TimeoffId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TimeoffApprovalHistories");

            migrationBuilder.DropTable(
                name: "Timeoffs");
        }
    }
}
