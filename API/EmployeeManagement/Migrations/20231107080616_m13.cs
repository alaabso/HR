using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TimeStamp",
                table: "userSessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3301));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3143));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3257), new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3258) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3266));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3281));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3335), new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3334) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3344), new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3344) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3100));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 11, 6, 15, 502, DateTimeKind.Local).AddTicks(3130));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TimeStamp",
                table: "userSessions");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6660));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6670));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6477));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6610), new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6611) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6620));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6638));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6702), new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6698) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6716), new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6714) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6425));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 10, 21, 39, 505, DateTimeKind.Local).AddTicks(6461));
        }
    }
}
