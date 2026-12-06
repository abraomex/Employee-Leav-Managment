using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeLeaveManagment.Data.Migrations
{
    /// <inheritdoc />
    public partial class ApprovalWorkflowProcessing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Approval_ApprovalStep_ApprovalStepId",
                table: "Approval");

            migrationBuilder.DropForeignKey(
                name: "FK_Approval_LeaveRequest_LeaveRequestId",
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
                name: "FK_Clearance_LeaveRequest_LeaveRequestId",
                table: "Clearance");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveEntitlement_Employees_EmployeeId",
                table: "LeaveEntitlement");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveEntitlement_LeaveType_LeaveTypeId",
                table: "LeaveEntitlement");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequest_Employees_EmployeeId",
                table: "LeaveRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequest_LeaveType_LeaveTypeId",
                table: "LeaveRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_Permission_Roles_RoleId",
                table: "Permission");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Permission",
                table: "Permission");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LeaveType",
                table: "LeaveType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LeaveRequest",
                table: "LeaveRequest");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LeaveEntitlement",
                table: "LeaveEntitlement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApprovalWorkflow",
                table: "ApprovalWorkflow");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApprovalStep",
                table: "ApprovalStep");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Approval",
                table: "Approval");

            migrationBuilder.RenameTable(
                name: "Permission",
                newName: "Permissions");

            migrationBuilder.RenameTable(
                name: "LeaveType",
                newName: "LeaveTypes");

            migrationBuilder.RenameTable(
                name: "LeaveRequest",
                newName: "LeaveRequests");

            migrationBuilder.RenameTable(
                name: "LeaveEntitlement",
                newName: "LeaveEntitlements");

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
                name: "IX_Permission_RoleId",
                table: "Permissions",
                newName: "IX_Permissions_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveRequest_LeaveTypeId",
                table: "LeaveRequests",
                newName: "IX_LeaveRequests_LeaveTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveRequest_EmployeeId",
                table: "LeaveRequests",
                newName: "IX_LeaveRequests_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveEntitlement_LeaveTypeId",
                table: "LeaveEntitlements",
                newName: "IX_LeaveEntitlements_LeaveTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveEntitlement_EmployeeId",
                table: "LeaveEntitlements",
                newName: "IX_LeaveEntitlements_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_ApprovalWorkflow_RoleId",
                table: "ApprovalWorkflows",
                newName: "IX_ApprovalWorkflows_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_ApprovalStep_ApprovalWorkflowId",
                table: "ApprovalSteps",
                newName: "IX_ApprovalSteps_ApprovalWorkflowId");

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

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "ApprovalWorkflows",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsParallel",
                table: "ApprovalWorkflows",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "ApprovalSteps",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Permissions",
                table: "Permissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveTypes",
                table: "LeaveTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveRequests",
                table: "LeaveRequests",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveEntitlements",
                table: "LeaveEntitlements",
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

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalSteps_RoleId",
                table: "ApprovalSteps",
                column: "RoleId");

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
                name: "FK_ApprovalSteps_Roles_RoleId",
                table: "ApprovalSteps",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalWorkflows_Roles_RoleId",
                table: "ApprovalWorkflows",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clearance_LeaveRequests_LeaveRequestId",
                table: "Clearance",
                column: "LeaveRequestId",
                principalTable: "LeaveRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveEntitlements_Employees_EmployeeId",
                table: "LeaveEntitlements",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveEntitlements_LeaveTypes_LeaveTypeId",
                table: "LeaveEntitlements",
                column: "LeaveTypeId",
                principalTable: "LeaveTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_Employees_EmployeeId",
                table: "LeaveRequests",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_LeaveTypes_LeaveTypeId",
                table: "LeaveRequests",
                column: "LeaveTypeId",
                principalTable: "LeaveTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Permissions_Roles_RoleId",
                table: "Permissions",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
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
                name: "FK_ApprovalSteps_Roles_RoleId",
                table: "ApprovalSteps");

            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalWorkflows_Roles_RoleId",
                table: "ApprovalWorkflows");

            migrationBuilder.DropForeignKey(
                name: "FK_Clearance_LeaveRequests_LeaveRequestId",
                table: "Clearance");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveEntitlements_Employees_EmployeeId",
                table: "LeaveEntitlements");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveEntitlements_LeaveTypes_LeaveTypeId",
                table: "LeaveEntitlements");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequests_Employees_EmployeeId",
                table: "LeaveRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequests_LeaveTypes_LeaveTypeId",
                table: "LeaveRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Permissions_Roles_RoleId",
                table: "Permissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Permissions",
                table: "Permissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LeaveTypes",
                table: "LeaveTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LeaveRequests",
                table: "LeaveRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LeaveEntitlements",
                table: "LeaveEntitlements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApprovalWorkflows",
                table: "ApprovalWorkflows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApprovalSteps",
                table: "ApprovalSteps");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalSteps_RoleId",
                table: "ApprovalSteps");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Approvals",
                table: "Approvals");

            migrationBuilder.DropColumn(
                name: "IsParallel",
                table: "ApprovalWorkflows");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "ApprovalSteps");

            migrationBuilder.RenameTable(
                name: "Permissions",
                newName: "Permission");

            migrationBuilder.RenameTable(
                name: "LeaveTypes",
                newName: "LeaveType");

            migrationBuilder.RenameTable(
                name: "LeaveRequests",
                newName: "LeaveRequest");

            migrationBuilder.RenameTable(
                name: "LeaveEntitlements",
                newName: "LeaveEntitlement");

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
                name: "IX_Permissions_RoleId",
                table: "Permission",
                newName: "IX_Permission_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveRequests_LeaveTypeId",
                table: "LeaveRequest",
                newName: "IX_LeaveRequest_LeaveTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveRequests_EmployeeId",
                table: "LeaveRequest",
                newName: "IX_LeaveRequest_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveEntitlements_LeaveTypeId",
                table: "LeaveEntitlement",
                newName: "IX_LeaveEntitlement_LeaveTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_LeaveEntitlements_EmployeeId",
                table: "LeaveEntitlement",
                newName: "IX_LeaveEntitlement_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_ApprovalWorkflows_RoleId",
                table: "ApprovalWorkflow",
                newName: "IX_ApprovalWorkflow_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_ApprovalSteps_ApprovalWorkflowId",
                table: "ApprovalStep",
                newName: "IX_ApprovalStep_ApprovalWorkflowId");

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

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "ApprovalWorkflow",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Permission",
                table: "Permission",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveType",
                table: "LeaveType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveRequest",
                table: "LeaveRequest",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveEntitlement",
                table: "LeaveEntitlement",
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

            migrationBuilder.AddForeignKey(
                name: "FK_Approval_ApprovalStep_ApprovalStepId",
                table: "Approval",
                column: "ApprovalStepId",
                principalTable: "ApprovalStep",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Approval_LeaveRequest_LeaveRequestId",
                table: "Approval",
                column: "LeaveRequestId",
                principalTable: "LeaveRequest",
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
                name: "FK_Clearance_LeaveRequest_LeaveRequestId",
                table: "Clearance",
                column: "LeaveRequestId",
                principalTable: "LeaveRequest",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveEntitlement_Employees_EmployeeId",
                table: "LeaveEntitlement",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveEntitlement_LeaveType_LeaveTypeId",
                table: "LeaveEntitlement",
                column: "LeaveTypeId",
                principalTable: "LeaveType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequest_Employees_EmployeeId",
                table: "LeaveRequest",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequest_LeaveType_LeaveTypeId",
                table: "LeaveRequest",
                column: "LeaveTypeId",
                principalTable: "LeaveType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Permission_Roles_RoleId",
                table: "Permission",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
