using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IApprovalWorkflowService
{
    Task<List<ApprovalWorkflowDto>> GetAllAsync();
    Task<ApprovalWorkflowDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateApprovalWorkflowDto dto);
    Task<bool> UpdateAsync(int id, CreateApprovalWorkflowDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> AddStepAsync(CreateApprovalStepDto dto);
    Task<bool> RemoveStepAsync(int id);
}
