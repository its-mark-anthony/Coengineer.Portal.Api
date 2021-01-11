using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Coengineer.Portal.Administration.DataLayer.Migrations
{
    public partial class AddModuleReportSeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Columns",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "EntityType", "Field", "Name", "Type", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("446d0690-03d6-4d11-8c59-7308c3cb5282"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 38, DateTimeKind.Unspecified).AddTicks(309), new TimeSpan(0, 0, 0, 0, 0)), null, 1, "employeeId", "Employee Id", 1, null, null, null },
                    { new Guid("763a6a95-f7dc-4194-8f1a-628578fbb1cc"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(887), new TimeSpan(0, 0, 0, 0, 0)), null, 6, "dateTo", "Date To", 3, null, null, null },
                    { new Guid("135322c3-b184-431e-86b2-9a9b58bcac08"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(880), new TimeSpan(0, 0, 0, 0, 0)), null, 6, "dateFrom", "Date From", 3, null, null, null },
                    { new Guid("03b91055-67f6-46a4-899f-e7ff08f65f9b"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(877), new TimeSpan(0, 0, 0, 0, 0)), null, 6, "comment", "Comment", 1, null, null, null },
                    { new Guid("a037dbc7-16f4-4b92-99a8-97393a7acad5"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(874), new TimeSpan(0, 0, 0, 0, 0)), null, 6, "timeOut", "Time Out", 4, null, null, null },
                    { new Guid("f1d84763-21b0-45e3-a127-2ff6cd211d82"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(870), new TimeSpan(0, 0, 0, 0, 0)), null, 6, "timeIn", "Time In", 4, null, null, null },
                    { new Guid("9666e1d0-fbfc-4349-b7ce-345b8df08ce8"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(867), new TimeSpan(0, 0, 0, 0, 0)), null, 7, "comment", "Comment", 1, null, null, null },
                    { new Guid("6f37f3f6-15c7-4715-8974-7021607d8bd9"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(864), new TimeSpan(0, 0, 0, 0, 0)), null, 7, "durationInHours", "Duration (Hours)", 2, null, null, null },
                    { new Guid("b95e21a4-4181-4c00-b291-24d13384181a"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(890), new TimeSpan(0, 0, 0, 0, 0)), null, 6, "totalHours", "Total Hours", 2, null, null, null },
                    { new Guid("23e58c85-64ab-4161-bba2-5ead55970630"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(860), new TimeSpan(0, 0, 0, 0, 0)), null, 7, "dateTo", "Date To", 3, null, null, null },
                    { new Guid("a8d4b2d7-8569-4563-80c6-fc4e4ec6e849"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(846), new TimeSpan(0, 0, 0, 0, 0)), null, 7, "range", "Range", 5, null, null, null },
                    { new Guid("2c6ab42b-c041-46eb-a414-7f50beab3f60"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(842), new TimeSpan(0, 0, 0, 0, 0)), null, 7, "type", "Type", 5, null, null, null },
                    { new Guid("4cf365dd-1b3a-4156-8d60-eb3b4f7c4688"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(838), new TimeSpan(0, 0, 0, 0, 0)), null, 3, "taskName", "Task Name", 5, null, null, null },
                    { new Guid("f8eb8f1d-37ae-410d-82dc-4206a8d19182"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(834), new TimeSpan(0, 0, 0, 0, 0)), null, 2, "projectName", "Project Name", 5, null, null, null },
                    { new Guid("90288c05-e7db-488f-b33f-34bb7cfb538f"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(831), new TimeSpan(0, 0, 0, 0, 0)), null, 1, "mobilePhone", "Mobile Phone", 1, null, null, null },
                    { new Guid("91368780-525c-41e3-abe1-877ad0f2cd15"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(826), new TimeSpan(0, 0, 0, 0, 0)), null, 1, "email", "Email", 5, null, null, null },
                    { new Guid("43920a7e-7263-4228-bd38-f9e1bf08342d"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(734), new TimeSpan(0, 0, 0, 0, 0)), null, 1, "userName", "User Name", 5, null, null, null },
                    { new Guid("69280038-ce7f-41a4-8721-85c10c234f08"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 44, DateTimeKind.Unspecified).AddTicks(857), new TimeSpan(0, 0, 0, 0, 0)), null, 7, "dateFrom", "Date From", 3, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "ModuleTemplates",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "Description", "ModuleId", "Name", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("ed165a8a-e459-4a39-9733-4aa14a7a4663"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 50, DateTimeKind.Unspecified).AddTicks(2902), new TimeSpan(0, 0, 0, 0, 0)), null, "This template is used to output timesheet reports", new Guid("13bab239-8de0-4485-80ae-81b1c3e14eb0"), "Timesheet", null, null, null },
                    { new Guid("33ab4020-18e9-4445-b50e-1dad2a2a9926"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 51, DateTimeKind.Unspecified).AddTicks(161), new TimeSpan(0, 0, 0, 0, 0)), null, "This template is used to output timeoff reports", new Guid("e126df6f-ff3c-4487-bd75-84b9112a9cf3"), "Timeoff", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "ModuleTemplateColumnGroups",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "CreatorId", "DisplayOrder", "ModuleTemplateId", "Name", "Type", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("78c6f1f8-82af-4b12-9a6d-9565fbd2cdbc"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 49, DateTimeKind.Unspecified).AddTicks(6910), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new Guid("ed165a8a-e459-4a39-9733-4aa14a7a4663"), "User Details", 3, null, null, null },
                    { new Guid("5d4ba6e0-d153-48e8-9414-7802b450520b"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 51, DateTimeKind.Unspecified).AddTicks(8826), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new Guid("33ab4020-18e9-4445-b50e-1dad2a2a9926"), "Timeoff Details", 3, null, null, null },
                    { new Guid("c6c41988-106c-4808-b38e-714763e11532"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 51, DateTimeKind.Unspecified).AddTicks(8789), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new Guid("33ab4020-18e9-4445-b50e-1dad2a2a9926"), "User Details", 3, null, null, null },
                    { new Guid("8d673875-d2de-4f49-9d41-d997ed6d8a8f"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 51, DateTimeKind.Unspecified).AddTicks(8722), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new Guid("ed165a8a-e459-4a39-9733-4aa14a7a4663"), "Timesheet Period", 2, null, null, null },
                    { new Guid("04ddd0dc-127a-4539-aff0-6de8074d2b7c"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 51, DateTimeKind.Unspecified).AddTicks(8432), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new Guid("ed165a8a-e459-4a39-9733-4aa14a7a4663"), "Timesheet Details", 3, null, null, null },
                    { new Guid("c1d79f4b-b8bb-4ad1-ab7d-029e7f8b4a83"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 51, DateTimeKind.Unspecified).AddTicks(8870), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new Guid("33ab4020-18e9-4445-b50e-1dad2a2a9926"), "Timeoff Period", 2, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "ModuleTemplateColumns",
                columns: new[] { "Id", "ColumnId", "CreatedBy", "CreatedOn", "CreatorId", "DisplayOrder", "FieldName", "ModuleTemplateGroupId", "Operator", "UpdatedBy", "UpdatedOn", "UpdaterId" },
                values: new object[,]
                {
                    { new Guid("cbe4825c-6992-437c-b169-90e3bcfa4831"), new Guid("446d0690-03d6-4d11-8c59-7308c3cb5282"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 55, DateTimeKind.Unspecified).AddTicks(9506), new TimeSpan(0, 0, 0, 0, 0)), null, 1, null, new Guid("78c6f1f8-82af-4b12-9a6d-9565fbd2cdbc"), 0, null, null, null },
                    { new Guid("82896f1a-2bf8-4936-bc07-37e25e095fbe"), new Guid("9666e1d0-fbfc-4349-b7ce-345b8df08ce8"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8302), new TimeSpan(0, 0, 0, 0, 0)), null, 10, null, new Guid("5d4ba6e0-d153-48e8-9414-7802b450520b"), 0, null, null, null },
                    { new Guid("7a476a57-e3cc-4d52-8aa2-72f2505e7f64"), new Guid("6f37f3f6-15c7-4715-8974-7021607d8bd9"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8281), new TimeSpan(0, 0, 0, 0, 0)), null, 9, null, new Guid("5d4ba6e0-d153-48e8-9414-7802b450520b"), 2, null, null, null },
                    { new Guid("b19e2e97-e63f-4b79-8a5c-e5ac22f5750d"), new Guid("a8d4b2d7-8569-4563-80c6-fc4e4ec6e849"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8255), new TimeSpan(0, 0, 0, 0, 0)), null, 8, null, new Guid("5d4ba6e0-d153-48e8-9414-7802b450520b"), 0, null, null, null },
                    { new Guid("a40f1521-519c-4114-9701-9b1ec0a5b30b"), new Guid("2c6ab42b-c041-46eb-a414-7f50beab3f60"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8229), new TimeSpan(0, 0, 0, 0, 0)), null, 7, null, new Guid("5d4ba6e0-d153-48e8-9414-7802b450520b"), 0, null, null, null },
                    { new Guid("4705286e-2612-4fa6-b386-fb2f93bf0b29"), new Guid("90288c05-e7db-488f-b33f-34bb7cfb538f"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8158), new TimeSpan(0, 0, 0, 0, 0)), null, 4, null, new Guid("c6c41988-106c-4808-b38e-714763e11532"), 0, null, null, null },
                    { new Guid("fa96cd65-7fd6-4f89-a9f0-940525238ebb"), new Guid("91368780-525c-41e3-abe1-877ad0f2cd15"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8131), new TimeSpan(0, 0, 0, 0, 0)), null, 3, null, new Guid("c6c41988-106c-4808-b38e-714763e11532"), 0, null, null, null },
                    { new Guid("0f630b22-5649-4ea2-b1b4-17ae74c88598"), new Guid("43920a7e-7263-4228-bd38-f9e1bf08342d"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8104), new TimeSpan(0, 0, 0, 0, 0)), null, 2, null, new Guid("c6c41988-106c-4808-b38e-714763e11532"), 0, null, null, null },
                    { new Guid("552d7567-4440-4cc2-9fab-2ace106fc4c7"), new Guid("446d0690-03d6-4d11-8c59-7308c3cb5282"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8072), new TimeSpan(0, 0, 0, 0, 0)), null, 1, null, new Guid("c6c41988-106c-4808-b38e-714763e11532"), 0, null, null, null },
                    { new Guid("1b54e34e-80f9-473f-a439-efa87a085e67"), new Guid("763a6a95-f7dc-4194-8f1a-628578fbb1cc"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(7936), new TimeSpan(0, 0, 0, 0, 0)), null, 6, null, new Guid("8d673875-d2de-4f49-9d41-d997ed6d8a8f"), 0, null, null, null },
                    { new Guid("3c05e296-bb23-442b-9412-272b7291ade2"), new Guid("135322c3-b184-431e-86b2-9a9b58bcac08"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(7909), new TimeSpan(0, 0, 0, 0, 0)), null, 5, null, new Guid("8d673875-d2de-4f49-9d41-d997ed6d8a8f"), 0, null, null, null },
                    { new Guid("c5bb309f-1695-499b-905a-1973ad2375ca"), new Guid("03b91055-67f6-46a4-899f-e7ff08f65f9b"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8045), new TimeSpan(0, 0, 0, 0, 0)), null, 12, null, new Guid("04ddd0dc-127a-4539-aff0-6de8074d2b7c"), 0, null, null, null },
                    { new Guid("d4ac26b6-f549-4284-a62a-bafb40d63a7f"), new Guid("4cf365dd-1b3a-4156-8d60-eb3b4f7c4688"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8028), new TimeSpan(0, 0, 0, 0, 0)), null, 11, null, new Guid("04ddd0dc-127a-4539-aff0-6de8074d2b7c"), 0, null, null, null },
                    { new Guid("71a77bd3-c07b-4a36-95fa-e6fec5dfada4"), new Guid("f8eb8f1d-37ae-410d-82dc-4206a8d19182"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8011), new TimeSpan(0, 0, 0, 0, 0)), null, 10, null, new Guid("04ddd0dc-127a-4539-aff0-6de8074d2b7c"), 0, null, null, null },
                    { new Guid("acfec763-1da5-40fe-82b4-09cd9d67b1c4"), new Guid("b95e21a4-4181-4c00-b291-24d13384181a"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(7992), new TimeSpan(0, 0, 0, 0, 0)), null, 9, null, new Guid("04ddd0dc-127a-4539-aff0-6de8074d2b7c"), 2, null, null, null },
                    { new Guid("9e86f1e7-edbc-4817-8789-1df6c6c0a1b1"), new Guid("a037dbc7-16f4-4b92-99a8-97393a7acad5"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(7973), new TimeSpan(0, 0, 0, 0, 0)), null, 8, null, new Guid("04ddd0dc-127a-4539-aff0-6de8074d2b7c"), 0, null, null, null },
                    { new Guid("9353dcb9-eb59-4807-abc2-fd9658907327"), new Guid("f1d84763-21b0-45e3-a127-2ff6cd211d82"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(7955), new TimeSpan(0, 0, 0, 0, 0)), null, 7, null, new Guid("04ddd0dc-127a-4539-aff0-6de8074d2b7c"), 0, null, null, null },
                    { new Guid("29a73433-7102-438a-8618-59a6691f9d35"), new Guid("90288c05-e7db-488f-b33f-34bb7cfb538f"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(7884), new TimeSpan(0, 0, 0, 0, 0)), null, 4, null, new Guid("78c6f1f8-82af-4b12-9a6d-9565fbd2cdbc"), 0, null, null, null },
                    { new Guid("6674fd97-af18-4dd6-b451-3b30470a9c0f"), new Guid("91368780-525c-41e3-abe1-877ad0f2cd15"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(7858), new TimeSpan(0, 0, 0, 0, 0)), null, 3, null, new Guid("78c6f1f8-82af-4b12-9a6d-9565fbd2cdbc"), 0, null, null, null },
                    { new Guid("8b657be6-fb8e-407e-a287-f78813057e2c"), new Guid("43920a7e-7263-4228-bd38-f9e1bf08342d"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(7586), new TimeSpan(0, 0, 0, 0, 0)), null, 2, null, new Guid("78c6f1f8-82af-4b12-9a6d-9565fbd2cdbc"), 0, null, null, null },
                    { new Guid("25d748bc-2a48-4b3c-9b0b-44f1d62e6b89"), new Guid("69280038-ce7f-41a4-8721-85c10c234f08"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8186), new TimeSpan(0, 0, 0, 0, 0)), null, 5, null, new Guid("c1d79f4b-b8bb-4ad1-ab7d-029e7f8b4a83"), 0, null, null, null },
                    { new Guid("0b71b488-7dbb-429a-85df-dfbf16874697"), new Guid("23e58c85-64ab-4161-bba2-5ead55970630"), null, new DateTimeOffset(new DateTime(2021, 1, 11, 9, 4, 47, 57, DateTimeKind.Unspecified).AddTicks(8207), new TimeSpan(0, 0, 0, 0, 0)), null, 6, null, new Guid("c1d79f4b-b8bb-4ad1-ab7d-029e7f8b4a83"), 0, null, null, null }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("0b71b488-7dbb-429a-85df-dfbf16874697"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("0f630b22-5649-4ea2-b1b4-17ae74c88598"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("1b54e34e-80f9-473f-a439-efa87a085e67"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("25d748bc-2a48-4b3c-9b0b-44f1d62e6b89"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("29a73433-7102-438a-8618-59a6691f9d35"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("3c05e296-bb23-442b-9412-272b7291ade2"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("4705286e-2612-4fa6-b386-fb2f93bf0b29"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("552d7567-4440-4cc2-9fab-2ace106fc4c7"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("6674fd97-af18-4dd6-b451-3b30470a9c0f"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("71a77bd3-c07b-4a36-95fa-e6fec5dfada4"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("7a476a57-e3cc-4d52-8aa2-72f2505e7f64"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("82896f1a-2bf8-4936-bc07-37e25e095fbe"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("8b657be6-fb8e-407e-a287-f78813057e2c"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("9353dcb9-eb59-4807-abc2-fd9658907327"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("9e86f1e7-edbc-4817-8789-1df6c6c0a1b1"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("a40f1521-519c-4114-9701-9b1ec0a5b30b"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("acfec763-1da5-40fe-82b4-09cd9d67b1c4"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("b19e2e97-e63f-4b79-8a5c-e5ac22f5750d"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("c5bb309f-1695-499b-905a-1973ad2375ca"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("cbe4825c-6992-437c-b169-90e3bcfa4831"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("d4ac26b6-f549-4284-a62a-bafb40d63a7f"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumns",
                keyColumn: "Id",
                keyValue: new Guid("fa96cd65-7fd6-4f89-a9f0-940525238ebb"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("03b91055-67f6-46a4-899f-e7ff08f65f9b"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("135322c3-b184-431e-86b2-9a9b58bcac08"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("23e58c85-64ab-4161-bba2-5ead55970630"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("2c6ab42b-c041-46eb-a414-7f50beab3f60"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("43920a7e-7263-4228-bd38-f9e1bf08342d"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("446d0690-03d6-4d11-8c59-7308c3cb5282"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("4cf365dd-1b3a-4156-8d60-eb3b4f7c4688"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("69280038-ce7f-41a4-8721-85c10c234f08"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("6f37f3f6-15c7-4715-8974-7021607d8bd9"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("763a6a95-f7dc-4194-8f1a-628578fbb1cc"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("90288c05-e7db-488f-b33f-34bb7cfb538f"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("91368780-525c-41e3-abe1-877ad0f2cd15"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("9666e1d0-fbfc-4349-b7ce-345b8df08ce8"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("a037dbc7-16f4-4b92-99a8-97393a7acad5"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("a8d4b2d7-8569-4563-80c6-fc4e4ec6e849"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("b95e21a4-4181-4c00-b291-24d13384181a"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("f1d84763-21b0-45e3-a127-2ff6cd211d82"));

            migrationBuilder.DeleteData(
                table: "Columns",
                keyColumn: "Id",
                keyValue: new Guid("f8eb8f1d-37ae-410d-82dc-4206a8d19182"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumnGroups",
                keyColumn: "Id",
                keyValue: new Guid("04ddd0dc-127a-4539-aff0-6de8074d2b7c"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumnGroups",
                keyColumn: "Id",
                keyValue: new Guid("5d4ba6e0-d153-48e8-9414-7802b450520b"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumnGroups",
                keyColumn: "Id",
                keyValue: new Guid("78c6f1f8-82af-4b12-9a6d-9565fbd2cdbc"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumnGroups",
                keyColumn: "Id",
                keyValue: new Guid("8d673875-d2de-4f49-9d41-d997ed6d8a8f"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumnGroups",
                keyColumn: "Id",
                keyValue: new Guid("c1d79f4b-b8bb-4ad1-ab7d-029e7f8b4a83"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplateColumnGroups",
                keyColumn: "Id",
                keyValue: new Guid("c6c41988-106c-4808-b38e-714763e11532"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplates",
                keyColumn: "Id",
                keyValue: new Guid("33ab4020-18e9-4445-b50e-1dad2a2a9926"));

            migrationBuilder.DeleteData(
                table: "ModuleTemplates",
                keyColumn: "Id",
                keyValue: new Guid("ed165a8a-e459-4a39-9733-4aa14a7a4663"));
        }
    }
}
