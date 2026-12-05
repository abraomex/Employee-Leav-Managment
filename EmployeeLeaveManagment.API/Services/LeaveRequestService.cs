using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly AppDbContext _context;

    public LeaveRequestService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync()
    {
        return await _context.LeaveRequests
            .Select(request => new LeaveRequestDto
            {
                Id = request.Id,
                RequestNumber = request.RequestNumber,
                EmployeeId = request.EmployeeId,
                EmployeeName = request.Employee.FullName,
                LeaveTypeId = request.LeaveTypeId,
                LeaveTypeName = request.LeaveType.Name,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Days = request.Days,
                Status = request.Status
            })
            .ToListAsync();
    }

    public async Task<LeaveRequestDto?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .Where(request => request.Id == id)
            .Select(request => new LeaveRequestDto
            {
                Id = request.Id,
                RequestNumber = request.RequestNumber,
                EmployeeId = request.EmployeeId,
                EmployeeName = request.Employee.FullName,
                LeaveTypeId = request.LeaveTypeId,
                LeaveTypeName = request.LeaveType.Name,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Days = request.Days,
                Status = request.Status
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateLeaveRequestDto dto)
    {
        int days = (dto.EndDate.Date - dto.StartDate.Date).Days + 1;

        ApprovalWorkflow? workflow = await _context.ApprovalWorkflows
            .Include(item => item.Steps)
            .Where(item => item.Steps.Any())
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync();

        if (workflow is null)
        {
            return false;
        }

        List<ApprovalStep> steps = workflow.Steps
            .OrderBy(step => step.StepNumber)
            .ToList();

        if (!workflow.IsParallel)
        {
            steps = steps.Take(1).ToList();
        }

        List<Approval> approvals = new();

        foreach (ApprovalStep step in steps)
        {
            int approverId = await _context.Users
                .Where(user => user.IsActive && user.UserRoles.Any(userRole =>
                    userRole.RoleId == step.RoleId && userRole.Role.IsActive))
                .Select(user => user.Id)
                .FirstOrDefaultAsync();

            if (approverId == 0)
            {
                return false;
            }

            approvals.Add(new Approval
            {
                ApproverId = approverId,
                ApprovalStepId = step.Id,
                Status = "Pending",
                Comments = string.Empty
            });
        }

        LeaveRequest request = new()
        {
            RequestNumber = $"LR{DateTime.Now:yyyyMMddHHmmss}",
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Days = days,
            Status = "Pending Approval"
        };

        await _context.LeaveRequests.AddAsync(request);
        foreach (Approval approval in approvals)
        {
            approval.LeaveRequest = request;
        }

        await _context.Approvals.AddRangeAsync(approvals);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(int id, UpdateLeaveRequestDto dto)
    {
        LeaveRequest? request = await _context.LeaveRequests.FindAsync(id);

        if (request is null)
        {
            return false;
        }

        request.EmployeeId = dto.EmployeeId;
        request.LeaveTypeId = dto.LeaveTypeId;
        request.StartDate = dto.StartDate;
        request.EndDate = dto.EndDate;
        request.Days = (dto.EndDate.Date - dto.StartDate.Date).Days + 1;
        request.Status = dto.Status;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LeaveRequest? request = await _context.LeaveRequests.FindAsync(id);

        if (request is null)
        {
            return false;
        }

        _context.LeaveRequests.Remove(request);
        return await _context.SaveChangesAsync() > 0;
    }
}
