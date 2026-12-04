using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface ILeaveEntitlementService
{
    Task<List<LeaveEntitlementDto>> GetAllAsync();
    Task<LeaveEntitlementDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateLeaveEntitlementDto dto);
    Task<bool> UpdateAsync(int id, CreateLeaveEntitlementDto dto);
    Task<bool> DeleteAsync(int id);
}
