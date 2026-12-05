using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeLeaveManagment.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddModelConfigurationsAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Approval_ApprovalStep_ApprovalStepId",
                table: "Approval");

            migrationBuilder.DropForeignKey(
                name: "FK_Approval_LeaveRequests_LeaveRequestId",
                table: "Approval");

            migrationBuilder.DropForeignKey(
                name: "FK_Approval_Users_ApproverId",
                table: "Approval");

            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalStep_ApprovalWorkflow_ApprovalWorkflowId",
                table: "ApprovalStep");

            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalWorkflow_Roles_RoleId",
                table: "ApprovalWorkflow");

            migrationBuilder.DropForeignKey(
                name: "FK_Clearance_ClearanceDepartment_ClearanceDepartmentId",
                table: "Clearance");

            migrationBuilder.DropForeignKey(
                name: "FK_Clearance_Employees_EmployeeId",
                table: "Clearance");

            migrationBuilder.DropForeignKey(
                name: "FK_Clearance_LeaveRequests_LeaveRequestId",
                table: "Clearance");

            migrationBuilder.DropForeignKey(
                name: "FK_ClearanceDepartment_Departments_DepartmentId",
                table: "ClearanceDepartment");

            migrationBuilder.DropForeignKey(
                name: "FK_ClearanceItem_ClearanceDepartment_ClearanceDepartmentId",
                table: "ClearanceItem");

            migrationBuilder.DropIndex(
                name: "IX_LeaveEntitlements_EmployeeId",
                table: "LeaveEntitlements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClearanceItem",
                table: "ClearanceItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClearanceDepartment",
                table: "ClearanceDepartment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clearance",
                table: "Clearance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApprovalWorkflow",
                table: "ApprovalWorkflow");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApprovalStep",
                table: "ApprovalStep");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalStep_ApprovalWorkflowId",
                table: "ApprovalStep");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Approval",
                table: "Approval");

            migrationBuilder.RenameTable(
                name: "ClearanceItem",
                newName: "ClearanceItems");

            migrationBuilder.RenameTable(
                name: "ClearanceDepartment",
                newName: "ClearanceDepartments");

            migrationBuilder.RenameTable(
                name: "Clearance",
                newName: "Clearances");

            migrationBuilder.RenameTable(
                name: "ApprovalWorkflow",
                newName: "ApprovalWorkflows");

            migrationBuilder.RenameTable(
                name: "ApprovalStep",
                newName: "ApprovalSteps");

            migrationBuilder.RenameTable(
                name: "Approval",
                newName: "Approvals");

            migrationBuilder.RenameIndex(
                name: "IX_ClearanceItem_ClearanceDepartmentId",
                table: "ClearanceItems",
                newName: "IX_ClearanceItems_ClearanceDepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_ClearanceDepartment_DepartmentId",
                table: "ClearanceDepartments",
                newName: "IX_ClearanceDepartments_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Clearance_LeaveRequestId",
                table: "Clearances",
                newName: "IX_Clearances_LeaveRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Clearance_EmployeeId",
                table: "Clearances",
                newName: "IX_Clearances_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Clearance_ClearanceDepartmentId",
                table: "Clearances",
                newName: "IX_Clearances_ClearanceDepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_ApprovalWorkflow_RoleId",
                table: "ApprovalWorkflows",
                newName: "IX_ApprovalWorkflows_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_Approval_LeaveRequestId",
                table: "Approvals",
                newName: "IX_Approvals_LeaveRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Approval_ApproverId",
                table: "Approvals",
                newName: "IX_Approvals_ApproverId");

            migrationBuilder.RenameIndex(
                name: "IX_Approval_ApprovalStepId",
                table: "Approvals",
                newName: "IX_Approvals_ApprovalStepId");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Roles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                table: "Roles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Permissions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "LeaveTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "LeaveTypes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "LeaveRequests",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RequestNumber",
                table: "LeaveRequests",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Employees",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Gender",
                table: "Employees",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Employees",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeCode",
                table: "Employees",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employees",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Departments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "HeadName",
                table: "Departments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Departments",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ClearanceItems",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ClearanceDepartments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Clearances",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "Clearances",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ClearanceNumber",
                table: "Clearances",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ApprovalWorkflows",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ApprovalSteps",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Approvals",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "Approvals",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClearanceItems",
                table: "ClearanceItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClearanceDepartments",
                table: "ClearanceDepartments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clearances",
                table: "Clearances",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ApprovalWorkflows",
                table: "ApprovalWorkflows",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ApprovalSteps",
                table: "ApprovalSteps",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Approvals",
                table: "Approvals",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ApprovalSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ClearanceSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClearanceSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveBalances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    LeaveTypeId = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    TotalDays = table.Column<int>(type: "int", nullable: false),
                    UsedDays = table.Column<int>(type: "int", nullable: false),
                    RemainingDays = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveBalances_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LeaveBalances_LeaveTypes_LeaveTypeId",
                        column: x => x.LeaveTypeId,
                        principalTable: "LeaveTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaveSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "ActivePersonnel", "Code", "HeadName", "Name" },
                values: new object[] { 1, 1, "GEN", "System", "General" });

            migrationBuilder.InsertData(
                table: "LeaveTypes",
                columns: new[] { "Id", "AnnualQuota", "ClearanceRequired", "Code", "MinimumServiceMonths", "Name" },
                values: new object[,]
                {
                    { 1, 20, false, "AL", 0, "Annual Leave" },
                    { 2, 10, false, "SL", 3, "Sick Leave" },
                    { 3, 5, true, "EL", 6, "Emergency Leave" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "IsActive", "Key", "Name" },
                values: new object[,]
                {
                    { 1, true, "ADMIN", "Administrator" },
                    { 2, true, "HR_MANAGER", "HR Manager" },
                    { 3, true, "DEPT_MANAGER", "Department Manager" },
                    { 4, true, "EMPLOYEE", "Employee" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "DepartmentId", "Email", "EmployeeCode", "FullName", "Gender", "PhoneNumber" },
                values: new object[] { 1, 1, "admin@example.com", "EMP000", "System Administrator", "Male", "0000000000" });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Name", "RoleId" },
                values: new object[,]
                {
                    { 1, "All", 1 },
                    { 2, "Employees, LeaveRequests", 2 },
                    { 3, "LeaveRequests, Approvals", 3 },
                    { 4, "LeaveRequests", 4 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "EmployeeId", "IsActive", "PasswordHash", "UserName" },
                values: new object[] { 1, 1, true, "admin", "admin" });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Key",
                table: "Roles",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaveTypes_Code",
                table: "LeaveTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_RequestNumber",
                table: "LeaveRequests",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaveEntitlements_EmployeeId_LeaveTypeId_Year",
                table: "LeaveEntitlements",
                columns: new[] { "EmployeeId", "LeaveTypeId", "Year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmployeeCode",
                table: "Employees",
                column: "EmployeeCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Code",
                table: "Departments",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clearances_ClearanceNumber",
                table: "Clearances",
                column: "ClearanceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalSteps_ApprovalWorkflowId_StepNumber",
                table: "ApprovalSteps",
                columns: new[] { "ApprovalWorkflowId", "StepNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveBalances_EmployeeId_LeaveTypeId_Year",
                table: "LeaveBalances",
                columns: new[] { "EmployeeId", "LeaveTypeId", "Year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaveBalances_LeaveTypeId",
                table: "LeaveBalances",
                column: "LeaveTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Approvals_ApprovalSteps_ApprovalStepId",
                table: "Approvals",
                column: "ApprovalStepId",
                principalTable: "ApprovalSteps",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Approvals_LeaveRequests_LeaveRequestId",
                table: "Approvals",
                column: "LeaveRequestId",
                principalTable: "LeaveRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Approvals_Users_ApproverId",
                table: "Approvals",
                column: "ApproverId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalSteps_ApprovalWorkflows_ApprovalWorkflowId",
                table: "ApprovalSteps",
                column: "ApprovalWorkflowId",
                principalTable: "ApprovalWorkflows",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalWorkflows_Roles_RoleId",
                table: "ApprovalWorkflows",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClearanceDepartments_Departments_DepartmentId",
                table: "ClearanceDepartments",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClearanceItems_ClearanceDepartments_ClearanceDepartmentId",
                table: "ClearanceItems",
                column: "ClearanceDepartmentId",
                principalTable: "ClearanceDepartments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Clearances_ClearanceDepartments_ClearanceDepartmentId",
                table: "Clearances",
                column: "ClearanceDepartmentId",
                principalTable: "ClearanceDepartments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clearances_Employees_EmployeeId",
                table: "Clearances",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clearances_LeaveRequests_LeaveRequestId",
                table: "Clearances",
                column: "LeaveRequestId",
                principalTable: "LeaveRequests",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Approvals_ApprovalSteps_ApprovalStepId",
                table: "Approvals");

            migrationBuilder.DropForeignKey(
                name: "FK_Approvals_LeaveRequests_LeaveRequestId",
                table: "Approvals");

            migrationBuilder.DropForeignKey(
                name: "FK_Approvals_Users_ApproverId",
                table: "Approvals");

            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalSteps_ApprovalWorkflows_ApprovalWorkflowId",
                table: "ApprovalSteps");

            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalWorkflows_Roles_RoleId",
                table: "ApprovalWorkflows");

            migrationBuilder.DropForeignKey(
                name: "FK_ClearanceDepartments_Departments_DepartmentId",
                table: "ClearanceDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_ClearanceItems_ClearanceDepartments_ClearanceDepartmentId",
                table: "ClearanceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Clearances_ClearanceDepartments_ClearanceDepartmentId",
                table: "Clearances");

            migrationBuilder.DropForeignKey(
                name: "FK_Clearances_Employees_EmployeeId",
                table: "Clearances");

            migrationBuilder.DropForeignKey(
                name: "FK_Clearances_LeaveRequests_LeaveRequestId",
                table: "Clearances");

            migrationBuilder.DropTable(
                name: "ApprovalSettings");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "ClearanceSettings");

            migrationBuilder.DropTable(
                name: "LeaveBalances");

            migrationBuilder.DropTable(
                name: "LeaveSettings");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserName",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Roles_Key",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_LeaveTypes_Code",
                table: "LeaveTypes");

            migrationBuilder.DropIndex(
                name: "IX_LeaveRequests_RequestNumber",
                table: "LeaveRequests");

            migrationBuilder.DropIndex(
                name: "IX_LeaveEntitlements_EmployeeId_LeaveTypeId_Year",
                table: "LeaveEntitlements");

            migrationBuilder.DropIndex(
                name: "IX_Employees_Email",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_EmployeeCode",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Departments_Code",
                table: "Departments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clearances",
                table: "Clearances");

            migrationBuilder.DropIndex(
                name: "IX_Clearances_ClearanceNumber",
                table: "Clearances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClearanceItems",
                table: "ClearanceItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClearanceDepartments",
                table: "ClearanceDepartments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApprovalWorkflows",
                table: "ApprovalWorkflows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApprovalSteps",
                table: "ApprovalSteps");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalSteps_ApprovalWorkflowId_StepNumber",
                table: "ApprovalSteps");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Approvals",
                table: "Approvals");

            migrationBuilder.DeleteData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.RenameTable(
                name: "Clearances",
                newName: "Clearance");

            migrationBuilder.RenameTable(
                name: "ClearanceItems",
                newName: "ClearanceItem");

            migrationBuilder.RenameTable(
                name: "ClearanceDepartments",
                newName: "ClearanceDepartment");

            migrationBuilder.RenameTable(
                name: "ApprovalWorkflows",
                newName: "ApprovalWorkflow");

            migrationBuilder.RenameTable(
                name: "ApprovalSteps",
                newName: "ApprovalStep");

            migrationBuilder.RenameTable(
                name: "Approvals",
                newName: "Approval");

            migrationBuilder.RenameIndex(
                name: "IX_Clearances_LeaveRequestId",
                table: "Clearance",
                newName: "IX_Clearance_LeaveRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Clearances_EmployeeId",
                table: "Clearance",
                newName: "IX_Clearance_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Clearances_ClearanceDepartmentId",
                table: "Clearance",
                newName: "IX_Clearance_ClearanceDepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_ClearanceItems_ClearanceDepartmentId",
                table: "ClearanceItem",
                newName: "IX_ClearanceItem_ClearanceDepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_ClearanceDepartments_DepartmentId",
                table: "ClearanceDepartment",
                newName: "IX_ClearanceDepartment_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_ApprovalWorkflows_RoleId",
                table: "ApprovalWorkflow",
                newName: "IX_ApprovalWorkflow_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_Approvals_LeaveRequestId",
                table: "Approval",
                newName: "IX_Approval_LeaveRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Approvals_ApproverId",
                table: "Approval",
                newName: "IX_Approval_ApproverId");

            migrationBuilder.RenameIndex(
                name: "IX_Approvals_ApprovalStepId",
                table: "Approval",
                newName: "IX_Approval_ApprovalStepId");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Permissions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "LeaveTypes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "LeaveTypes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "LeaveRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "RequestNumber",
                table: "LeaveRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Gender",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeCode",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "HeadName",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Clearance",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "Clearance",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ClearanceNumber",
                table: "Clearance",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ClearanceItem",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ClearanceDepartment",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ApprovalWorkflow",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ApprovalStep",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Approval",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "Approval",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clearance",
                table: "Clearance",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClearanceItem",
                table: "ClearanceItem",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClearanceDepartment",
                table: "ClearanceDepartment",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ApprovalWorkflow",
                table: "ApprovalWorkflow",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ApprovalStep",
                table: "ApprovalStep",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Approval",
                table: "Approval",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveEntitlements_EmployeeId",
                table: "LeaveEntitlements",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalStep_ApprovalWorkflowId",
                table: "ApprovalStep",
                column: "ApprovalWorkflowId");

            migrationBuilder.AddForeignKey(
                name: "FK_Approval_ApprovalStep_ApprovalStepId",
                table: "Approval",
                column: "ApprovalStepId",
                principalTable: "ApprovalStep",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Approval_LeaveRequests_LeaveRequestId",
                table: "Approval",
                column: "LeaveRequestId",
                principalTable: "LeaveRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Approval_Users_ApproverId",
                table: "Approval",
                column: "ApproverId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalStep_ApprovalWorkflow_ApprovalWorkflowId",
                table: "ApprovalStep",
                column: "ApprovalWorkflowId",
                principalTable: "ApprovalWorkflow",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalWorkflow_Roles_RoleId",
                table: "ApprovalWorkflow",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Clearance_ClearanceDepartment_ClearanceDepartmentId",
                table: "Clearance",
                column: "ClearanceDepartmentId",
                principalTable: "ClearanceDepartment",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clearance_Employees_EmployeeId",
                table: "Clearance",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clearance_LeaveRequests_LeaveRequestId",
                table: "Clearance",
                column: "LeaveRequestId",
                principalTable: "LeaveRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ClearanceDepartment_Departments_DepartmentId",
                table: "ClearanceDepartment",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClearanceItem_ClearanceDepartment_ClearanceDepartmentId",
                table: "ClearanceItem",
                column: "ClearanceDepartmentId",
                principalTable: "ClearanceDepartment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
