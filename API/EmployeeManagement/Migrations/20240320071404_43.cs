using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _43 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyID",
                table: "companies",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "companies",
                keyColumn: "Id",
                keyValue: 1,
                column: "CompanyID",
                value: null);

            migrationBuilder.UpdateData(
                table: "companies",
                keyColumn: "Id",
                keyValue: 2,
                column: "CompanyID",
                value: null);

            migrationBuilder.UpdateData(
                table: "companies",
                keyColumn: "Id",
                keyValue: 3,
                column: "CompanyID",
                value: null);

            migrationBuilder.UpdateData(
                table: "companies",
                keyColumn: "Id",
                keyValue: 4,
                column: "CompanyID",
                value: null);

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3225));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3330), new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3332) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3340));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3391));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3430), new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3429) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3444), new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3443) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3176));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 10, 14, 4, 430, DateTimeKind.Local).AddTicks(3210));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyID",
                table: "companies");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9006));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9107), new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9109) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9118));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9134));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9169), new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9168) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9209), new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9208) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(8955));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(8992));
        }
    }
}
