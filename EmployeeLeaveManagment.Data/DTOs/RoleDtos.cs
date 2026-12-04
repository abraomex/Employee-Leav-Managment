using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.Data.DTOs;

public class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CreateRoleDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Key { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class UpdateRoleDto : CreateRoleDto
{
}
