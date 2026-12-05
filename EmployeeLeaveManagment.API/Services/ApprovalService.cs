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
                ApprovalStepId = approval.ApprovalStepId,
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
                ApprovalStepId = approval.ApprovalStepId,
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
                ApprovalStepId = approval.ApprovalStepId,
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

        return await _context.SaveChangesAsync() > 0;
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
