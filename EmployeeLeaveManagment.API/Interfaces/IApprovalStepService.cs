using EmployeeLeaveManagment.API.DTOs;

namespace EmployeeLeaveManagment.API.Interfaces;

public interface IApprovalStepService
{
    Task<List<ApprovalStepDto>> GetAllAsync();
    Task<ApprovalStepDto?> GetByIdAsync(int id);
    Task<List<ApprovalStepDto>> GetByWorkflowIdAsync(int workflowId);
    Task<bool> CreateAsync(CreateApprovalStepDto dto);
    Task<bool> UpdateAsync(int id, UpdateApprovalStepDto dto);
    Task<bool> DeleteAsync(int id);
}
