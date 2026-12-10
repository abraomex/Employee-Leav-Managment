using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IClearanceService
{
    Task<List<ClearanceDto>> GetAllAsync();
    Task<ClearanceDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateClearanceDto dto);
    Task<bool> CreateForLeaveRequestAsync(int leaveRequestId);
    Task<bool> UpdateAsync(int id, UpdateClearanceDto dto);
    Task<bool> DeleteAsync(int id);
}
