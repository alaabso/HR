using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "profiles",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Cellphone",
                table: "profiles",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4375));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4397));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4075));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4267), new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4270) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4292));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4329));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4447), new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4445) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4469), new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4467) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(3998));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 10, 17, 11, 6, 32, 760, DateTimeKind.Local).AddTicks(4050));

            migrationBuilder.CreateIndex(
                name: "IX_profiles_EmployeeId_Cellphone_Email",
                table: "profiles",
                columns: new[] { "EmployeeId", "Cellphone", "Email" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_profiles_EmployeeId_Cellphone_Email",
                table: "profiles");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "profiles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Cellphone",
                table: "profiles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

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
        }
    }
}
