using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _45 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "employees",
                type: "int",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "employees");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8346));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8446), new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8448) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8455));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8470));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8500), new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8498) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8510), new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8509) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8299));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 17, 980, DateTimeKind.Local).AddTicks(8337));
        }
    }
}
