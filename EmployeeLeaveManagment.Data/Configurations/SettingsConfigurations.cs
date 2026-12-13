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
