using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _42 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Company",
                table: "position",
                type: "int",
                nullable: true);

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
                columns: new[] { "ActivationDate", "Company", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9169), null, new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9168) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "Company", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9209), null, new DateTime(2024, 3, 20, 9, 56, 15, 138, DateTimeKind.Local).AddTicks(9208) });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Company",
                table: "position");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1083));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1185), new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1187) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1195));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1210));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1245), new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1244) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1256), new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1256) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1039));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 53, 20, 448, DateTimeKind.Local).AddTicks(1072));
        }
    }
}
