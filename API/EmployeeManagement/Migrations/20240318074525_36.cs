using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _36 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Company",
                table: "departments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "companies",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

            migrationBuilder.CreateIndex(
                name: "IX_companies_Name",
                table: "companies",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_companies_Name",
                table: "companies");

            migrationBuilder.DropColumn(
                name: "Company",
                table: "departments");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "companies",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7362));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7473), new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7475) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7483));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7502));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7543), new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7541) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7555), new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7554) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7309));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 26, 17, 49, 59, 778, DateTimeKind.Local).AddTicks(7348));
        }
    }
}
