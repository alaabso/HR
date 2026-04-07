using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _50 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "employees",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(5884));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(5966), new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(5968) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(5974));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(5987));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(6017), new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(6016) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(6026), new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(6025) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(5845));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 4, 16, 18, 5, 21, 761, DateTimeKind.Local).AddTicks(5874));

            migrationBuilder.CreateIndex(
                name: "IX_employees_FullName",
                table: "employees",
                column: "FullName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_employees_FullName",
                table: "employees");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2255));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2360), new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2362) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2370));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2387));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2453), new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2452) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2466), new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2465) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2213));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 16, 31, 410, DateTimeKind.Local).AddTicks(2243));
        }
    }
}
