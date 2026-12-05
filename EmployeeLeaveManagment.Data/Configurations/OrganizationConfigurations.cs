using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeLeaveManagment.Data.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.HasKey(department => department.Id);
        builder.Property(department => department.Code).IsRequired().HasMaxLength(30);
        builder.Property(department => department.Name).IsRequired().HasMaxLength(100);
        builder.Property(department => department.HeadName).HasMaxLength(150);
        builder.HasIndex(department => department.Code).IsUnique();
    }
}

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(employee => employee.Id);
        builder.Property(employee => employee.EmployeeCode).IsRequired().HasMaxLength(50);
        builder.Property(employee => employee.FullName).IsRequired().HasMaxLength(150);
        builder.Property(employee => employee.Gender).HasMaxLength(30);
        builder.Property(employee => employee.Email).IsRequired().HasMaxLength(150);
        builder.Property(employee => employee.PhoneNumber).HasMaxLength(30);
        builder.HasIndex(employee => employee.EmployeeCode).IsUnique();
        builder.HasIndex(employee => employee.Email).IsUnique();
        builder.HasOne(employee => employee.Department)
            .WithMany(department => department.Employees)
            .HasForeignKey(employee => employee.DepartmentId);
    }
}

public class ClearanceDepartmentConfiguration : IEntityTypeConfiguration<ClearanceDepartment>
{
    public void Configure(EntityTypeBuilder<ClearanceDepartment> builder)
    {
        builder.HasKey(clearanceDepartment => clearanceDepartment.Id);
        builder.Property(clearanceDepartment => clearanceDepartment.Name).IsRequired().HasMaxLength(100);
        builder.HasOne(clearanceDepartment => clearanceDepartment.Department)
            .WithMany(department => department.ClearanceDepartments)
            .HasForeignKey(clearanceDepartment => clearanceDepartment.DepartmentId);
    }
}

public class ClearanceItemConfiguration : IEntityTypeConfiguration<ClearanceItem>
{
    public void Configure(EntityTypeBuilder<ClearanceItem> builder)
    {
        builder.HasKey(clearanceItem => clearanceItem.Id);
        builder.Property(clearanceItem => clearanceItem.Name).IsRequired().HasMaxLength(100);
        builder.HasOne(clearanceItem => clearanceItem.ClearanceDepartment)
            .WithMany(clearanceDepartment => clearanceDepartment.Items)
            .HasForeignKey(clearanceItem => clearanceItem.ClearanceDepartmentId);
    }
}
