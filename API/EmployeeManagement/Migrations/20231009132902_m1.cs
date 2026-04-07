using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "calendars",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "companies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "companies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "companies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "companies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "calendars",
                columns: new[] { "Id", "BackgroundColor", "CalendarName", "Description" },
                values: new object[] { 2, "#fff", "Ethiopia", "Christian Calendar" });

            migrationBuilder.InsertData(
                table: "companies",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "DG" },
                    { 2, "DMT SL" },
                    { 3, "Somtel SL" },
                    { 4, "DHQ" }
                });

            migrationBuilder.InsertData(
                table: "employees",
                columns: new[] { "EmployeeId", "Company", "FullName", "HireDate", "IsManager", "PossitionId", "officelocation" },
                values: new object[,]
                {
                    { 1, "NC", "Cabdicasiis Haaruun", new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5683), false, 101, 4 },
                    { 2, "NC", "Cabdisamad", new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5693), false, 102, 4 }
                });

            migrationBuilder.InsertData(
                table: "fileType",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "National ID Card" },
                    { 2, "Passport" },
                    { 3, "Photo" },
                    { 4, "CV" },
                    { 5, "Bachelor Degree" },
                    { 6, "Professional Certificate" },
                    { 7, "Masters Degree" },
                    { 8, "High School Diploma" },
                    { 9, "Contract" },
                    { 10, "Damaanad" }
                });

            migrationBuilder.InsertData(
                table: "leaves",
                columns: new[] { "Id", "Comment", "CreatedBy", "CreatedDate", "Days", "EmployeeId", "EndDate", "LeaveEntryType", "LeaveType", "ModifiedBy", "ModifiedDate", "StartDate", "Status", "SupervisorId" },
                values: new object[,]
                {
                    { 1, "Debit", 0, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5433), 10.5m, 1, new DateTime(2023, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, null, null, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Generated", 0 },
                    { 3, "Hawl gaara", 0, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5603), -2m, 1, null, 1, 1, null, null, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5604), "Generated", 0 },
                    { 4, "Personal leave", 1, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5649), 3m, 1, new DateTime(2023, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, null, null, new DateTime(2023, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", 0 },
                    { 5, "Safar", 1, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5663), 3m, 2, new DateTime(2023, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, null, null, new DateTime(2023, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", 0 }
                });

            migrationBuilder.InsertData(
                table: "position",
                columns: new[] { "Id", "ActivationDate", "DepartmentId", "Description", "IsInternship", "ReportsToPossion", "Retirement", "isFilled", "jobid" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5725), 1, "React Developer", false, "2", "No", false, 1 },
                    { 2, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5733), 1, "React Developer", false, "2", "No", false, 1 }
                });

            migrationBuilder.InsertData(
                table: "startingLeaveBalances",
                columns: new[] { "Id", "Balance", "CreatedDate", "EmployeeId" },
                values: new object[,]
                {
                    { 1, 30m, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5391), 1 },
                    { 2, 20m, new DateTime(2023, 10, 9, 16, 26, 56, 984, DateTimeKind.Local).AddTicks(5421), 2 }
                });
        }
    }
}
