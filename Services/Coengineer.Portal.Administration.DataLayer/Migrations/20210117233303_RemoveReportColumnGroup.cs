using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Administration.DataLayer.Migrations
{
    public partial class RemoveReportColumnGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportColumns_ReportColumnGroups_ReportColumnGroupId",
                table: "ReportColumns");

            migrationBuilder.DropTable(
                name: "ReportColumnGroups");

            migrationBuilder.DropIndex(
                name: "IX_ReportColumns_ReportColumnGroupId",
                table: "ReportColumns");

            migrationBuilder.DropColumn(
                name: "ReportColumnGroupId",
                table: "ReportColumns");

            migrationBuilder.AddColumn<Guid>(
                name: "ReportId",
                table: "ReportColumns",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ReportColumns_ReportId",
                table: "ReportColumns",
                column: "ReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportColumns_Reports_ReportId",
                table: "ReportColumns",
                column: "ReportId",
                principalTable: "Reports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportColumns_Reports_ReportId",
                table: "ReportColumns");

            migrationBuilder.DropIndex(
                name: "IX_ReportColumns_ReportId",
                table: "ReportColumns");

            migrationBuilder.DropColumn(
                name: "ReportId",
                table: "ReportColumns");

            migrationBuilder.AddColumn<Guid>(
                name: "ReportColumnGroupId",
                table: "ReportColumns",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "ReportColumnGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdaterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportColumnGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportColumnGroups_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportColumns_ReportColumnGroupId",
                table: "ReportColumns",
                column: "ReportColumnGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportColumnGroups_ReportId",
                table: "ReportColumnGroups",
                column: "ReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportColumns_ReportColumnGroups_ReportColumnGroupId",
                table: "ReportColumns",
                column: "ReportColumnGroupId",
                principalTable: "ReportColumnGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
