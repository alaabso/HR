using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "blocked",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_blocked", x => x.Id);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "blocked");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7060));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7101));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6590));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6863), new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6873) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6909));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6973));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7382), new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7377) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7428), new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(7425) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6310));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 11, 8, 11, 35, 53, 961, DateTimeKind.Local).AddTicks(6534));
        }
    }
}
