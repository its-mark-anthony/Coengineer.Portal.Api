using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Project.DataLayer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "projects",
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
                    project_name = table.Column<string>(nullable: true),
                    start_date = table.Column<DateTime>(nullable: false),
                    end_date = table.Column<DateTime>(nullable: false),
                    status = table.Column<int>(nullable: false),
                    client = table.Column<Guid>(nullable: false),
                    program = table.Column<Guid>(nullable: false),
                    billing_type = table.Column<int>(nullable: false),
                    billing_rate = table.Column<int>(nullable: false),
                    time_expense = table.Column<int>(nullable: false),
                    total_contract_value = table.Column<decimal>(nullable: false),
                    project_manager = table.Column<Guid>(nullable: false),
                    hours = table.Column<decimal>(nullable: false),
                    cost = table.Column<decimal>(nullable: false),
                    billing = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_projects", x => x.id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "projects");
        }
    }
}
