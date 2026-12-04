using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface ILeaveTypeService
{
    Task<List<LeaveTypeDto>> GetAllAsync();
    Task<LeaveTypeDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateLeaveTypeDto dto);
    Task<bool> UpdateAsync(int id, UpdateLeaveTypeDto dto);
    Task<bool> DeleteAsync(int id);
}
