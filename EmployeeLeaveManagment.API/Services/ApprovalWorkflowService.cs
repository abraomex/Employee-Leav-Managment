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
            .Include(workflow => workflow.Role)
            .Include(workflow => workflow.Steps)
            .ToListAsync();

        return workflows.Select(workflow => new ApprovalWorkflowDto
        {
            Id = workflow.Id,
            Name = workflow.Name,
            RoleId = workflow.RoleId,
            RoleName = workflow.Role.Name,
            Steps = workflow.Steps
                .OrderBy(step => step.StepNumber)
                .Select(step => new ApprovalStepDto
                {
                    Id = step.Id,
                    ApprovalWorkflowId = step.ApprovalWorkflowId,
                    StepNumber = step.StepNumber,
                    Name = step.Name
                })
                .ToList()
        }).ToList();
    }

    public async Task<ApprovalWorkflowDto?> GetByIdAsync(int id)
    {
        ApprovalWorkflow? workflow = await _context.ApprovalWorkflows
            .Include(item => item.Role)
            .Include(item => item.Steps)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (workflow is null)
        {
            return null;
        }

        return new ApprovalWorkflowDto
        {
            Id = workflow.Id,
            Name = workflow.Name,
            RoleId = workflow.RoleId,
            RoleName = workflow.Role.Name,
            Steps = workflow.Steps
                .OrderBy(step => step.StepNumber)
                .Select(step => new ApprovalStepDto
                {
                    Id = step.Id,
                    ApprovalWorkflowId = step.ApprovalWorkflowId,
                    StepNumber = step.StepNumber,
                    Name = step.Name
                })
                .ToList()
        };
    }

    public async Task<bool> CreateAsync(CreateApprovalWorkflowDto dto)
    {
        ApprovalWorkflow workflow = new()
        {
            Name = dto.Name,
            RoleId = dto.RoleId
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
        workflow.RoleId = dto.RoleId;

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
}
