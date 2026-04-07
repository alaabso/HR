using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4187));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4199));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4014));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4132), new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4134) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4144));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4164));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4225), new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4223) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4235), new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(4234) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(3913));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 4, 24, 361, DateTimeKind.Local).AddTicks(3997));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7314));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7330));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7090));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7241), new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7244) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7257));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7281));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7366), new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7364) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7383), new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7381) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7023));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 44, 1, 894, DateTimeKind.Local).AddTicks(7069));
        }
    }
}
