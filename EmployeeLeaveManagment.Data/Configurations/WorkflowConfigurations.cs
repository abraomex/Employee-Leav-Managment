using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeLeaveManagment.Data.Configurations;

public class ApprovalConfiguration : IEntityTypeConfiguration<Approval>
{
    public void Configure(EntityTypeBuilder<Approval> builder)
    {
        builder.HasKey(approval => approval.Id);
        builder.Property(approval => approval.Status).IsRequired().HasMaxLength(30);
        builder.Property(approval => approval.Comments).HasMaxLength(500);
        builder.HasOne(approval => approval.LeaveRequest)
            .WithMany(request => request.Approvals)
            .HasForeignKey(approval => approval.LeaveRequestId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(approval => approval.Approver)
            .WithMany(user => user.Approvals)
            .HasForeignKey(approval => approval.ApproverId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(approval => approval.ApprovalStep)
            .WithMany(step => step.Approvals)
            .HasForeignKey(approval => approval.ApprovalStepId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class ApprovalStepConfiguration : IEntityTypeConfiguration<ApprovalStep>
{
    public void Configure(EntityTypeBuilder<ApprovalStep> builder)
    {
        builder.HasKey(step => step.Id);
        builder.Property(step => step.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(step => new { step.ApprovalWorkflowId, step.StepNumber }).IsUnique();
        builder.HasOne(step => step.ApprovalWorkflow)
            .WithMany(workflow => workflow.Steps)
            .HasForeignKey(step => step.ApprovalWorkflowId);
    }
}

public class ApprovalWorkflowConfiguration : IEntityTypeConfiguration<ApprovalWorkflow>
{
    public void Configure(EntityTypeBuilder<ApprovalWorkflow> builder)
    {
        builder.HasKey(workflow => workflow.Id);
        builder.Property(workflow => workflow.Name).IsRequired().HasMaxLength(100);
        builder.HasOne(workflow => workflow.Role)
            .WithMany(role => role.ApprovalWorkflows)
            .HasForeignKey(workflow => workflow.RoleId);
    }
}
