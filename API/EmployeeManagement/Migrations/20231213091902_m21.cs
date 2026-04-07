using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m21 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "employeeBalanceFromJsons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    JobTitle = table.Column<string>(name: "Job_Title", type: "nvarchar(max)", nullable: false),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HireDate = table.Column<DateTime>(name: "Hire_Date", type: "datetime2", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employeeBalanceFromJsons", x => x.Id);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_employeeBalanceFromJsons_Phone_Balance",
                table: "employeeBalanceFromJsons",
                columns: new[] { "Phone", "Balance" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employeeBalanceFromJsons");

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4416));

            migrationBuilder.UpdateData(
                table: "employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4424));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4277));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4378), new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4380) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4386));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4399));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4448), new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4447) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4455), new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4455) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4237));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 12, 12, 18, 26, 49, 106, DateTimeKind.Local).AddTicks(4263));
        }
    }
}
