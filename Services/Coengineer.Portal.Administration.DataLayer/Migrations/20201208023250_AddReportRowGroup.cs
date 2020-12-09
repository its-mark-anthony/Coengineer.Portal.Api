using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Administration.DataLayer.Migrations
{
    public partial class AddReportRowGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyPositions_Companies_CompanyId",
                table: "CompanyPositions");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyPositions_Positions_PositionId",
                table: "CompanyPositions");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissions_Permissions_PermissionId",
                table: "RolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissions_Roles_RoleId",
                table: "RolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Positions_PositionId",
                table: "Users");

            migrationBuilder.AddColumn<string>(
                name: "FieldName",
                table: "ReportFilters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FieldName",
                table: "ReportColumns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FieldName",
                table: "ModuleTemplateColumns",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ReportRowGroup",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ReportId = table.Column<Guid>(nullable: false),
                    ReportColumnId = table.Column<Guid>(nullable: false),
                    DisplayOrder = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportRowGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportRowGroup_ReportColumns_ReportColumnId",
                        column: x => x.ReportColumnId,
                        principalTable: "ReportColumns",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportRowGroup_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportRowGroup_ReportColumnId",
                table: "ReportRowGroup",
                column: "ReportColumnId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportRowGroup_ReportId",
                table: "ReportRowGroup",
                column: "ReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyPositions_Companies_CompanyId",
                table: "CompanyPositions",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyPositions_Positions_PositionId",
                table: "CompanyPositions",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_Permissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId",
                principalTable: "Permissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_Roles_RoleId",
                table: "RolePermissions",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Positions_PositionId",
                table: "Users",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyPositions_Companies_CompanyId",
                table: "CompanyPositions");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyPositions_Positions_PositionId",
                table: "CompanyPositions");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissions_Permissions_PermissionId",
                table: "RolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissions_Roles_RoleId",
                table: "RolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Positions_PositionId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "ReportRowGroup");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyPositions_Companies_CompanyId",
                table: "CompanyPositions",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyPositions_Positions_PositionId",
                table: "CompanyPositions",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_Permissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId",
                principalTable: "Permissions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_Roles_RoleId",
                table: "RolePermissions",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Positions_PositionId",
                table: "Users",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
