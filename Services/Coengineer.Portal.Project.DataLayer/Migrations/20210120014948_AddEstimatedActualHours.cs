using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Project.DataLayer.Migrations
{
    public partial class AddEstimatedActualHours : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hours",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "Hours",
                table: "Projects");

            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedHours",
                table: "Tasks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstimatedHours",
                table: "Tasks");

            migrationBuilder.AddColumn<decimal>(
                name: "Hours",
                table: "Tasks",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Hours",
                table: "Projects",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
