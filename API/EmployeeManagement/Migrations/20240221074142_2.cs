using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class _2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7532));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7576));

            migrationBuilder.InsertData(
                table: "fileType",
                columns: new[] { "id", "name" },
                values: new object[] { 11, "Employee Application Form" });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7350));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7469), new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7471) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7480));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7498));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7613), new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7610) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7636), new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7634) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7291));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 41, 41, 921, DateTimeKind.Local).AddTicks(7331));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "fileType",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4908));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4917));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4742));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4855), new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4857) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4866));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4882));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4944), new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4943) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4956), new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4955) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4693));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 10, 9, 49, 573, DateTimeKind.Local).AddTicks(4731));
        }
    }
}
