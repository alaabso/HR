using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _40 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Company",
                table: "titles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Company",
                table: "titles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2480));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2648), new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2650) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2664));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2688));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2750), new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2748) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2769), new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2767) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2406));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 20, 9, 48, 27, 252, DateTimeKind.Local).AddTicks(2458));
        }
    }
}
