using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HRManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MinSalery = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxSalery = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DefaultDays = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Employees_Employees_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employees_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendances_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaveRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    LeaveTypeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LeaveTypeId1 = table.Column<int>(type: "int", nullable: true),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_LeaveTypes_LeaveTypeId",
                        column: x => x.LeaveTypeId,
                        principalTable: "LeaveTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_LeaveTypes_LeaveTypeId1",
                        column: x => x.LeaveTypeId1,
                        principalTable: "LeaveTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Payrolls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    BasicSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Allowances = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Deductions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payrolls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payrolls_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "CreateAt", "CreateBy", "IsDeleted", "ManagerId", "Name", "UpdateAt", "UpdateBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 8, 1, 13, 57, 103, DateTimeKind.Local).AddTicks(5840), null, false, 1, "IT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, new DateTime(2026, 2, 8, 1, 13, 57, 103, DateTimeKind.Local).AddTicks(8195), null, false, 2, "HR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "Id", "CreateAt", "CreateBy", "IsDeleted", "MaxSalery", "MinSalery", "Title", "UpdateAt", "UpdateBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 8, 1, 13, 57, 116, DateTimeKind.Local).AddTicks(5358), null, false, 20000m, 8000m, "Software Engineer", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, new DateTime(2026, 2, 8, 1, 13, 57, 116, DateTimeKind.Local).AddTicks(7081), null, false, 15000m, 6000m, "HR Manager", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 3, new DateTime(2026, 2, 8, 1, 13, 57, 116, DateTimeKind.Local).AddTicks(7102), null, false, 12000m, 5000m, "Accountant", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "LeaveTypes",
                columns: new[] { "Id", "CreateAt", "CreateBy", "DefaultDays", "IsDeleted", "Name", "UpdateAt", "UpdateBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 8, 1, 13, 57, 148, DateTimeKind.Local).AddTicks(2524), null, 21, false, "Annual Leave", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, new DateTime(2026, 2, 8, 1, 13, 57, 148, DateTimeKind.Local).AddTicks(3788), null, 15, false, "Sick Leave", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreateAt", "CreateBy", "DepartmentId", "Email", "FirstName", "HireDate", "IsDeleted", "JobId", "LastName", "ManagerId", "Phone", "UpdateAt", "UpdateBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 8, 1, 13, 57, 114, DateTimeKind.Local).AddTicks(9091), null, 1, "ahmed@dev.com", "Ahmed", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(2547), false, 1, "Ali", null, "0101", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3087), null, 2, "sara@hr.com", "Sara", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3108), false, 2, "Nader", null, "0102", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "Id", "CheckIn", "CheckOut", "CreateAt", "CreateBy", "Date", "EmployeeId", "IsDeleted", "Status", "UpdateAt", "UpdateBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 8, 8, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 2, 8, 16, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 2, 8, 1, 13, 57, 94, DateTimeKind.Local).AddTicks(2462), null, new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Local), 1, false, "Present", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, new DateTime(2026, 2, 8, 9, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 2, 8, 17, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 2, 8, 1, 13, 57, 100, DateTimeKind.Local).AddTicks(6518), null, new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Local), 2, false, "Late", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreateAt", "CreateBy", "DepartmentId", "Email", "FirstName", "HireDate", "IsDeleted", "JobId", "LastName", "ManagerId", "Phone", "UpdateAt", "UpdateBy" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3112), null, 1, "mona@dev.com", "Mona", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3753), false, 1, "Zaki", 1, "0103", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 4, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3769), null, 1, "hany@dev.com", "Hany", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3776), false, 1, "Saad", 1, "0104", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 5, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3779), null, 1, "omar@acc.com", "Omar", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3783), false, 3, "Fady", 1, "0105", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 6, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3786), null, 2, "laila@hr.com", "Laila", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3790), false, 2, "Kamal", 2, "0106", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 7, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3793), null, 1, "ziad@dev.com", "Ziad", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3797), false, 1, "Amr", 1, "0107", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 8, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3800), null, 1, "nour@dev.com", "Nour", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3804), false, 1, "Ehab", 1, "0108", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 9, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3814), null, 1, "fadi@acc.com", "Fadi", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3822), false, 3, "Samy", 1, "0109", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 10, new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3830), null, 1, "maya@dev.com", "Maya", new DateTime(2026, 2, 8, 1, 13, 57, 115, DateTimeKind.Local).AddTicks(3838), false, 1, "Ramy", 1, "0110", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Payrolls",
                columns: new[] { "Id", "Allowances", "BasicSalary", "CreateAt", "CreateBy", "Deductions", "EmployeeId", "IsDeleted", "NetSalary", "PaymentDate", "UpdateAt", "UpdateBy" },
                values: new object[] { 1, 1000m, 10000m, new DateTime(2026, 2, 8, 1, 13, 57, 155, DateTimeKind.Local).AddTicks(9496), null, 500m, 1, false, 10500m, new DateTime(2026, 2, 8, 1, 13, 57, 156, DateTimeKind.Local).AddTicks(7265), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null });

            migrationBuilder.InsertData(
                table: "LeaveRequests",
                columns: new[] { "Id", "CreateAt", "CreateBy", "EmployeeId", "EndDate", "IsDeleted", "LeaveTypeId", "LeaveTypeId1", "StartDate", "Status", "UpdateAt", "UpdateBy" },
                values: new object[] { 1, new DateTime(2026, 2, 8, 1, 13, 57, 146, DateTimeKind.Local).AddTicks(9074), null, 3, new DateTime(2026, 2, 18, 1, 13, 57, 147, DateTimeKind.Local).AddTicks(858), false, 1, null, new DateTime(2026, 2, 13, 1, 13, 57, 147, DateTimeKind.Local).AddTicks(228), "Pending", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_EmployeeId",
                table: "Attendances",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_JobId",
                table: "Employees",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ManagerId",
                table: "Employees",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_EmployeeId",
                table: "LeaveRequests",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_LeaveTypeId",
                table: "LeaveRequests",
                column: "LeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_LeaveTypeId1",
                table: "LeaveRequests",
                column: "LeaveTypeId1",
                unique: true,
                filter: "[LeaveTypeId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_EmployeeId",
                table: "Payrolls",
                column: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "LeaveRequests");

            migrationBuilder.DropTable(
                name: "Payrolls");

            migrationBuilder.DropTable(
                name: "LeaveTypes");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Jobs");
        }
    }
}
