using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OTPinfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OTP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    employeeId = table.Column<int>(type: "int", nullable: false),
                    ExpirationTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OTPinfo", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7066));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7079));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(6886));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7004), new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7006) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7017));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7040));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7108), new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7106) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7120), new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(7119) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(6834));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 6, 11, 9, 27, 402, DateTimeKind.Local).AddTicks(6872));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OTPinfo");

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
    }
}
