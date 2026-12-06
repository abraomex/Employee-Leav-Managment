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
                Status = request.Status,
                Reason = request.Reason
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
                Status = request.Status,
                Reason = request.Reason
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateLeaveRequestDto dto)
    {
        LeaveType? leaveType = await _context.LeaveTypes.FindAsync(dto.LeaveTypeId);

        if (leaveType is null)
        {
            return false;
        }

        int days = (dto.EndDate.Date - dto.StartDate.Date).Days + 1;

        ApprovalWorkflow? workflow = await _context.ApprovalWorkflows
            .Include(item => item.Steps)
            .FirstOrDefaultAsync(item => item.LeaveTypeId == dto.LeaveTypeId);

        bool hasWorkflow = workflow is not null && workflow.Steps.Count > 0;

        LeaveRequest request = new()
        {
            RequestNumber = $"LR{DateTime.Now:yyyyMMddHHmmssfff}",
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            ApprovalWorkflowId = hasWorkflow ? workflow!.Id : null,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Days = days,
            Status = "Submitted",
            Reason = dto.Reason,
            SubmittedAt = DateTime.UtcNow
        };

        await _context.LeaveRequests.AddAsync(request);
        await _context.SaveChangesAsync();

        if (hasWorkflow)
        {
            foreach (ApprovalStep step in workflow!.Steps.OrderBy(item => item.StepNumber))
            {
                int? approverId = await _context.UserRoles
                    .Where(userRole => userRole.RoleId == step.RoleId)
                    .Select(userRole => (int?)userRole.UserId)
                    .FirstOrDefaultAsync();

                _context.Approvals.Add(new Approval
                {
                    LeaveRequestId = request.Id,
                    ApprovalStepId = step.Id,
                    ApproverId = approverId,
                    Status = "Pending"
                });
            }

            await _context.SaveChangesAsync();
            return true;
        }

        await WorkflowAdvancer.AdvanceAsync(_context, request, leaveType);
        return true;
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
        request.Reason = dto.Reason;
        request.UpdatedAt = DateTime.UtcNow;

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
