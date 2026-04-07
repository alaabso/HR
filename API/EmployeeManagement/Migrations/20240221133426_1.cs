using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2);

            migrationBuilder.AlterColumn<string>(
                name: "IsManager",
                table: "employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6655));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6796), new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6799) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6809));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6831));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6889), new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6887) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6904), new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6902) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6589));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 34, 26, 104, DateTimeKind.Local).AddTicks(6637));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsManager",
                table: "employees",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "employees",
                columns: new[] { "EmployeeId", "Company", "FullName", "HireDate", "IsManager", "PossitionId", "officelocation" },
                values: new object[,]
                {
                    { 1, "NC", "Cabdicasiis Haaruun", new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7532), false, 101, 4 },
                    { 2, "NC", "Cabdisamad", new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7576), false, 102, 4 }
                });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7350));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7469), new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7471) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7480));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7498));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7613), new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7610) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7636), new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7634) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7291));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7331));
        }
    }
}
