using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IRoleService
{
    Task<List<RoleDto>> GetAllAsync();
    Task<RoleDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateRoleDto dto);
    Task<bool> UpdateAsync(int id, UpdateRoleDto dto);
    Task<bool> DeleteAsync(int id);
}
