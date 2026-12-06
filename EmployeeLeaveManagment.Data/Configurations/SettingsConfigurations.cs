using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeLeaveManagment.Data.Configurations;

public class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        builder.HasKey(setting => setting.Id);
        builder.Property(setting => setting.Category).IsRequired().HasMaxLength(50);
        builder.Property(setting => setting.Name).IsRequired().HasMaxLength(100);
        builder.Property(setting => setting.Value).IsRequired().HasMaxLength(500);
        builder.HasIndex(setting => new { setting.Category, setting.Name }).IsUnique();
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(log => log.Id);
        builder.Property(log => log.Action).IsRequired().HasMaxLength(100);
        builder.Property(log => log.EntityName).IsRequired().HasMaxLength(100);
        builder.HasOne(log => log.User)
            .WithMany()
            .HasForeignKey(log => log.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
