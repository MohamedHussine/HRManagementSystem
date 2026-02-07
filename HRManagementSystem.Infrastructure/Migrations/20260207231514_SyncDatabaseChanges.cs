using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncDatabaseChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 275, DateTimeKind.Local).AddTicks(2876));

            migrationBuilder.UpdateData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 281, DateTimeKind.Local).AddTicks(8677));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 284, DateTimeKind.Local).AddTicks(4783));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 285, DateTimeKind.Local).AddTicks(1206));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(978), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(4361) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(4892), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(4908) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(4912), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5393) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5412), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5418) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5421), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5430) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5435), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5441) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5448), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5451) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5460), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5464) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5470), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5476) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5484), new DateTime(2026, 2, 8, 1, 15, 12, 295, DateTimeKind.Local).AddTicks(5490) });

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 297, DateTimeKind.Local).AddTicks(626));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 297, DateTimeKind.Local).AddTicks(2650));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 297, DateTimeKind.Local).AddTicks(2679));

            migrationBuilder.UpdateData(
                table: "LeaveRequests",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateAt", "EndDate", "StartDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 327, DateTimeKind.Local).AddTicks(4299), new DateTime(2026, 2, 18, 1, 15, 12, 327, DateTimeKind.Local).AddTicks(5985), new DateTime(2026, 2, 13, 1, 15, 12, 327, DateTimeKind.Local).AddTicks(5333) });

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 328, DateTimeKind.Local).AddTicks(8457));

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 15, 12, 328, DateTimeKind.Local).AddTicks(9523));

            migrationBuilder.UpdateData(
                table: "Payrolls",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateAt", "PaymentDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 15, 12, 337, DateTimeKind.Local).AddTicks(1674), new DateTime(2026, 2, 8, 1, 15, 12, 337, DateTimeKind.Local).AddTicks(4354) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 94, DateTimeKind.Local).AddTicks(2462));

            migrationBuilder.UpdateData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 100, DateTimeKind.Local).AddTicks(6518));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 103, DateTimeKind.Local).AddTicks(5840));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 103, DateTimeKind.Local).AddTicks(8195));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 114, DateTimeKind.Local).AddTicks(9091), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(2547) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3087), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3108) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3112), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3753) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3769), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3776) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3779), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3783) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3786), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3790) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3793), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3797) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3800), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3804) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3814), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3822) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateAt", "HireDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3830), new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3838) });

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 116, DateTimeKind.Local).AddTicks(5358));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 116, DateTimeKind.Local).AddTicks(7081));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 116, DateTimeKind.Local).AddTicks(7102));

            migrationBuilder.UpdateData(
                table: "LeaveRequests",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateAt", "EndDate", "StartDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 146, DateTimeKind.Local).AddTicks(9074), new DateTime(2026, 2, 18, 1, 13, 57, 147, DateTimeKind.Local).AddTicks(858), new DateTime(2026, 2, 13, 1, 13, 57, 147, DateTimeKind.Local).AddTicks(228) });

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 148, DateTimeKind.Local).AddTicks(2524));

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateAt",
                value: new DateTime(2026, 2, 8, 1, 13, 57, 148, DateTimeKind.Local).AddTicks(3788));

            migrationBuilder.UpdateData(
                table: "Payrolls",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateAt", "PaymentDate" },
                values: new object[] { new DateTime(2026, 2, 8, 1, 13, 57, 155, DateTimeKind.Local).AddTicks(9496), new DateTime(2026, 2, 8, 1, 13, 57, 156, DateTimeKind.Local).AddTicks(7265) });
        }
    }
}
