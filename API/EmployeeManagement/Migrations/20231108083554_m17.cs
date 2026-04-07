using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7060));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7101));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6590));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6863), new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6873) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6909));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6973));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7382), new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7377) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7428), new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7425) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6310));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6534));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2720));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2732));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2537));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2665), new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2667) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2676));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2694));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2769), new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2783), new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2782) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2449));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 7, 16, 47, 20, 959, DateTimeKind.Local).AddTicks(2486));
        }
    }
}
