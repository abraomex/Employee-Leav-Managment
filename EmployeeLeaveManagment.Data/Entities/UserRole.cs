using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.Data.Entities;

[PrimaryKey(nameof(UserId), nameof(RoleId))]
public class UserRole
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}
