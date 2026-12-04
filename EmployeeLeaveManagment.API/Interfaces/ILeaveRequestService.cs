using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface ILeaveRequestService
{
    Task<List<LeaveRequestDto>> GetAllAsync();
    Task<LeaveRequestDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateLeaveRequestDto dto);
    Task<bool> UpdateAsync(int id, UpdateLeaveRequestDto dto);
    Task<bool> DeleteAsync(int id);
}
