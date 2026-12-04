using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagment.API.DTOs;

public class UserRoleDto
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
}

public class CreateUserRoleDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }
}
