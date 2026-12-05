using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeLeaveManagment.Data.Configurations;

public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
    public void Configure(EntityTypeBuilder<LeaveType> builder)
    {
        builder.HasKey(leaveType => leaveType.Id);
        builder.Property(leaveType => leaveType.Code).IsRequired().HasMaxLength(20);
        builder.Property(leaveType => leaveType.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(leaveType => leaveType.Code).IsUnique();
    }
}

public class LeaveEntitlementConfiguration : IEntityTypeConfiguration<LeaveEntitlement>
{
    public void Configure(EntityTypeBuilder<LeaveEntitlement> builder)
    {
        builder.HasKey(entitlement => entitlement.Id);
        builder.HasIndex(entitlement => new { entitlement.EmployeeId, entitlement.LeaveTypeId, entitlement.Year }).IsUnique();
        builder.HasOne(entitlement => entitlement.Employee)
            .WithMany(employee => employee.LeaveEntitlements)
            .HasForeignKey(entitlement => entitlement.EmployeeId);
        builder.HasOne(entitlement => entitlement.LeaveType)
            .WithMany(leaveType => leaveType.LeaveEntitlements)
            .HasForeignKey(entitlement => entitlement.LeaveTypeId);
    }
}

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.HasKey(request => request.Id);
        builder.Property(request => request.RequestNumber).IsRequired().HasMaxLength(30);
        builder.Property(request => request.Status).IsRequired().HasMaxLength(30);
        builder.HasIndex(request => request.RequestNumber).IsUnique();
        builder.HasOne(request => request.Employee)
            .WithMany(employee => employee.LeaveRequests)
            .HasForeignKey(request => request.EmployeeId);
        builder.HasOne(request => request.LeaveType)
            .WithMany(leaveType => leaveType.LeaveRequests)
            .HasForeignKey(request => request.LeaveTypeId);
    }
}

public class LeaveBalanceConfiguration : IEntityTypeConfiguration<LeaveBalance>
{
    public void Configure(EntityTypeBuilder<LeaveBalance> builder)
    {
        builder.HasKey(balance => balance.Id);
        builder.HasIndex(balance => new { balance.EmployeeId, balance.LeaveTypeId, balance.Year }).IsUnique();
        builder.HasOne(balance => balance.Employee)
            .WithMany()
            .HasForeignKey(balance => balance.EmployeeId);
        builder.HasOne(balance => balance.LeaveType)
            .WithMany()
            .HasForeignKey(balance => balance.LeaveTypeId);
    }
}
