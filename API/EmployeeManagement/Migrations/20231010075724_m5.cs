using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "job",
                table: "jobs",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "jobs",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

            migrationBuilder.CreateIndex(
                name: "IX_jobs_job_Description_titleid",
                table: "jobs",
                columns: new[] { "job", "Description", "titleid" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_jobs_job_Description_titleid",
                table: "jobs");

            migrationBuilder.AlterColumn<string>(
                name: "job",
                table: "jobs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "jobs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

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
        }
    }
}
