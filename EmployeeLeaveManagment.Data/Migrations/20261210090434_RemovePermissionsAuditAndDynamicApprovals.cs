using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeLeaveManagment.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemovePermissionsAuditAndDynamicApprovals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Approvals_ApprovalSteps_ApprovalStepId",
                table: "Approvals");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequests_ApprovalWorkflows_ApprovalWorkflowId",
                table: "LeaveRequests");

            migrationBuilder.DropIndex(
                name: "IX_LeaveRequests_ApprovalWorkflowId",
                table: "LeaveRequests");

            migrationBuilder.DropIndex(
                name: "IX_Approvals_ApprovalStepId",
                table: "Approvals");

            migrationBuilder.DropIndex(
                name: "IX_Approvals_LeaveRequestId_ApprovalStepId",
                table: "Approvals");

            migrationBuilder.AddColumn<int>(
                name: "StepNumber",
                table: "Approvals",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StepName",
                table: "Approvals",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE approvals
                SET StepNumber = steps.StepNumber,
                    StepName = steps.Name
                FROM Approvals AS approvals
                INNER JOIN ApprovalSteps AS steps ON approvals.ApprovalStepId = steps.Id;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "StepNumber",
                table: "Approvals",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StepName",
                table: "Approvals",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "ApprovalStepId",
                table: "Approvals");

            migrationBuilder.DropColumn(
                name: "ApprovalWorkflowId",
                table: "LeaveRequests");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_LeaveRequestId_StepNumber",
                table: "Approvals",
                columns: new[] { "LeaveRequestId", "StepNumber" },
                unique: true);

            migrationBuilder.Sql("DELETE FROM Settings WHERE Category = 'Approval';");

            migrationBuilder.DropTable(name: "ApprovalSteps");
            migrationBuilder.DropTable(name: "ApprovalWorkflows");
            migrationBuilder.DropTable(name: "AuditLogs");
            migrationBuilder.DropTable(name: "RolePermissions");
            migrationBuilder.DropTable(name: "Permissions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StepName",
                table: "Approvals");

            migrationBuilder.RenameColumn(
                name: "StepNumber",
                table: "Approvals",
                newName: "ApprovalStepId");

            migrationBuilder.RenameIndex(
                name: "IX_Approvals_LeaveRequestId_StepNumber",
                table: "Approvals",
                newName: "IX_Approvals_LeaveRequestId_ApprovalStepId");

            migrationBuilder.AddColumn<int>(
                name: "ApprovalWorkflowId",
                table: "LeaveRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ApprovalWorkflows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LeaveTypeId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalWorkflows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovalWorkflows_LeaveTypes_LeaveTypeId",
                        column: x => x.LeaveTypeId,
                        principalTable: "LeaveTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: true),
                    EntityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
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
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApprovalSteps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApprovalWorkflowId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StepNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovalSteps_ApprovalWorkflows_ApprovalWorkflowId",
                        column: x => x.ApprovalWorkflowId,
                        principalTable: "ApprovalWorkflows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApprovalSteps_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_ApprovalWorkflowId",
                table: "LeaveRequests",
                column: "ApprovalWorkflowId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_ApprovalStepId",
                table: "Approvals",
                column: "ApprovalStepId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalSteps_ApprovalWorkflowId_StepNumber",
                table: "ApprovalSteps",
                columns: new[] { "ApprovalWorkflowId", "StepNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalSteps_RoleId",
                table: "ApprovalSteps",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalWorkflows_LeaveTypeId",
                table: "ApprovalWorkflows",
                column: "LeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Code",
                table: "Permissions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.Sql("""
                INSERT INTO ApprovalWorkflows (Name, LeaveTypeId)
                SELECT CONCAT(LeaveTypes.Name, ' Approval'), LeaveTypes.Id
                FROM LeaveTypes;

                INSERT INTO ApprovalSteps (ApprovalWorkflowId, StepNumber, Name, RoleId)
                SELECT ApprovalWorkflows.Id, 1, 'Department Manager', Roles.Id
                FROM ApprovalWorkflows
                CROSS JOIN Roles
                WHERE Roles.[Key] = 'DEPT_MANAGER';

                INSERT INTO ApprovalSteps (ApprovalWorkflowId, StepNumber, Name, RoleId)
                SELECT ApprovalWorkflows.Id, 2, 'HR Manager', Roles.Id
                FROM ApprovalWorkflows
                CROSS JOIN Roles
                WHERE Roles.[Key] = 'HR_MANAGER';

                UPDATE LeaveRequests
                SET ApprovalWorkflowId = ApprovalWorkflows.Id
                FROM LeaveRequests
                INNER JOIN ApprovalWorkflows ON ApprovalWorkflows.LeaveTypeId = LeaveRequests.LeaveTypeId;

                UPDATE Approvals
                SET ApprovalStepId = ApprovalSteps.Id
                FROM Approvals
                INNER JOIN LeaveRequests ON LeaveRequests.Id = Approvals.LeaveRequestId
                INNER JOIN ApprovalSteps ON ApprovalSteps.ApprovalWorkflowId = LeaveRequests.ApprovalWorkflowId
                    AND ApprovalSteps.StepNumber = Approvals.ApprovalStepId;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_Approvals_ApprovalSteps_ApprovalStepId",
                table: "Approvals",
                column: "ApprovalStepId",
                principalTable: "ApprovalSteps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_ApprovalWorkflows_ApprovalWorkflowId",
                table: "LeaveRequests",
                column: "ApprovalWorkflowId",
                principalTable: "ApprovalWorkflows",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
