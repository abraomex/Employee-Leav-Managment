using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IUserRoleService
{
    Task<List<UserRoleDto>> GetAllAsync();
    Task<bool> AssignAsync(CreateUserRoleDto dto);
    Task<bool> RemoveAsync(int userId, int roleId);
}
