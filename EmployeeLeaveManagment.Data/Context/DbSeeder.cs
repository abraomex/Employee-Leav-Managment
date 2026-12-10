using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.Data.Context;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await SeedRolesAsync(db);
        await SeedDepartmentsAsync(db);
        await SeedEmployeeAndUserAsync(db);
        await SeedLeaveTypesAsync(db);
        await SeedSettingsAsync(db);
        await SeedClearanceAsync(db);
        await SeedLeaveBalanceAsync(db);
        await SeedSampleDataAsync(db);
    }

    private static async Task SeedRolesAsync(AppDbContext db)
    {
        string[] keys = { "ADMIN", "HR_MANAGER", "DEPT_MANAGER", "EMPLOYEE" };

        foreach (string key in keys)
        {
            if (await db.Roles.AnyAsync(role => role.Key == key))
            {
                continue;
            }

            db.Roles.Add(new Role { Key = key, Name = ToTitle(key) });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedDepartmentsAsync(AppDbContext db)
    {
        (string Code, string Name)[] departments =
        {
            ("GEN", "General"),
            ("HR", "Human Resources"),
            ("FIN", "Finance"),
            ("IT", "Information Technology")
        };

        foreach (var department in departments)
        {
            if (await db.Departments.AnyAsync(existing => existing.Code == department.Code))
            {
                continue;
            }

            db.Departments.Add(new Department { Code = department.Code, Name = department.Name });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedEmployeeAndUserAsync(AppDbContext db)
    {
        Employee? employee = await db.Employees.FirstOrDefaultAsync(existing => existing.EmployeeCode == "EMP000");

        if (employee is null)
        {
            Department department = await db.Departments.FirstAsync(existing => existing.Code == "GEN");
            employee = new Employee
            {
                EmployeeCode = "EMP000",
                FullName = "System Administrator",
                Gender = "Other",
                Email = "admin@example.com",
                PhoneNumber = "0000000000",
                JobTitle = "System Administrator",
                HireDate = DateTime.UtcNow,
                Status = "Active",
                DepartmentId = department.Id
            };
            db.Employees.Add(employee);
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync(user => user.UserName == "admin"))
        {
            db.Users.Add(new User
            {
                UserName = "admin",
                PasswordHash = "admin",
                IsActive = true,
                EmployeeId = employee.Id
            });
            await db.SaveChangesAsync();
        }

        User admin = await db.Users.FirstAsync(user => user.UserName == "admin");
        Role adminRole = await db.Roles.FirstAsync(role => role.Key == "ADMIN");

        if (!await db.UserRoles.AnyAsync(userRole => userRole.UserId == admin.Id && userRole.RoleId == adminRole.Id))
        {
            db.UserRoles.Add(new UserRole { UserId = admin.Id, RoleId = adminRole.Id });
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedLeaveTypesAsync(AppDbContext db)
    {
        (string Code, string Name, int Quota, bool Clearance)[] leaveTypes =
        {
            ("AL", "Annual Leave", 20, false),
            ("SL", "Sick Leave", 10, false),
            ("EL", "Emergency Leave", 5, true)
        };

        foreach (var leaveType in leaveTypes)
        {
            if (await db.LeaveTypes.AnyAsync(existing => existing.Code == leaveType.Code))
            {
                continue;
            }

            db.LeaveTypes.Add(new LeaveType
            {
                Code = leaveType.Code,
                Name = leaveType.Name,
                AnnualQuota = leaveType.Quota,
                MinimumServiceMonths = 0,
                ClearanceRequired = leaveType.Clearance
            });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedSettingsAsync(AppDbContext db)
    {
        (string Category, string Name, string Value)[] settings =
        {
            ("Leave", "MaxCarryOverDays", "5"),
            ("Leave", "MinServiceMonths", "0"),
            ("Clearance", "SequentialClearance", "true")
        };

        foreach (var setting in settings)
        {
            if (await db.Settings.AnyAsync(existing => existing.Category == setting.Category && existing.Name == setting.Name))
            {
                continue;
            }

            db.Settings.Add(new Setting { Category = setting.Category, Name = setting.Name, Value = setting.Value });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedClearanceAsync(AppDbContext db)
    {
        if (await db.ClearanceDepartments.AnyAsync())
        {
            return;
        }

        (string Code, string[] Items)[] clearanceDepartments =
        {
            ("FIN", new[] { "Laptop", "Access Card" }),
            ("HR", new[] { "Documents", "ID Card" }),
            ("IT", new[] { "Email Account", "VPN Access" })
        };

        foreach (var clearanceDepartment in clearanceDepartments)
        {
            Department department = await db.Departments.FirstAsync(existing => existing.Code == clearanceDepartment.Code);
            ClearanceDepartment entity = new()
            {
                DepartmentId = department.Id,
                Items = clearanceDepartment.Items
                    .Select(name => new ClearanceItem { Name = name, IsRequired = true })
                    .ToList()
            };
            db.ClearanceDepartments.Add(entity);
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedLeaveBalanceAsync(AppDbContext db)
    {
        Employee employee = await db.Employees.FirstAsync(existing => existing.EmployeeCode == "EMP000");
        LeaveType annual = await db.LeaveTypes.FirstAsync(leaveType => leaveType.Code == "AL");
        int year = DateTime.UtcNow.Year;

        if (await db.LeaveBalances.AnyAsync(balance => balance.EmployeeId == employee.Id && balance.LeaveTypeId == annual.Id && balance.Year == year))
        {
            return;
        }

        db.LeaveBalances.Add(new LeaveBalance
        {
            EmployeeId = employee.Id,
            LeaveTypeId = annual.Id,
            Year = year,
            BaseDays = annual.AnnualQuota,
            CarryDays = 0,
            BonusDays = 0,
            TotalDays = annual.AnnualQuota,
            UsedDays = 0,
            RemainingDays = annual.AnnualQuota
        });

        await db.SaveChangesAsync();
    }

    private static async Task SeedSampleDataAsync(AppDbContext db)
    {
        if (await db.Employees.AnyAsync(employee => employee.EmployeeCode == "EMP001"))
        {
            return;
        }

        Dictionary<string, Department> departments = await db.Departments.ToDictionaryAsync(department => department.Code);
        Dictionary<string, LeaveType> leaveTypes = await db.LeaveTypes.ToDictionaryAsync(leaveType => leaveType.Code);
        Dictionary<string, Role> roles = await db.Roles.ToDictionaryAsync(role => role.Key);

        (string Code, string Name, string Gender, string Department, string JobTitle, DateTime HireDate, string Email, string Phone)[] employeeData =
        {
            ("EMP001", "Alice Johnson", "Female", "IT", "Software Engineer", new DateTime(2019, 3, 11), "alice.johnson@example.com", "0100000001"),
            ("EMP002", "Bob Smith", "Male", "FIN", "Accountant", new DateTime(2020, 7, 1), "bob.smith@example.com", "0100000002"),
            ("EMP003", "Carla Diaz", "Female", "HR", "HR Officer", new DateTime(2018, 1, 15), "carla.diaz@example.com", "0100000003"),
            ("EMP004", "David Lee", "Male", "IT", "IT Support", new DateTime(2022, 9, 5), "david.lee@example.com", "0100000004"),
            ("EMP005", "Emma Brown", "Female", "FIN", "Finance Manager", new DateTime(2017, 5, 20), "emma.brown@example.com", "0100000005")
        };

        List<Employee> employees = employeeData
            .Select(data => new Employee
            {
                EmployeeCode = data.Code,
                FullName = data.Name,
                Gender = data.Gender,
                Email = data.Email,
                PhoneNumber = data.Phone,
                JobTitle = data.JobTitle,
                HireDate = data.HireDate,
                Status = "Active",
                DepartmentId = departments[data.Department].Id
            })
            .ToList();

        db.Employees.AddRange(employees);
        await db.SaveChangesAsync();

        Dictionary<string, Employee> employeeByCode = employees.ToDictionary(employee => employee.EmployeeCode);

        (string UserName, string EmployeeCode, string RoleKey)[] userData =
        {
            ("alice.johnson", "EMP001", "EMPLOYEE"),
            ("bob.smith", "EMP002", "EMPLOYEE"),
            ("carla.diaz", "EMP003", "HR_MANAGER"),
            ("david.lee", "EMP004", "DEPT_MANAGER")
        };

        foreach (var data in userData)
        {
            User user = new()
            {
                UserName = data.UserName,
                PasswordHash = "password",
                IsActive = true,
                EmployeeId = employeeByCode[data.EmployeeCode].Id
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = roles[data.RoleKey].Id });
            await db.SaveChangesAsync();
        }

        Dictionary<string, User> userByName = await db.Users.ToDictionaryAsync(user => user.UserName);

        int year = DateTime.UtcNow.Year;

        foreach (Employee employee in employees)
        {
            AddBalance(db, employee.Id, leaveTypes["AL"], year, carry: 2, bonus: 0, used: 6);
            AddBalance(db, employee.Id, leaveTypes["SL"], year, carry: 0, bonus: 0, used: 3);
        }

        AddBalance(db, employeeByCode["EMP001"].Id, leaveTypes["EL"], year, carry: 0, bonus: 0, used: 1);
        AddBalance(db, employeeByCode["EMP004"].Id, leaveTypes["EL"], year, carry: 0, bonus: 0, used: 2);
        await db.SaveChangesAsync();

        DateTime today = DateTime.Today;

        List<LeaveRequest> requests = new()
        {
            new() { RequestNumber = "LR-2026-001", EmployeeId = employeeByCode["EMP001"].Id, LeaveTypeId = leaveTypes["AL"].Id, StartDate = today.AddDays(-30), EndDate = today.AddDays(-26), Days = 5, Status = "Approved", Reason = "Family vacation", CreatedAt = today.AddDays(-35), SubmittedAt = today.AddDays(-35) },
            new() { RequestNumber = "LR-2026-002", EmployeeId = employeeByCode["EMP002"].Id, LeaveTypeId = leaveTypes["SL"].Id, StartDate = today.AddDays(-15), EndDate = today.AddDays(-14), Days = 2, Status = "Rejected", Reason = "Medical appointment", CreatedAt = today.AddDays(-18), SubmittedAt = today.AddDays(-18) },
            new() { RequestNumber = "LR-2026-003", EmployeeId = employeeByCode["EMP003"].Id, LeaveTypeId = leaveTypes["AL"].Id, StartDate = today.AddDays(5), EndDate = today.AddDays(9), Days = 5, Status = "Submitted", Reason = "Personal trip", CreatedAt = today.AddDays(-1), SubmittedAt = today.AddDays(-1) },
            new() { RequestNumber = "LR-2026-004", EmployeeId = employeeByCode["EMP004"].Id, LeaveTypeId = leaveTypes["EL"].Id, StartDate = today.AddDays(-5), EndDate = today.AddDays(-3), Days = 3, Status = "Pending Clearance", Reason = "Emergency", CreatedAt = today.AddDays(-10), SubmittedAt = today.AddDays(-10) },
            new() { RequestNumber = "LR-2026-005", EmployeeId = employeeByCode["EMP005"].Id, LeaveTypeId = leaveTypes["AL"].Id, StartDate = today.AddDays(-40), EndDate = today.AddDays(-36), Days = 5, Status = "Completed", Reason = "Annual break", CreatedAt = today.AddDays(-50), SubmittedAt = today.AddDays(-50) },
            new() { RequestNumber = "LR-2026-006", EmployeeId = employeeByCode["EMP001"].Id, LeaveTypeId = leaveTypes["EL"].Id, StartDate = today.AddDays(10), EndDate = today.AddDays(11), Days = 2, Status = "Submitted", Reason = "Personal emergency", CreatedAt = today, SubmittedAt = today }
        };

        db.LeaveRequests.AddRange(requests);
        await db.SaveChangesAsync();

        Dictionary<string, LeaveRequest> requestByNumber = requests.ToDictionary(request => request.RequestNumber);

        AddApprovals(db, requestByNumber["LR-2026-001"], userByName["david.lee"].Id, userByName["carla.diaz"].Id, "Approved");
        AddApprovals(db, requestByNumber["LR-2026-002"], userByName["david.lee"].Id, userByName["carla.diaz"].Id, "Rejected");
        AddApprovals(db, requestByNumber["LR-2026-003"], userByName["david.lee"].Id, userByName["carla.diaz"].Id, "Pending");
        AddApprovals(db, requestByNumber["LR-2026-004"], userByName["david.lee"].Id, userByName["carla.diaz"].Id, "Approved");
        AddApprovals(db, requestByNumber["LR-2026-005"], userByName["david.lee"].Id, userByName["carla.diaz"].Id, "Approved");
        AddApprovals(db, requestByNumber["LR-2026-006"], userByName["david.lee"].Id, userByName["carla.diaz"].Id, "Pending");
        await db.SaveChangesAsync();

        Dictionary<string, ClearanceDepartment> clearanceDepartments = await db.ClearanceDepartments
            .Include(clearanceDepartment => clearanceDepartment.Department)
            .ToDictionaryAsync(clearanceDepartment => clearanceDepartment.Department.Code);

        LeaveRequest clearanceRequest = requestByNumber["LR-2026-004"];

        if (clearanceDepartments.TryGetValue("FIN", out ClearanceDepartment? finance))
        {
            db.Clearances.Add(new Clearance
            {
                ClearanceNumber = "CLR-2026-001",
                LeaveRequestId = clearanceRequest.Id,
                ClearanceDepartmentId = finance.Id,
                Status = "Completed",
                Comments = "Laptop returned",
                CompletedAt = today.AddDays(-2),
                CompletedByUserId = userByName["carla.diaz"].Id
            });
        }

        if (clearanceDepartments.TryGetValue("IT", out ClearanceDepartment? it))
        {
            db.Clearances.Add(new Clearance
            {
                ClearanceNumber = "CLR-2026-002",
                LeaveRequestId = clearanceRequest.Id,
                ClearanceDepartmentId = it.Id,
                Status = "Pending Clearance",
                Comments = string.Empty
            });
        }

        await db.SaveChangesAsync();
    }

    private static void AddBalance(AppDbContext db, int employeeId, LeaveType leaveType, int year, int carry, int bonus, int used)
    {
        int total = leaveType.AnnualQuota + carry + bonus;

        db.LeaveBalances.Add(new LeaveBalance
        {
            EmployeeId = employeeId,
            LeaveTypeId = leaveType.Id,
            Year = year,
            BaseDays = leaveType.AnnualQuota,
            CarryDays = carry,
            BonusDays = bonus,
            TotalDays = total,
            UsedDays = used,
            RemainingDays = Math.Max(0, total - used)
        });
    }

    private static void AddApprovals(AppDbContext db, LeaveRequest request, int departmentManagerId, int hrManagerId, string status)
    {
        DateTime? approvedAt = status == "Approved" ? DateTime.UtcNow : null;

        db.Approvals.Add(new Approval
        {
            LeaveRequestId = request.Id,
            StepNumber = 1,
            StepName = "Department Manager",
            ApproverId = departmentManagerId,
            Status = status,
            Comments = string.Empty,
            ApprovedAt = approvedAt
        });

        db.Approvals.Add(new Approval
        {
            LeaveRequestId = request.Id,
            StepNumber = 2,
            StepName = "HR Manager",
            ApproverId = hrManagerId,
            Status = status,
            Comments = string.Empty,
            ApprovedAt = approvedAt
        });
    }

    private static string ToTitle(string key)
    {
        return string.Join(" ", key.Split('_').Select(part =>
            char.ToUpper(part[0]) + part[1..].ToLower()));
    }
}
