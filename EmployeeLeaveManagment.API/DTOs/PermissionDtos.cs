using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.API.DTOs;

public class PermissionDto
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CreatePermissionDto
{
    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
