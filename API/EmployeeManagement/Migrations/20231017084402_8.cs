using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "users",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_email",
                table: "users");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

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
        }
    }
}
