using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IApprovalService
{
    Task<List<ApprovalDto>> GetAllAsync();
    Task<ApprovalDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateApprovalDto dto);
    Task<bool> UpdateAsync(int id, UpdateApprovalDto dto);
    Task<bool> DeleteAsync(int id);
}
