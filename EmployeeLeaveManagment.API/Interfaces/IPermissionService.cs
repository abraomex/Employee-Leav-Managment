using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IPermissionService
{
    Task<List<PermissionDto>> GetAllAsync();
    Task<List<PermissionDto>> GetByRoleIdAsync(int roleId);
    Task<bool> CreateAsync(CreatePermissionDto dto);
    Task<bool> DeleteAsync(int id);
}
