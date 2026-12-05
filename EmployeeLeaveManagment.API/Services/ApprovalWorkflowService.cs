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
        return await _context.ApprovalWorkflows
            .Include(workflow => workflow.Steps)
            .ThenInclude(step => step.Role)
            .Select(workflow => new ApprovalWorkflowDto
            {
                Id = workflow.Id,
                Name = workflow.Name,
                IsParallel = workflow.IsParallel,
                Steps = workflow.Steps
                    .OrderBy(step => step.StepNumber)
                    .Select(step => new ApprovalStepDto
                    {
                        Id = step.Id,
                        StepNumber = step.StepNumber,
                        Name = step.Name,
                        RoleId = step.RoleId,
                        RoleName = step.Role.Name
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<ApprovalWorkflowDto?> GetByIdAsync(int id)
    {
        return await _context.ApprovalWorkflows
            .Include(workflow => workflow.Steps)
            .ThenInclude(step => step.Role)
            .Where(workflow => workflow.Id == id)
            .Select(workflow => new ApprovalWorkflowDto
            {
                Id = workflow.Id,
                Name = workflow.Name,
                IsParallel = workflow.IsParallel,
                Steps = workflow.Steps
                    .OrderBy(step => step.StepNumber)
                    .Select(step => new ApprovalStepDto
                    {
                        Id = step.Id,
                        StepNumber = step.StepNumber,
                        Name = step.Name,
                        RoleId = step.RoleId,
                        RoleName = step.Role.Name
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateApprovalWorkflowDto dto)
    {
        ApprovalWorkflow workflow = new()
        {
            Name = dto.Name,
            IsParallel = dto.IsParallel
        };

        await _context.ApprovalWorkflows.AddAsync(workflow);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, CreateApprovalWorkflowDto dto)
    {
        ApprovalWorkflow? workflow = await _context.ApprovalWorkflows.FindAsync(id);

        if (workflow is null)
        {
            return false;
        }

        workflow.Name = dto.Name;
        workflow.IsParallel = dto.IsParallel;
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

    public async Task<bool> AddStepAsync(CreateApprovalStepDto dto)
    {
        bool workflowExists = await _context.ApprovalWorkflows.AnyAsync(workflow => workflow.Id == dto.ApprovalWorkflowId);
        bool roleExists = await _context.Roles.AnyAsync(role => role.Id == dto.RoleId && role.IsActive);

        if (!workflowExists || !roleExists)
        {
            return false;
        }

        ApprovalStep step = new()
        {
            ApprovalWorkflowId = dto.ApprovalWorkflowId,
            StepNumber = dto.StepNumber,
            Name = dto.Name,
            RoleId = dto.RoleId
        };

        await _context.ApprovalSteps.AddAsync(step);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveStepAsync(int id)
    {
        ApprovalStep? step = await _context.ApprovalSteps.FindAsync(id);

        if (step is null)
        {
            return false;
        }

        _context.ApprovalSteps.Remove(step);
        return await _context.SaveChangesAsync() > 0;
    }
}
