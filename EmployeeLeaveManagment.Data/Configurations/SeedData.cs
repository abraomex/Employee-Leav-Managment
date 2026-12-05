using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.Data.Configurations;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Code = "GEN", Name = "General", HeadName = "System", ActivePersonnel = 1 }
        );

        modelBuilder.Entity<Employee>().HasData(
            new Employee
            {
                Id = 1,
                EmployeeCode = "EMP000",
                FullName = "System Administrator",
                Gender = "Male",
                Email = "admin@example.com",
                PhoneNumber = "0000000000",
                DepartmentId = 1
            }
        );

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Administrator", Key = "ADMIN", IsActive = true },
            new Role { Id = 2, Name = "HR Manager", Key = "HR_MANAGER", IsActive = true },
            new Role { Id = 3, Name = "Department Manager", Key = "DEPT_MANAGER", IsActive = true },
            new Role { Id = 4, Name = "Employee", Key = "EMPLOYEE", IsActive = true }
        );

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, UserName = "admin", PasswordHash = "admin", IsActive = true, EmployeeId = 1 }
        );

        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { UserId = 1, RoleId = 1 }
        );

        modelBuilder.Entity<Permission>().HasData(
            new Permission { Id = 1, RoleId = 1, Name = "All" },
            new Permission { Id = 2, RoleId = 2, Name = "Employees, LeaveRequests" },
            new Permission { Id = 3, RoleId = 3, Name = "LeaveRequests, Approvals" },
            new Permission { Id = 4, RoleId = 4, Name = "LeaveRequests" }
        );

        modelBuilder.Entity<LeaveType>().HasData(
            new LeaveType { Id = 1, Code = "AL", Name = "Annual Leave", AnnualQuota = 20, MinimumServiceMonths = 0, ClearanceRequired = false },
            new LeaveType { Id = 2, Code = "SL", Name = "Sick Leave", AnnualQuota = 10, MinimumServiceMonths = 3, ClearanceRequired = false },
            new LeaveType { Id = 3, Code = "EL", Name = "Emergency Leave", AnnualQuota = 5, MinimumServiceMonths = 6, ClearanceRequired = true }
        );
    }
}
