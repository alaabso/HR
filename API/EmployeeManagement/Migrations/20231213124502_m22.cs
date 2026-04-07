using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "employeeBalanceFromJsons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(24));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(32));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9830));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9967), new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9971) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9982));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9999));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(69), new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(67) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(80), new DateTime(2023, 12, 13, 15, 45, 2, 56, DateTimeKind.Local).AddTicks(79) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9700));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 15, 45, 2, 55, DateTimeKind.Local).AddTicks(9743));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "employeeBalanceFromJsons");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3775));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3785));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3601));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3721), new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3722) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3731));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3747));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3821), new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3820) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3832), new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3831) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3547));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 13, 12, 19, 2, 182, DateTimeKind.Local).AddTicks(3583));
        }
    }
}
