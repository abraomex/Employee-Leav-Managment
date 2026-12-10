using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface ILeaveBalanceService
{
    Task<List<LeaveBalanceDto>> GetAllAsync();
    Task<LeaveBalanceDto?> GetByIdAsync(int id);
    Task<List<LeaveBalanceDto>> GetByEmployeeIdAsync(int employeeId);
    Task<int> GenerateCurrentYearAsync();
}
