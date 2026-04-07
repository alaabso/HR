using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m20 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4416));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4424));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4277));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4378), new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4380) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4386));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4399));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4448), new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4447) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4455), new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4455) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4237));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4263));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9313));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9332));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9029));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9208), new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9212) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9228));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9260));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9388), new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9385) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9469), new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(9467) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(8935));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 42, 38, 604, DateTimeKind.Local).AddTicks(8992));
        }
    }
}
