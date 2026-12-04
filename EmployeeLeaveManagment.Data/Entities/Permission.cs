namespace EmployeeLeaveManagment.Data.Entities;

public class Permission
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
}
