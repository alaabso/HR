using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _41 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Company",
                table: "jobs",
                type: "int",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Company",
                table: "jobs");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9701));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9808), new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9810) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9819));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9834));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9904), new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9903) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9917), new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9916) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9656));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 47, 961, DateTimeKind.Local).AddTicks(9687));
        }
    }
}
