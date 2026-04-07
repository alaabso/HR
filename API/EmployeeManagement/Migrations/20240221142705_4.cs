using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DOB",
                table: "employees",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(6979));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7116), new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7118) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7129));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7149));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7198), new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7196) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7212), new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7211) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(6875));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(6921));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DOB",
                table: "employees");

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
    }
}
