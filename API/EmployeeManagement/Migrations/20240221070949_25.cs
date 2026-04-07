using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _25 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "oldPassword",
                table: "users",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4908));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4917));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4742));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4855), new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4857) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4866));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4882));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4944), new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4943) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4956), new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4955) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4693));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4731));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "oldPassword",
                table: "users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(24));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(32));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9830));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9967), new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9971) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9982));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9999));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(69), new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(67) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(80), new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(79) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9700));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9743));
        }
    }
}
