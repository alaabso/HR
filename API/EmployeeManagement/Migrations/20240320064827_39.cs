using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _39 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Company",
                table: "titles",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Company",
                table: "titles");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7575));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7679), new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7681) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7689));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7731));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7768), new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7766) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7778), new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7777) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7532));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 3, 18, 10, 45, 25, 367, DateTimeKind.Local).AddTicks(7563));
        }
    }
}
