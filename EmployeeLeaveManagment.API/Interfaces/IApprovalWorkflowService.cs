using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IApprovalWorkflowService
{
    Task<List<ApprovalWorkflowDto>> GetAllAsync();
    Task<ApprovalWorkflowDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateApprovalWorkflowDto dto);
    Task<bool> UpdateAsync(int id, UpdateApprovalWorkflowDto dto);
    Task<bool> DeleteAsync(int id);
}
