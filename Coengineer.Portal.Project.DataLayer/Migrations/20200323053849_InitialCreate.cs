using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Project.DataLayer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    UpdaterId = table.Column<Guid>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ProjectName = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    Status = table.Column<int>(nullable: false),
                    Client = table.Column<Guid>(nullable: false),
                    Program = table.Column<Guid>(nullable: false),
                    BillingType = table.Column<int>(nullable: false),
                    BillingRate = table.Column<int>(nullable: false),
                    TimeExpense = table.Column<int>(nullable: false),
                    TotalContractValue = table.Column<decimal>(nullable: false),
                    ProjectManager = table.Column<Guid>(nullable: false),
                    Hours = table.Column<decimal>(nullable: false),
                    Cost = table.Column<decimal>(nullable: false),
                    Billing = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
