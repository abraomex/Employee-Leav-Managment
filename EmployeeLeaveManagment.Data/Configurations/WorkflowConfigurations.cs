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
        builder.Property(approval => approval.StepName).IsRequired().HasMaxLength(100);
        builder.HasIndex(approval => new { approval.LeaveRequestId, approval.StepNumber }).IsUnique();
        builder.HasOne(approval => approval.LeaveRequest)
            .WithMany(request => request.Approvals)
            .HasForeignKey(approval => approval.LeaveRequestId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(approval => approval.Approver)
            .WithMany(user => user.Approvals)
            .HasForeignKey(approval => approval.ApproverId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
