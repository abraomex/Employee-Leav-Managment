using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class ApprovalStepService : IApprovalStepService
{
    private readonly AppDbContext _context;

    public ApprovalStepService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ApprovalStepDto>> GetAllAsync()
    {
        return await _context.ApprovalSteps
            .Select(step => new ApprovalStepDto
            {
                Id = step.Id,
                ApprovalWorkflowId = step.ApprovalWorkflowId,
                StepNumber = step.StepNumber,
                Name = step.Name,
                RoleId = step.RoleId,
                RoleName = step.Role.Name
            })
            .ToListAsync();
    }

    public async Task<ApprovalStepDto?> GetByIdAsync(int id)
    {
        return await _context.ApprovalSteps
            .Where(step => step.Id == id)
            .Select(step => new ApprovalStepDto
            {
                Id = step.Id,
                ApprovalWorkflowId = step.ApprovalWorkflowId,
                StepNumber = step.StepNumber,
                Name = step.Name,
                RoleId = step.RoleId,
                RoleName = step.Role.Name
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<ApprovalStepDto>> GetByWorkflowIdAsync(int workflowId)
    {
        return await _context.ApprovalSteps
            .Where(step => step.ApprovalWorkflowId == workflowId)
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
            .ToListAsync();
    }

    public async Task<bool> CreateAsync(CreateApprovalStepDto dto)
    {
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

    public async Task<bool> UpdateAsync(int id, UpdateApprovalStepDto dto)
    {
        ApprovalStep? step = await _context.ApprovalSteps.FindAsync(id);

        if (step is null)
        {
            return false;
        }

        step.ApprovalWorkflowId = dto.ApprovalWorkflowId;
        step.StepNumber = dto.StepNumber;
        step.Name = dto.Name;
        step.RoleId = dto.RoleId;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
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
