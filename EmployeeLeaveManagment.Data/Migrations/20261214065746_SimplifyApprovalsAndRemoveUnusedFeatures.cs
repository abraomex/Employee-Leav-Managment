using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeLeaveManagment.Data.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyApprovalsAndRemoveUnusedFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.Approvals', N'U') IS NOT NULL
                BEGIN
                    DECLARE @stepNumberAdded bit = 0;
                    IF COL_LENGTH(N'dbo.Approvals', N'StepNumber') IS NULL
                    BEGIN
                        EXEC(N'ALTER TABLE dbo.Approvals ADD StepNumber int NULL');
                        SET @stepNumberAdded = 1;
                    END
                    IF COL_LENGTH(N'dbo.Approvals', N'StepName') IS NULL
                        EXEC(N'ALTER TABLE dbo.Approvals ADD StepName nvarchar(100) NULL');

                    IF COL_LENGTH(N'dbo.Approvals', N'ApprovalStepId') IS NOT NULL
                    BEGIN
                        IF OBJECT_ID(N'dbo.ApprovalSteps', N'U') IS NOT NULL
                            EXEC(N'UPDATE approval SET StepNumber = step.StepNumber, StepName = step.Name FROM dbo.Approvals approval INNER JOIN dbo.ApprovalSteps step ON approval.ApprovalStepId = step.Id');
                        ELSE
                            EXEC(N';WITH numbered AS (SELECT Id, ROW_NUMBER() OVER (PARTITION BY LeaveRequestId ORDER BY ApprovalStepId) AS Number FROM dbo.Approvals) UPDATE approval SET StepNumber = numbered.Number, StepName = CASE WHEN numbered.Number = 1 THEN N''Department Manager'' ELSE N''HR Manager'' END FROM dbo.Approvals approval INNER JOIN numbered ON approval.Id = numbered.Id');
                    END
                    ELSE IF @stepNumberAdded = 1
                        EXEC(N';WITH numbered AS (SELECT Id, ROW_NUMBER() OVER (PARTITION BY LeaveRequestId ORDER BY Id) AS Number FROM dbo.Approvals) UPDATE approval SET StepNumber = numbered.Number FROM dbo.Approvals approval INNER JOIN numbered ON approval.Id = numbered.Id');

                    EXEC(N'UPDATE dbo.Approvals SET StepNumber = 1 WHERE StepNumber IS NULL');
                    EXEC(N'UPDATE dbo.Approvals SET StepName = CASE WHEN StepNumber = 1 THEN N''Department Manager'' ELSE N''HR Manager'' END WHERE StepName IS NULL OR StepName = N''''');

                    DECLARE @approvalForeignKey sysname;
                    SELECT TOP (1) @approvalForeignKey = foreignKey.name
                    FROM sys.foreign_keys foreignKey
                    INNER JOIN sys.foreign_key_columns foreignKeyColumn ON foreignKey.object_id = foreignKeyColumn.constraint_object_id
                    INNER JOIN sys.columns columnInfo ON columnInfo.object_id = foreignKeyColumn.parent_object_id AND columnInfo.column_id = foreignKeyColumn.parent_column_id
                    WHERE foreignKey.parent_object_id = OBJECT_ID(N'dbo.Approvals') AND columnInfo.name = N'ApprovalStepId';
                    IF @approvalForeignKey IS NOT NULL
                    BEGIN
                        DECLARE @dropApprovalForeignKeySql nvarchar(max) = N'ALTER TABLE dbo.Approvals DROP CONSTRAINT ' + QUOTENAME(@approvalForeignKey);
                        EXEC(@dropApprovalForeignKeySql);
                    END

                    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Approvals') AND name = N'IX_Approvals_ApprovalStepId')
                        EXEC(N'DROP INDEX IX_Approvals_ApprovalStepId ON dbo.Approvals');
                    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Approvals') AND name = N'IX_Approvals_LeaveRequestId_ApprovalStepId')
                        EXEC(N'DROP INDEX IX_Approvals_LeaveRequestId_ApprovalStepId ON dbo.Approvals');
                    IF COL_LENGTH(N'dbo.Approvals', N'ApprovalStepId') IS NOT NULL
                        EXEC(N'ALTER TABLE dbo.Approvals DROP COLUMN ApprovalStepId');

                    EXEC(N'ALTER TABLE dbo.Approvals ALTER COLUMN StepNumber int NOT NULL');
                    EXEC(N'ALTER TABLE dbo.Approvals ALTER COLUMN StepName nvarchar(100) NOT NULL');
                    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Approvals') AND name = N'IX_Approvals_LeaveRequestId_StepNumber')
                        EXEC(N'CREATE UNIQUE INDEX IX_Approvals_LeaveRequestId_StepNumber ON dbo.Approvals(LeaveRequestId, StepNumber)');
                END

                IF OBJECT_ID(N'dbo.LeaveRequests', N'U') IS NOT NULL
                BEGIN
                    DECLARE @requestForeignKey sysname;
                    SELECT TOP (1) @requestForeignKey = foreignKey.name
                    FROM sys.foreign_keys foreignKey
                    INNER JOIN sys.foreign_key_columns foreignKeyColumn ON foreignKey.object_id = foreignKeyColumn.constraint_object_id
                    INNER JOIN sys.columns columnInfo ON columnInfo.object_id = foreignKeyColumn.parent_object_id AND columnInfo.column_id = foreignKeyColumn.parent_column_id
                    WHERE foreignKey.parent_object_id = OBJECT_ID(N'dbo.LeaveRequests') AND columnInfo.name = N'ApprovalWorkflowId';
                    IF @requestForeignKey IS NOT NULL
                    BEGIN
                        DECLARE @dropRequestForeignKeySql nvarchar(max) = N'ALTER TABLE dbo.LeaveRequests DROP CONSTRAINT ' + QUOTENAME(@requestForeignKey);
                        EXEC(@dropRequestForeignKeySql);
                    END

                    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.LeaveRequests') AND name = N'IX_LeaveRequests_ApprovalWorkflowId')
                        EXEC(N'DROP INDEX IX_LeaveRequests_ApprovalWorkflowId ON dbo.LeaveRequests');
                    IF COL_LENGTH(N'dbo.LeaveRequests', N'ApprovalWorkflowId') IS NOT NULL
                        EXEC(N'ALTER TABLE dbo.LeaveRequests DROP COLUMN ApprovalWorkflowId');
                END

                IF OBJECT_ID(N'dbo.ApprovalSteps', N'U') IS NOT NULL DROP TABLE dbo.ApprovalSteps;
                IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NOT NULL DROP TABLE dbo.AuditLogs;
                IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NOT NULL DROP TABLE dbo.RolePermissions;
                IF OBJECT_ID(N'dbo.ApprovalWorkflows', N'U') IS NOT NULL DROP TABLE dbo.ApprovalWorkflows;
                IF OBJECT_ID(N'dbo.Permissions', N'U') IS NOT NULL DROP TABLE dbo.Permissions;
                """);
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
