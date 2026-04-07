using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class m3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdCardNumber",
                table: "profiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PassportNumber",
                table: "profiles",
                type: "nvarchar(max)",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdCardNumber",
                table: "profiles");

            migrationBuilder.DropColumn(
                name: "PassportNumber",
                table: "profiles");

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(6979));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "StartDate" },
                values: new object[] { new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7116), new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7118) });

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7129));

            migrationBuilder.UpdateData(
                table: "leaves",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7149));

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7198), new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7196) });

            migrationBuilder.UpdateData(
                table: "position",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivationDate", "CreationDate" },
                values: new object[] { new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7212), new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(7211) });

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(6875));

            migrationBuilder.UpdateData(
                table: "startingLeaveBalances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2024, 2, 21, 17, 27, 4, 706, DateTimeKind.Local).AddTicks(6921));
        }
    }
}
