using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class ApprovalWorkflowService : IApprovalWorkflowService
{
    private readonly AppDbContext _context;

    public ApprovalWorkflowService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ApprovalWorkflowDto>> GetAllAsync()
    {
        List<ApprovalWorkflow> workflows = await _context.ApprovalWorkflows
            .Include(workflow => workflow.LeaveType)
            .Include(workflow => workflow.Steps)
                .ThenInclude(step => step.Role)
            .ToListAsync();

        return workflows.Select(ToDto).ToList();
    }

    public async Task<ApprovalWorkflowDto?> GetByIdAsync(int id)
    {
        ApprovalWorkflow? workflow = await _context.ApprovalWorkflows
            .Include(item => item.LeaveType)
            .Include(item => item.Steps)
                .ThenInclude(step => step.Role)
            .FirstOrDefaultAsync(item => item.Id == id);

        return workflow is null ? null : ToDto(workflow);
    }

    public async Task<bool> CreateAsync(CreateApprovalWorkflowDto dto)
    {
        ApprovalWorkflow workflow = new()
        {
            Name = dto.Name,
            LeaveTypeId = dto.LeaveTypeId
        };

        await _context.ApprovalWorkflows.AddAsync(workflow);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, UpdateApprovalWorkflowDto dto)
    {
        ApprovalWorkflow? workflow = await _context.ApprovalWorkflows.FindAsync(id);

        if (workflow is null)
        {
            return false;
        }

        workflow.Name = dto.Name;
        workflow.LeaveTypeId = dto.LeaveTypeId;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        ApprovalWorkflow? workflow = await _context.ApprovalWorkflows.FindAsync(id);

        if (workflow is null)
        {
            return false;
        }

        _context.ApprovalWorkflows.Remove(workflow);
        return await _context.SaveChangesAsync() > 0;
    }

    private static ApprovalWorkflowDto ToDto(ApprovalWorkflow workflow)
    {
        return new ApprovalWorkflowDto
        {
            Id = workflow.Id,
            Name = workflow.Name,
            LeaveTypeId = workflow.LeaveTypeId,
            LeaveTypeName = workflow.LeaveType?.Name ?? string.Empty,
            Steps = workflow.Steps
                .OrderBy(step => step.StepNumber)
                .Select(step => new ApprovalStepDto
                {
                    Id = step.Id,
                    ApprovalWorkflowId = step.ApprovalWorkflowId,
                    StepNumber = step.StepNumber,
                    Name = step.Name,
                    RoleId = step.RoleId,
                    RoleName = step.Role.Name
                })
                .ToList()
        };
    }
}
