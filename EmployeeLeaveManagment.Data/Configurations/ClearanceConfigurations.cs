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
        builder.HasOne(clearance => clearance.Employee)
            .WithMany(employee => employee.Clearances)
            .HasForeignKey(clearance => clearance.EmployeeId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(clearance => clearance.LeaveRequest)
            .WithMany(request => request.Clearances)
            .HasForeignKey(clearance => clearance.LeaveRequestId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(clearance => clearance.ClearanceDepartment)
            .WithMany(clearanceDepartment => clearanceDepartment.Clearances)
            .HasForeignKey(clearance => clearance.ClearanceDepartmentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
