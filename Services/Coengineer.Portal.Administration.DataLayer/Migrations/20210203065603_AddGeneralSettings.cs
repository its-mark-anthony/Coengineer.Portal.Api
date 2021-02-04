using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Administration.DataLayer.Migrations
{
    public partial class AddGeneralSettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeneralSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    CompanyId = table.Column<Guid>(nullable: false),
                    DisplayOrder = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Value = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SettingOptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    GeneralSettingId = table.Column<Guid>(nullable: false),
                    DisplayOrder = table.Column<int>(nullable: true),
                    Value = table.Column<string>(nullable: true),
                    Text = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SettingOptions_GeneralSettings_GeneralSettingId",
                        column: x => x.GeneralSettingId,
                        principalTable: "GeneralSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SettingOptions_GeneralSettingId",
                table: "SettingOptions",
                column: "GeneralSettingId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SettingOptions");

            migrationBuilder.DropTable(
                name: "GeneralSettings");
        }
    }
}
