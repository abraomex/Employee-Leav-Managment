using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagment.Data.Configurations;
using EmployeeLeaveManagment.Data.Entities;

namespace EmployeeLeaveManagment.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
        public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
        public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
        public DbSet<ApprovalWorkflow> ApprovalWorkflows => Set<ApprovalWorkflow>();
        public DbSet<ApprovalStep> ApprovalSteps => Set<ApprovalStep>();
        public DbSet<Approval> Approvals => Set<Approval>();
        public DbSet<Clearance> Clearances => Set<Clearance>();
        public DbSet<ClearanceDepartment> ClearanceDepartments => Set<ClearanceDepartment>();
        public DbSet<ClearanceItem> ClearanceItems => Set<ClearanceItem>();
        public DbSet<ClearanceItemStatus> ClearanceItemStatuses => Set<ClearanceItemStatus>();
        public DbSet<Setting> Settings => Set<Setting>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
