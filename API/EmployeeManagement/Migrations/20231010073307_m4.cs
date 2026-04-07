using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "DepName",
                table: "departments",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(781));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(793));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(585));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(712), new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(715) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(726));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(750));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                column: "ActivationDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(827));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                column: "ActivationDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(840));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(495));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 33, 6, 926, DateTimeKind.Local).AddTicks(562));

            migrationBuilder.CreateIndex(
                name: "IX_departments_DepName",
                table: "departments",
                column: "DepName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_departments_DepName",
                table: "departments");

            migrationBuilder.AlterColumn<string>(
                name: "DepName",
                table: "departments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8725));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8738));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8567));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8679), new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8680) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8687));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8701));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                column: "ActivationDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8767));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                column: "ActivationDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8782));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8503));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 9, 16, 30, 22, 413, DateTimeKind.Local).AddTicks(8547));
        }
    }
}
