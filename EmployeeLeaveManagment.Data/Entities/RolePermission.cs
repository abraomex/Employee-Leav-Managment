using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.Data.Entities;

[PrimaryKey(nameof(RoleId), nameof(PermissionId))]
public class RolePermission
{
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public int PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
}
