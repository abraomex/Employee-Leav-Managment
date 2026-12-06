using EmployeeLeaveManagment.API.DTOs;
using EmployeeLeaveManagment.API.Interfaces;
using EmployeeLeaveManagment.Data.Context;
using EmployeeLeaveManagment.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagment.API.Services;

public class ApprovalService : IApprovalService
{
    private readonly AppDbContext _context;

    public ApprovalService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ApprovalDto>> GetAllAsync()
    {
        return await _context.Approvals
            .Select(approval => new ApprovalDto
            {
                Id = approval.Id,
                LeaveRequestId = approval.LeaveRequestId,
                ApproverId = approval.ApproverId,
                ApproverName = approval.Approver != null ? approval.Approver.UserName : string.Empty,
                ApprovalStepId = approval.ApprovalStepId,
                StepNumber = approval.ApprovalStep.StepNumber,
                StepName = approval.ApprovalStep.Name,
                Status = approval.Status,
                Comments = approval.Comments,
                ApprovedAt = approval.ApprovedAt
            })
            .ToListAsync();
    }

    public async Task<ApprovalDto?> GetByIdAsync(int id)
    {
        return await _context.Approvals
            .Where(approval => approval.Id == id)
            .Select(approval => new ApprovalDto
            {
                Id = approval.Id,
                LeaveRequestId = approval.LeaveRequestId,
                ApproverId = approval.ApproverId,
                ApproverName = approval.Approver != null ? approval.Approver.UserName : string.Empty,
                ApprovalStepId = approval.ApprovalStepId,
                StepNumber = approval.ApprovalStep.StepNumber,
                StepName = approval.ApprovalStep.Name,
                Status = approval.Status,
                Comments = approval.Comments,
                ApprovedAt = approval.ApprovedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<ApprovalDto>> GetByLeaveRequestIdAsync(int leaveRequestId)
    {
        return await _context.Approvals
            .Where(approval => approval.LeaveRequestId == leaveRequestId)
            .Select(approval => new ApprovalDto
            {
                Id = approval.Id,
                LeaveRequestId = approval.LeaveRequestId,
                ApproverId = approval.ApproverId,
                ApproverName = approval.Approver != null ? approval.Approver.UserName : string.Empty,
                ApprovalStepId = approval.ApprovalStepId,
                StepNumber = approval.ApprovalStep.StepNumber,
                StepName = approval.ApprovalStep.Name,
                Status = approval.Status,
                Comments = approval.Comments,
                ApprovedAt = approval.ApprovedAt
            })
            .ToListAsync();
    }

    public async Task<bool> UpdateAsync(int id, UpdateApprovalDto dto)
    {
        Approval? approval = await _context.Approvals.FindAsync(id);

        if (approval is null)
        {
            return false;
        }

        approval.Status = dto.Status;
        approval.Comments = dto.Comments;
        approval.ApprovedAt = DateTime.UtcNow;

        if (dto.ApproverId.HasValue && dto.ApproverId.Value > 0)
        {
            approval.ApproverId = dto.ApproverId;
        }

        await _context.SaveChangesAsync();

        LeaveRequest? request = await _context.LeaveRequests
            .Include(item => item.LeaveType)
            .Include(item => item.Approvals)
                .ThenInclude(item => item.ApprovalStep)
            .FirstOrDefaultAsync(item => item.Id == approval.LeaveRequestId);

        if (request is null)
        {
            return true;
        }

        if (string.Equals(dto.Status, "Rejected", StringComparison.OrdinalIgnoreCase))
        {
            request.Status = "Rejected";
            request.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        if (!string.Equals(dto.Status, "Approved", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        bool allApproved = request.Approvals.Count > 0
            && request.Approvals.All(item => string.Equals(item.Status, "Approved", StringComparison.OrdinalIgnoreCase));

        if (allApproved)
        {
            await WorkflowAdvancer.AdvanceAsync(_context, request, request.LeaveType);
            return true;
        }

        Approval? next = request.Approvals
            .Where(item => string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            .OrderBy(item => item.ApprovalStep.StepNumber)
            .FirstOrDefault();

        if (next is not null)
        {
            request.CurrentStepNumber = next.ApprovalStep.StepNumber;
            request.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Approval? approval = await _context.Approvals.FindAsync(id);

        if (approval is null)
        {
            return false;
        }

        _context.Approvals.Remove(approval);
        return await _context.SaveChangesAsync() > 0;
    }
}
