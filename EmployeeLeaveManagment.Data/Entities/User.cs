namespace EmployeeLeaveManagment.Data.Entities;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
}
