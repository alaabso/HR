using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ReportsToPossion",
                table: "position",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "position",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "position",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7889));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7907));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7638));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7775), new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7777) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7790));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7816));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7942), new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7940) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7957), new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7956) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7588));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 11, 33, 40, 36, DateTimeKind.Local).AddTicks(7624));

            migrationBuilder.CreateIndex(
                name: "IX_position_jobid_DepartmentId_ReportsToPossion_Description",
                table: "position",
                columns: new[] { "jobid", "DepartmentId", "ReportsToPossion", "Description" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_position_jobid_DepartmentId_ReportsToPossion_Description",
                table: "position");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "position");

            migrationBuilder.AlterColumn<string>(
                name: "ReportsToPossion",
                table: "position",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "position",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8211));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8221));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8048));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8160), new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8161) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8170));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8188));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                column: "ActivationDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8250));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                column: "ActivationDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8259));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8004));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 10, 10, 57, 23, 922, DateTimeKind.Local).AddTicks(8036));
        }
    }
}
