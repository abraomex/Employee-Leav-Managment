namespace EmployeeLeaveManagment.Desktop.DTOs;

public class PermissionDto
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CreatePermissionDto
{
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
}
