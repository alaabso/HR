using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoginTime",
                table: "userSessions");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2720));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2732));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2537));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2665), new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2667) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2676));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2694));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2769), new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2783), new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2782) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2449));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2486));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LoginTime",
                table: "userSessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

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
    }
}
