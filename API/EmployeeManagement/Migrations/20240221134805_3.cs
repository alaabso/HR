using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(808));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(964), new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(967) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(1040));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(1130), new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(1127) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(1151), new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(1149) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(730));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 16, 48, 4, 463, DateTimeKind.Local).AddTicks(785));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
