using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m14 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TimeStamp",
                table: "userSessions",
                newName: "LoginTime");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(9033));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(9048));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(8822));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(8967), new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(8969) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(8980));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(9003));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(9090), new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(9088) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(9105), new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(9103) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(8716));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 39, 34, 524, DateTimeKind.Local).AddTicks(8803));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LoginTime",
                table: "userSessions",
                newName: "TimeStamp");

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
    }
}
