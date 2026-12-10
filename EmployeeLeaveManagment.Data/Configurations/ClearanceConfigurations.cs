using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeLeaveManagment.Data.Configurations;

public class ClearanceConfiguration : IEntityTypeConfiguration<Clearance>
{
    public void Configure(EntityTypeBuilder<Clearance> builder)
    {
        builder.HasKey(clearance => clearance.Id);
        builder.Property(clearance => clearance.ClearanceNumber).IsRequired().HasMaxLength(30);
        builder.Property(clearance => clearance.Status).IsRequired().HasMaxLength(30);
        builder.Property(clearance => clearance.Comments).HasMaxLength(500);
        builder.HasIndex(clearance => clearance.ClearanceNumber).IsUnique();
        builder.HasIndex(clearance => new { clearance.LeaveRequestId, clearance.ClearanceDepartmentId }).IsUnique();
        builder.HasOne(clearance => clearance.LeaveRequest)
            .WithMany(request => request.Clearances)
            .HasForeignKey(clearance => clearance.LeaveRequestId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(clearance => clearance.ClearanceDepartment)
            .WithMany(clearanceDepartment => clearanceDepartment.Clearances)
            .HasForeignKey(clearance => clearance.ClearanceDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(clearance => clearance.CompletedByUser)
            .WithMany()
            .HasForeignKey(clearance => clearance.CompletedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class ClearanceItemStatusConfiguration : IEntityTypeConfiguration<ClearanceItemStatus>
{
    public void Configure(EntityTypeBuilder<ClearanceItemStatus> builder)
    {
        builder.HasKey(itemStatus => itemStatus.Id);
        builder.HasIndex(itemStatus => new { itemStatus.ClearanceId, itemStatus.ClearanceItemId }).IsUnique();
        builder.HasOne(itemStatus => itemStatus.Clearance)
            .WithMany(clearance => clearance.ItemStatuses)
            .HasForeignKey(itemStatus => itemStatus.ClearanceId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(itemStatus => itemStatus.ClearanceItem)
            .WithMany(item => item.ItemStatuses)
            .HasForeignKey(itemStatus => itemStatus.ClearanceItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(itemStatus => itemStatus.ClearedByUser)
            .WithMany()
            .HasForeignKey(itemStatus => itemStatus.ClearedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
